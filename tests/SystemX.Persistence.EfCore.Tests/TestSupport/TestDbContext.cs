using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using SystemX.SharedKernel.Context;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Events;
using SystemX.SharedKernel.Markers;
using SystemX.SharedKernel.Tenancy;
using SystemX.SharedKernel.Time;

namespace SystemX.Persistence.EfCore.Tests.TestSupport;

public sealed class TestDbContext(DbContextOptions<TestDbContext> options) : SystemXDbContext(options)
{
    public DbSet<TestOrder> Orders => Set<TestOrder>();
    public DbSet<TestRowVersionItem> RowVersionItems => Set<TestRowVersionItem>();
    public DbSet<TestIntEntity> IntEntities => Set<TestIntEntity>();
}

public sealed record OrderCreatedEvent(Guid OrderId, IClock Clock) : BaseDomainEvent(Clock);

public sealed class TestOrder : AggregateRoot, IAudit, ISoftDelete, IRowTenant, IConcurrency
{
    public TestOrder()
    {
    }

    public TestOrder(Guid id, string code, decimal amount)
        : base(id)
    {
        Code = code;
        Amount = amount;
    }

    public string Code { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTimeOffset CreatedOnUtc { get; private set; }
    public string? CreatedBy { get; private set; }
    public DateTimeOffset? ModifiedOnUtc { get; private set; }
    public string? ModifiedBy { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTimeOffset? DeletedOnUtc { get; private set; }
    public string? DeletedBy { get; private set; }
    public string TenantId { get; set; } = string.Empty;
    public string ConcurrencyToken { get; private set; } = string.Empty;

    public void RaiseCreated(IClock clock) => AddDomainEvent(new OrderCreatedEvent(Id, clock));
}

public sealed class TestRowVersionItem : BaseEntity, IRowVersion
{
    public string Name { get; set; } = string.Empty;
    public byte[] RowVersion { get; private set; } = [];
}

public sealed class TestIntEntity : BaseEntity<int>
{
    public string Title { get; set; } = string.Empty;
}

public sealed class StubCurrentUser(string? id, bool isAuthenticated = true) : ICurrentUser
{
    public string? Id => id;
    public bool IsAuthenticated => isAuthenticated;
    public string? UserName => id;
    public string? Email => null;
    public IReadOnlyCollection<string> Roles => [];
    public IReadOnlyCollection<string> Permissions => [];
    public bool IsInRole(string role) => false;
    public bool HasPermission(string permission) => false;
    public string? FindClaim(string claimType) => null;
}

public sealed class StubTenantProvider : ITenantProvider
{
    public TenantInfo? Current { get; set; }
    public bool HasTenant => Current is not null;
    public bool IsHost => Current is null;
}
