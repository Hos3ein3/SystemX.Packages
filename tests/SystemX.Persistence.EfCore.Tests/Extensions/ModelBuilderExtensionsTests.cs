using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.DependencyInjection;
using SystemX.Persistence.EfCore.DependencyInjection;
using SystemX.Persistence.EfCore.Extensions;
using SystemX.Persistence.EfCore.Tests.TestSupport;
using SystemX.SharedKernel.DependencyInjection;
using SystemX.SharedKernel.Ids;
using SystemX.SharedKernel.Markers;
using SystemX.SharedKernel.Querying;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Specifications;
using Xunit;

namespace SystemX.Persistence.EfCore.Tests.Extensions;

public sealed class ModelBuilderExtensionsTests
{
    [Fact]
    public void EfModel_ConfiguresKeysIndexesAuditColumnsAndRowVersion()
    {
        using SqliteConnection conn = new("DataSource=:memory:");
        conn.Open();

        ServiceCollection services = new();
        services.AddSystemX().AddEfCorePersistence<TestDbContext>((_, db) => db.UseSqlite(conn));
        using ServiceProvider sp = services.BuildServiceProvider();
        TestDbContext db = sp.GetRequiredService<TestDbContext>();

        IEntityType orderType = db.Model.FindEntityType(typeof(TestOrder))!;
        Assert.Equal(ValueGenerated.Never, orderType.FindPrimaryKey()!.Properties[0].ValueGenerated);
        Assert.Equal(256, orderType.FindProperty(nameof(ICreateAudit.CreatedBy))!.GetMaxLength());
        Assert.Equal(64, orderType.FindProperty(nameof(IConcurrency.ConcurrencyToken))!.GetMaxLength());
        Assert.True(orderType.FindProperty(nameof(IConcurrency.ConcurrencyToken))!.IsConcurrencyToken);
        Assert.Contains(orderType.GetIndexes(), i => i.Properties.Any(p => p.Name == nameof(IRowTenant.TenantId)));

        IEntityType rvType = db.Model.FindEntityType(typeof(TestRowVersionItem))!;
        IProperty rvProp = rvType.FindProperty(nameof(IRowVersion.RowVersion))!;
        Assert.True(rvProp.IsConcurrencyToken);
        Assert.Equal(ValueGenerated.OnAddOrUpdate, rvProp.ValueGenerated);

        IEntityType intType = db.Model.FindEntityType(typeof(TestIntEntity))!;
        Assert.Equal(ValueGenerated.OnAdd, intType.FindPrimaryKey()!.Properties[0].ValueGenerated);
    }

    [Fact]
    public async Task QueryableExtensions_PagingSortingFiltering_WorkAndRejectUnknownFields()
    {
        using SqliteConnection conn = new("DataSource=:memory:");
        conn.Open();

        ServiceCollection services = new();
        services.AddSystemX().AddEfCorePersistence<TestDbContext>((_, db) => db.UseSqlite(conn));
        using ServiceProvider sp = services.BuildServiceProvider();
        TestDbContext db = sp.GetRequiredService<TestDbContext>();
        db.Database.EnsureCreated();

        await db.Orders.AddRangeAsync(
            new TestOrder(IdGenerator.NewGuid(), "B", 20m) { TenantId = "t1" },
            new TestOrder(IdGenerator.NewGuid(), "A", 10m) { TenantId = "t1" },
            new TestOrder(IdGenerator.NewGuid(), "C", 30m) { TenantId = "t1" });
        await db.SaveChangesAsync();

        FieldMap<TestOrder> map = new FieldMap<TestOrder>()
            .Register("id", x => x.Id)
            .Register("code", x => x.Code)
            .Register("amount", x => x.Amount);

        Result<IQueryable<TestOrder>> filtered = db.Orders.ApplyFiltering(
            new FilterGroup
            {
                Filters = [new FilterDescriptor { Field = "amount", Operator = FilterOperator.GreaterThanOrEqual, Value = "20" }],
            },
            map);
        Assert.True(filtered.IsSuccess);

        Result<IQueryable<TestOrder>> sorted = filtered.ValueOrThrow().ApplySorting(
            [new SortDescriptor { Field = "code", Direction = SortDirection.Descending }],
            map);
        Assert.True(sorted.IsSuccess);

        PagedResult<TestOrder> page = await sorted.ValueOrThrow().ToPagedResultAsync(new PageRequest(1, 10));
        Assert.Equal(2, page.TotalCount);
        Assert.Equal(["C", "B"], page.Items.Select(x => x.Code));

        Result<IQueryable<TestOrder>> badSort = db.Orders.ApplySorting(
            [new SortDescriptor { Field = "unknown", Direction = SortDirection.Ascending }],
            map);
        Assert.True(badSort.IsFailure);
    }
}
