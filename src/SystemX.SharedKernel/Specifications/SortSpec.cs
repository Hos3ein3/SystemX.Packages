using System;
using System.Linq.Expressions;
using SystemX.SharedKernel.Querying;

namespace SystemX.SharedKernel.Specifications;

/// <summary>
/// Represents a single sort expression, direction, and priority order within a specification.
/// </summary>
/// <typeparam name="T">The entity type.</typeparam>
/// <param name="KeySelector">The key selector expression.</param>
/// <param name="Direction">The sort direction.</param>
/// <param name="Order">Zero-based priority order (lower values sort first).</param>
public sealed record SortSpec<T>(
    Expression<Func<T, object>> KeySelector,
    SortDirection Direction,
    int Order);
