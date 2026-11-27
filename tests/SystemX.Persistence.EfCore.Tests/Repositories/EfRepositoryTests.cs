using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SystemX.Persistence.EfCore.DependencyInjection;
using SystemX.Persistence.EfCore.Tests.TestSupport;
using SystemX.SharedKernel.Context;
using SystemX.SharedKernel.DependencyInjection;
using SystemX.SharedKernel.Events;
using SystemX.SharedKernel.Querying;
using SystemX.SharedKernel.Repositories;
using SystemX.SharedKernel.Specifications;
using SystemX.SharedKernel.Tenancy;
using SystemX.SharedKernel.Time;
using Xunit;

namespace SystemX.Persistence.EfCore.Tests.Repositories;

public sealed class EfRepositoryTests
{
    private sealed class HighValueOrdersSpec : Specification<TestOrder>
    {
        public HighValueOrdersSpec(decimal minAmount)
        {
            Where(x => x.Amount >= minAmount);
            OrderByDescending(x => x.Amount);
            Paginate(0, 10);
        }
    }

    [Fact]
    public async Task ReadAndWriteRepositories_UnitOfWork_And_DomainEventCollector_Work()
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
        TestDbContext db = sp.GetRequiredService<TestDbContext>();
        db.Database.EnsureCreated();

        IRepository<TestOrder> writeRepo = sp.GetRequiredService<IRepository<TestOrder>>();
        IReadRepository<TestOrder> readRepo = sp.GetRequiredService<IReadRepository<TestOrder>>();
        ITransactionalUnitOfWork uow = sp.GetRequiredService<ITransactionalUnitOfWork>();
        IDomainEventCollector collector = sp.GetRequiredService<IDomainEventCollector>();

        await using IUnitOfWorkTransaction tx = await uow.BeginTransactionAsync();

        // Nested transaction fails clearly
        await Assert.ThrowsAsync<InvalidOperationException>(() => uow.BeginTransactionAsync().AsTask());

        TestOrder o1 = new() { Code = "ORD-1", Amount = 100m };
        o1.RaiseCreated(clock);
        await writeRepo.AddAsync(o1);

        IReadOnlyList<IDomainEvent> collected = collector.Collect();
        Assert.Single(collected);

        await uow.SaveChangesAsync();
        await tx.CommitAsync();
        Assert.True(tx.IsCompleted);

        collector.Clear();
        Assert.Empty(collector.Collect());

        // Read repository uses AsNoTracking by default
        db.ChangeTracker.Clear();
        PagedResult<TestOrder> page = await readRepo.PagedAsync(new HighValueOrdersSpec(50m));
        Assert.Single(page.Items);
        Assert.Empty(db.ChangeTracker.Entries<TestOrder>());
    }
}
