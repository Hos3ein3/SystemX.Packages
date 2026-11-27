using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SystemX.Persistence.EfCore.DependencyInjection;
using SystemX.Persistence.EfCore.Extensions;
using SystemX.Persistence.EfCore.Tests.TestSupport;
using SystemX.SharedKernel.Context;
using SystemX.SharedKernel.DependencyInjection;
using SystemX.SharedKernel.Ids;
using SystemX.SharedKernel.Tenancy;
using SystemX.SharedKernel.Time;
using Xunit;

namespace SystemX.Persistence.EfCore.Tests.Extensions;

public sealed class QueryFilterTests
{
    [Fact]
    public async Task QueryFilters_IsolateTenantsAndHideSoftDeleted_WithOptOuts()
    {
        using SqliteConnection conn = new("DataSource=:memory:");
        conn.Open();

        FixedClock clock = new();
        StubTenantProvider tenant = new() { Current = new TenantInfo("t1", "Tenant 1", TenancyModel.Row) };

        ServiceCollection services = new();
        services.AddSingleton<IClock>(clock);
        services.AddSingleton<ICurrentUser>(new StubCurrentUser("u1"));
        services.AddSingleton<ITenantProvider>(tenant);
        services.AddSystemX().AddEfCorePersistence<TestDbContext>((_, db) => db.UseSqlite(conn));

        await using ServiceProvider sp = services.BuildServiceProvider();

        using (IServiceScope scope1 = sp.CreateScope())
        {
            TestDbContext db = scope1.ServiceProvider.GetRequiredService<TestDbContext>();
            db.Database.EnsureCreated();

            await db.Orders.AddAsync(new TestOrder(IdGenerator.NewGuid(), "T1-ACTIVE", 10m));
            TestOrder deleted = new(IdGenerator.NewGuid(), "T1-DEL", 20m);
            await db.Orders.AddAsync(deleted);
            await db.SaveChangesAsync();

            db.Orders.Remove(deleted);
            await db.SaveChangesAsync();
        }

        tenant.Current = new TenantInfo("t2", "Tenant 2", TenancyModel.Row);
        using (IServiceScope scope2 = sp.CreateScope())
        {
            TestDbContext db = scope2.ServiceProvider.GetRequiredService<TestDbContext>();
            await db.Orders.AddAsync(new TestOrder { Code = "T2-ACTIVE", Amount = 30m });
            await db.SaveChangesAsync();

            Assert.Equal(1, await db.Orders.CountAsync());
            Assert.Equal(3, await db.Orders.IgnoreTenantFilter().CountAsync());
            Assert.Equal(1, await db.Orders.OnlyDeleted().CountAsync());
            Assert.Equal(2, await db.Orders.ForTenant("t1").CountAsync());
        }
    }

    [Fact]
    public async Task ExecuteSoftDeleteAsync_SoftDeletesMatchingRows()
    {
        using SqliteConnection conn = new("DataSource=:memory:");
        conn.Open();

        FixedClock clock = new();
        StubTenantProvider tenant = new() { Current = new TenantInfo("t1", "Tenant 1", TenancyModel.Row) };

        ServiceCollection services = new();
        services.AddSingleton<IClock>(clock);
        services.AddSingleton<ICurrentUser>(new StubCurrentUser("bulk-user"));
        services.AddSingleton<ITenantProvider>(tenant);
        services.AddSystemX().AddEfCorePersistence<TestDbContext>((_, db) => db.UseSqlite(conn));

        await using ServiceProvider sp = services.BuildServiceProvider();
        TestDbContext db = sp.GetRequiredService<TestDbContext>();
        db.Database.EnsureCreated();

        await db.Orders.AddAsync(new TestOrder { Code = "BULK-1", Amount = 5m });
        await db.SaveChangesAsync();

        int affected = await db.Orders.ExecuteSoftDeleteAsync(clock, new StubCurrentUser("bulk-user"));
        Assert.Equal(1, affected);
        Assert.Equal(0, await db.Orders.CountAsync());
        Assert.Equal(1, await db.Orders.OnlyDeleted().CountAsync());
    }
}
