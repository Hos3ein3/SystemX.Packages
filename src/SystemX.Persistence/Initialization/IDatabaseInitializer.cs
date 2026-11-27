using System.Threading;
using System.Threading.Tasks;

namespace SystemX.Persistence.Initialization;

/// <summary>
/// Host-invoked contract that applies migrations and runs <see cref="Seeding.IDataSeeder"/> implementations in order.
/// </summary>
public interface IDatabaseInitializer
{
    /// <summary>Migrates the database and executes all registered seeders in ascending <c>Order</c>.</summary>
    Task InitializeAsync(CancellationToken cancellationToken = default);
}
