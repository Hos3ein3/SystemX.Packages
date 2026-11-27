using System;
using System.Collections.Generic;
using SystemX.SharedKernel.Markers;
using SystemX.SharedKernel.Time;
using Xunit;

namespace SystemX.SharedKernel.Tests.Markers;

public sealed class MarkerConflictsTests
{
    private sealed class ValidLedgerRow : IOnlyInsertEntity, ICreateAudit, IRowTenant
    {
        public DateTimeOffset CreatedOnUtc { get; init; }
        public string? CreatedBy { get; init; }
        public string TenantId { get; init; } = string.Empty;
    }

    private sealed class ConflictingInsertEntity : IOnlyInsertEntity, IModifyAudit, ISoftDelete, IRowVersion
    {
        public DateTimeOffset? ModifiedOnUtc { get; init; }
        public string? ModifiedBy { get; init; }
        public bool IsDeleted { get; init; }
        public DateTimeOffset? DeletedOnUtc { get; init; }
        public string? DeletedBy { get; init; }
        public byte[] RowVersion { get; init; } = [];
    }

    private sealed class ConflictingModifyEntity : IOnlyModifyEntity, ISoftDelete
    {
        public bool IsDeleted { get; init; }
        public DateTimeOffset? DeletedOnUtc { get; init; }
        public string? DeletedBy { get; init; }
    }

    private sealed class ConflictingConcurrencyEntity : IRowVersion, IConcurrency
    {
        public byte[] RowVersion { get; init; } = [];
        public string ConcurrencyToken { get; init; } = string.Empty;
    }

    private sealed class SampleOwnedEntity(Guid ownerId) : IOwnedBy<Guid>, IExpirable
    {
        public Guid OwnerId { get; } = ownerId;
        public DateTimeOffset? ExpiresOnUtc { get; init; }
    }

    private sealed record SampleTranslation(string Culture, string Title) : ITranslation;

    private sealed class SampleLocalized(IReadOnlyCollection<SampleTranslation> translations) : ILocalized<SampleTranslation>
    {
        public IReadOnlyCollection<SampleTranslation> Translations { get; } = translations;
    }

    [Fact]
    public void FindConflicts_ValidCombination_ReturnsEmpty()
    {
        Assert.Empty(MarkerConflicts.FindConflicts(typeof(ValidLedgerRow)));
    }

    [Fact]
    public void FindConflicts_OnlyInsertWithForbiddenMarkers_ReturnsAllConflicts()
    {
        IReadOnlyList<(Type First, Type Second)> conflicts = MarkerConflicts.FindConflicts(typeof(ConflictingInsertEntity));

        Assert.Equal(3, conflicts.Count);
        Assert.Contains((typeof(IOnlyInsertEntity), typeof(IModifyAudit<>)), conflicts);
        Assert.Contains((typeof(IOnlyInsertEntity), typeof(ISoftDelete<>)), conflicts);
        Assert.Contains((typeof(IOnlyInsertEntity), typeof(IRowVersion)), conflicts);
    }

    [Fact]
    public void FindConflicts_OnlyModifyWithSoftDelete_ReturnsConflict()
    {
        IReadOnlyList<(Type First, Type Second)> conflicts = MarkerConflicts.FindConflicts(typeof(ConflictingModifyEntity));

        Assert.Single(conflicts);
        Assert.Equal((typeof(IOnlyModifyEntity), typeof(ISoftDelete<>)), conflicts[0]);
    }

    [Fact]
    public void FindConflicts_RowVersionAndConcurrency_ReturnsConflict()
    {
        IReadOnlyList<(Type First, Type Second)> conflicts = MarkerConflicts.FindConflicts(typeof(ConflictingConcurrencyEntity));

        Assert.Single(conflicts);
        Assert.Equal((typeof(IRowVersion), typeof(IConcurrency)), conflicts[0]);
    }

    [Fact]
    public void MarkerHelpers_OwnedBy_Expirable_And_Localized_Work()
    {
        Guid ownerId = Guid.NewGuid();
        FixedClock clock = new(new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.Zero));
        SampleOwnedEntity entity = new(ownerId) { ExpiresOnUtc = clock.UtcNow.AddMinutes(-1) };

        Assert.True(entity.IsOwnedBy(ownerId));
        Assert.False(entity.IsOwnedBy(Guid.NewGuid()));
        Assert.True(entity.IsExpired(clock));

        SampleLocalized localized = new([
            new SampleTranslation("en", "Hello"),
            new SampleTranslation("de-DE", "Hallo"),
        ]);

        Assert.Equal("Hello", localized.GetTranslation("en-US", "de-DE")?.Title);
        Assert.Equal("Hallo", localized.GetTranslation("fr-FR", "de-DE")?.Title);
    }
}
