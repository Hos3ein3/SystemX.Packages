using System.Threading;
using System.Threading.Tasks;

namespace SystemX.Persistence.Seeding;

/// <summary>
/// Contract for ordered database seeders executed by <see cref="Initialization.IDatabaseInitializer"/>.
/// </summary>
public interface IDataSeeder
{
    /// <summary>Gets the execution order (lower values run first).</summary>
    int Order { get; }

    /// <summary>Seeds data into the store.</summary>
    Task SeedAsync(CancellationToken cancellationToken = default);
}
