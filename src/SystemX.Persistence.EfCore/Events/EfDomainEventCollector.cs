using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Events;
using SystemX.SharedKernel.Repositories;

namespace SystemX.Persistence.EfCore.Events;

/// <summary>
/// EF Core implementation of <see cref="IDomainEventCollector"/> reading tracked
/// <see cref="IHasDomainEvents"/> aggregates from <see cref="DbContext.ChangeTracker"/>.
/// </summary>
public sealed class EfDomainEventCollector : IDomainEventCollector
{
    private readonly DbContext _dbContext;

    /// <summary>
    /// Initializes a new instance of <see cref="EfDomainEventCollector"/>.
    /// </summary>
    public EfDomainEventCollector(DbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    /// <inheritdoc />
    public IReadOnlyList<IDomainEvent> Collect()
    {
        return _dbContext.ChangeTracker
            .Entries<IHasDomainEvents>()
            .SelectMany(e => e.Entity.DomainEvents)
            .ToArray();
    }

    /// <inheritdoc />
    public void Clear()
    {
        foreach (IHasDomainEvents aggregate in _dbContext.ChangeTracker
            .Entries<IHasDomainEvents>()
            .Select(e => e.Entity))
        {
            aggregate.ClearDomainEvents();
        }
    }
}
