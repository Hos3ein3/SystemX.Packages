using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SystemX.Persistence.EfCore.DependencyInjection;
using SystemX.Persistence.EfCore.Tests.TestSupport;
using SystemX.Persistence.Options;
using SystemX.SharedKernel.DependencyInjection;
using SystemX.SharedKernel.Repositories;
using Xunit;

namespace SystemX.Persistence.EfCore.Tests.DependencyInjection;

public sealed class EfCoreRegistrationTests
{
    [Fact]
    public void AddEfCorePersistence_CalledTwice_DoesNotDuplicate_AndResolvesSameUnitOfWork()
    {
        using SqliteConnection conn = new("DataSource=:memory:");
        conn.Open();

        ServiceCollection services = new();
        ISystemXBuilder builder = services.AddSystemX()
            .AddEfCorePersistence<TestDbContext>((_, db) => db.UseSqlite(conn));

        int countAfterFirst = services.Count;
        builder.AddEfCorePersistence<TestDbContext>((_, db) => db.UseSqlite(conn));

        Assert.Equal(countAfterFirst, services.Count);
        Assert.True(builder.Modules.IsRegistered(SystemXModules.Persistence));
        Assert.True(builder.Modules.IsRegistered(PersistenceNames.EfCoreModule));

        using ServiceProvider sp = services.BuildServiceProvider();
        sp.ValidateSystemXRegistrations();

        using IServiceScope scope = sp.CreateScope();
        IUnitOfWork uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
        ITransactionalUnitOfWork txUow = scope.ServiceProvider.GetRequiredService<ITransactionalUnitOfWork>();
        Assert.Same(uow, txUow);
    }

    [Fact]
    public void InvalidPersistenceOptions_FailsOnAccess()
    {
        using SqliteConnection conn = new("DataSource=:memory:");
        conn.Open();

        ServiceCollection services = new();
        services.AddSystemX()
            .AddEfCorePersistence<TestDbContext>((_, db) => db.UseSqlite(conn), o => o.DefaultSchema = "");

        using ServiceProvider sp = services.BuildServiceProvider();
        Assert.Throws<OptionsValidationException>(() => sp.GetRequiredService<IOptions<PersistenceOptions>>().Value);
    }
}
