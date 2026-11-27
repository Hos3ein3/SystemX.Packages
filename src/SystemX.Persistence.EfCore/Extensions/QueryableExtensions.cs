using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SystemX.SharedKernel.Context;
using SystemX.SharedKernel.Markers;
using SystemX.SharedKernel.Querying;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Specifications;
using SystemX.SharedKernel.Time;

namespace SystemX.Persistence.EfCore.Extensions;

/// <summary>
/// Greppable <see cref="IQueryable{T}"/> extensions for query-filter opt-outs, paging, sorting,
/// filtering, and safe bulk updates/soft-deletes.
/// </summary>
public static partial class QueryableExtensions
{
    [LoggerMessage(
        EventId = 2001,
        Level = LogLevel.Debug,
        Message = "Bypassing global query filter ({FilterKind}) for {EntityType}")]
    private static partial void LogFilterBypass(ILogger logger, string filterKind, string entityType);

    /// <summary>
    /// Bypasses EF Core global query filters (including tenant filter) for this query.
    /// </summary>
    public static IQueryable<T> IgnoreTenantFilter<T>(this IQueryable<T> query, ILogger? logger = null)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(query);
        if (logger is not null)
        {
            LogFilterBypass(logger, "Tenant", typeof(T).Name);
        }

        return query.IgnoreQueryFilters();
    }

    /// <summary>
    /// Includes soft-deleted entities by bypassing EF Core global query filters for this query.
    /// </summary>
    public static IQueryable<T> IncludeDeleted<T>(this IQueryable<T> query, ILogger? logger = null)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(query);
        if (logger is not null)
        {
            LogFilterBypass(logger, "SoftDelete", typeof(T).Name);
        }

        return query.IgnoreQueryFilters();
    }

    /// <summary>
    /// Returns only soft-deleted entities (automatically bypassing the soft-delete filter).
    /// </summary>
    public static IQueryable<T> OnlyDeleted<T>(this IQueryable<T> query, ILogger? logger = null)
        where T : class, ISoftDelete
    {
        ArgumentNullException.ThrowIfNull(query);
        return query.IncludeDeleted(logger).Where(e => e.IsDeleted);
    }

    /// <summary>
    /// Explicitly filters a query for <paramref name="tenantId"/> (bypassing the ambient tenant filter).
    /// </summary>
    public static IQueryable<T> ForTenant<T>(this IQueryable<T> query, string tenantId, ILogger? logger = null)
        where T : class, IRowTenant
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentException.ThrowIfNullOrWhiteSpace(tenantId);
        return query.IgnoreTenantFilter(logger).Where(e => e.TenantId == tenantId);
    }

    /// <summary>
    /// Applies clamped paging from <paramref name="pageRequest"/> to <paramref name="query"/>.
    /// </summary>
    public static IQueryable<T> ApplyPaging<T>(this IQueryable<T> query, PageRequest pageRequest)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(pageRequest);
        return query.Skip(pageRequest.Skip).Take(pageRequest.PageSize);
    }

    /// <summary>
    /// Applies validated sorting from <paramref name="sorts"/> using <paramref name="fieldMap"/>
    /// (with a deterministic <c>Id</c> tie-breaker).
    /// </summary>
    public static Result<IQueryable<T>> ApplySorting<T>(
        this IQueryable<T> query,
        IReadOnlyList<SortDescriptor> sorts,
        FieldMap<T> fieldMap)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(sorts);
        ArgumentNullException.ThrowIfNull(fieldMap);

        ListRequest req = new() { Sorts = sorts };
        Result<ListSpecification<T>> specResult = ListSpecification<T>.From(req, fieldMap);
        if (specResult.IsFailure)
        {
            return Result<IQueryable<T>>.Fail(specResult.GetErrors());
        }

        return Result<IQueryable<T>>.Success(ApplySortSpecs(query, specResult.ValueOrThrow().Sorts));
    }

    /// <summary>
    /// Applies validated filtering from <paramref name="filters"/> using <paramref name="fieldMap"/>.
    /// </summary>
    public static Result<IQueryable<T>> ApplyFiltering<T>(
        this IQueryable<T> query,
        FilterGroup? filters,
        FieldMap<T> fieldMap)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(fieldMap);

        if (filters is null)
        {
            return Result<IQueryable<T>>.Success(query);
        }

        ListRequest req = new() { Filters = filters };
        Result<ListSpecification<T>> specResult = ListSpecification<T>.From(req, fieldMap);
        if (specResult.IsFailure)
        {
            return Result<IQueryable<T>>.Fail(specResult.GetErrors());
        }

        foreach (Expression<Func<T, bool>> criterion in specResult.ValueOrThrow().Criteria)
        {
            query = query.Where(criterion);
        }

        return Result<IQueryable<T>>.Success(query);
    }

    /// <summary>
    /// Executes <c>CountAsync</c> and fetches the requested page into a <see cref="PagedResult{T}"/>.
    /// </summary>
    public static async ValueTask<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        PageRequest pageRequest,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(pageRequest);

        long totalCount = await query.LongCountAsync(cancellationToken).ConfigureAwait(false);
        List<T> items = await query
            .ApplyPaging(pageRequest)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return new PagedResult<T>
        {
            Items = items,
            PageNumber = pageRequest.PageNumber,
            PageSize = pageRequest.PageSize,
            TotalCount = totalCount,
        };
    }

    /// <summary>
    /// Safe bulk soft-delete helper for <see cref="ISoftDelete"/> entities (since <c>ExecuteUpdateAsync</c> bypasses interceptors).
    /// </summary>
    public static Task<int> ExecuteSoftDeleteAsync<T>(
        this IQueryable<T> query,
        IClock clock,
        ICurrentUser? currentUser = null,
        string systemFallback = "system",
        CancellationToken cancellationToken = default)
        where T : class, ISoftDelete
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(clock);

        DateTimeOffset now = clock.UtcNow;
        string actor = currentUser?.IsAuthenticated == true && !string.IsNullOrWhiteSpace(currentUser.Id)
            ? currentUser.Id
            : systemFallback;

        return query.ExecuteUpdateAsync(
            setters => setters
                .SetProperty(e => e.IsDeleted, true)
                .SetProperty(e => e.DeletedOnUtc, now)
                .SetProperty(e => e.DeletedBy, actor),
            cancellationToken);
    }

    internal static IQueryable<T> ApplySortSpecs<T>(IQueryable<T> query, IReadOnlyList<SortSpec<T>> sorts)
    {
        if (sorts.Count == 0)
        {
            return query;
        }

        IOrderedQueryable<T>? ordered = null;
        foreach (SortSpec<T> sort in sorts.OrderBy(s => s.Order))
        {
            if (ordered is null)
            {
                ordered = sort.Direction == SortDirection.Ascending
                    ? query.OrderBy(sort.KeySelector)
                    : query.OrderByDescending(sort.KeySelector);
            }
            else
            {
                ordered = sort.Direction == SortDirection.Ascending
                    ? ordered.ThenBy(sort.KeySelector)
                    : ordered.ThenByDescending(sort.KeySelector);
            }
        }

        return ordered ?? query;
    }
}
