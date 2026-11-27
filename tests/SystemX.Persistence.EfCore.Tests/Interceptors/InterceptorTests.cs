using System;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SystemX.Persistence.EfCore.DependencyInjection;
using SystemX.Persistence.EfCore.Tenancy;
using SystemX.Persistence.EfCore.Tests.TestSupport;
using SystemX.Persistence.Exceptions;
using SystemX.SharedKernel.Context;
using SystemX.SharedKernel.DependencyInjection;
using SystemX.SharedKernel.Tenancy;
using SystemX.SharedKernel.Time;
using Xunit;

namespace SystemX.Persistence.EfCore.Tests.Interceptors;

public sealed class InterceptorTests
{
    private static (ServiceProvider Sp, SqliteConnection Conn, FixedClock Clock, StubTenantProvider Tenant) CreateHarness(
        ICurrentUser? user = null)
    {
        SqliteConnection conn = new("DataSource=:memory:");
        conn.Open();

        FixedClock clock = new(new DateTimeOffset(2026, 6, 1, 10, 0, 0, TimeSpan.Zero));
        StubTenantProvider tenant = new()
        {
            Current = new TenantInfo("t1", "Tenant 1", TenancyModel.Row),
        };

        ServiceCollection services = new();
        services.AddSingleton<IClock>(clock);
        services.AddSingleton<ICurrentUser>(user ?? new StubCurrentUser("user-42"));
        services.AddSingleton<ITenantProvider>(tenant);

        services.AddSystemX().AddEfCorePersistence<TestDbContext>((_, db) => db.UseSqlite(conn));

        ServiceProvider sp = services.BuildServiceProvider();
        TestDbContext db = sp.GetRequiredService<TestDbContext>();
        db.Database.EnsureCreated();

        return (sp, conn, clock, tenant);
    }

    [Fact]
    public async Task SaveChanges_StampsIdTenantConcurrencyAudit_AndSoftDeletes()
    {
        (ServiceProvider sp, SqliteConnection conn, FixedClock clock, _) = CreateHarness();
        await using SqliteConnection _conn = conn;
        await using ServiceProvider _sp = sp;

        TestDbContext db = sp.GetRequiredService<TestDbContext>();
        TestOrder order = new() { Code = "ORD-1", Amount = 50m };
        await db.Orders.AddAsync(order);
        await db.SaveChangesAsync();

        Assert.NotEqual(Guid.Empty, order.Id);
        Assert.Equal("t1", order.TenantId);
        Assert.False(string.IsNullOrWhiteSpace(order.ConcurrencyToken));
        Assert.Equal(clock.UtcNow, order.CreatedOnUtc);
        Assert.Equal("user-42", order.CreatedBy);
        Assert.Null(order.ModifiedOnUtc);

        string initialToken = order.ConcurrencyToken;
        clock.Advance(TimeSpan.FromMinutes(10));
        order.Amount = 75m;
        await db.SaveChangesAsync();

        Assert.Equal(new DateTimeOffset(2026, 6, 1, 10, 0, 0, TimeSpan.Zero), order.CreatedOnUtc);
        Assert.Equal(clock.UtcNow, order.ModifiedOnUtc);
        Assert.Equal("user-42", order.ModifiedBy);
        Assert.NotEqual(initialToken, order.ConcurrencyToken);

        // Double SaveChanges with no changes is safe & idempotent
        string tokenAfterUpdate = order.ConcurrencyToken;
        await db.SaveChangesAsync();
        Assert.Equal(tokenAfterUpdate, order.ConcurrencyToken);

        // Soft delete
        clock.Advance(TimeSpan.FromMinutes(5));
        db.Orders.Remove(order);
        await db.SaveChangesAsync();

        Assert.True(order.IsDeleted);
        Assert.Equal(clock.UtcNow, order.DeletedOnUtc);
        Assert.Equal("user-42", order.DeletedBy);
    }

    [Fact]
    public async Task SaveChanges_AnonymousUser_UsesSystemUserFallback()
    {
        (ServiceProvider sp, SqliteConnection conn, _, _) = CreateHarness(AnonymousCurrentUser.Instance);
        await using SqliteConnection _conn = conn;
        await using ServiceProvider _sp = sp;

        TestDbContext db = sp.GetRequiredService<TestDbContext>();
        TestOrder order = new(Guid.CreateVersion7(), "ORD-SYS", 10m);
        await db.Orders.AddAsync(order);
        await db.SaveChangesAsync();

        Assert.Equal("system", order.CreatedBy);
    }

    [Fact]
    public async Task SaveChanges_DoesNotOverwriteExistingId_AndBlocksTenantMismatch()
    {
        (ServiceProvider sp, SqliteConnection conn, _, StubTenantProvider tenant) = CreateHarness();
        await using SqliteConnection _conn = conn;
        await using ServiceProvider _sp = sp;

        TestDbContext db = sp.GetRequiredService<TestDbContext>();
        Guid explicitId = Guid.CreateVersion7();
        TestOrder order = new(explicitId, "ORD-EX", 10m) { TenantId = "other-tenant" };
        await db.Orders.AddAsync(order);

        await Assert.ThrowsAsync<TenantMismatchException>(() => db.SaveChangesAsync());

        // Bypass allows cross-tenant system write
        ITenantBypass bypass = sp.GetRequiredService<ITenantBypass>();
        using (bypass.BeginBypass())
        {
            await db.SaveChangesAsync();
        }

        Assert.Equal(explicitId, order.Id);
        Assert.Equal("other-tenant", order.TenantId);
    }
}
