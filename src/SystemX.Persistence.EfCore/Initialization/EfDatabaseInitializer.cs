using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SystemX.Persistence.Initialization;
using SystemX.Persistence.Seeding;

namespace SystemX.Persistence.EfCore.Initialization;

/// <summary>
/// EF Core implementation of <see cref="IDatabaseInitializer"/> that applies pending migrations
/// and executes registered <see cref="IDataSeeder"/> instances in ascending <see cref="IDataSeeder.Order"/>.
/// </summary>
public sealed class EfDatabaseInitializer : IDatabaseInitializer
{
    private readonly DbContext _dbContext;
    private readonly IReadOnlyList<IDataSeeder> _seeders;

    /// <summary>
    /// Initializes a new instance of <see cref="EfDatabaseInitializer"/>.
    /// </summary>
    public EfDatabaseInitializer(DbContext dbContext, IEnumerable<IDataSeeder> seeders)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        ArgumentNullException.ThrowIfNull(seeders);
        _seeders = seeders.OrderBy(s => s.Order).ToArray();
    }

    /// <inheritdoc />
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await _dbContext.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);

        foreach (IDataSeeder seeder in _seeders)
        {
            await seeder.SeedAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
