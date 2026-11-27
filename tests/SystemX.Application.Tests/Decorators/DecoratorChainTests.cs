using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SystemX.Application.Decorators;
using SystemX.Application.DependencyInjection;
using SystemX.Application.Dispatching;
using SystemX.Application.Errors;
using SystemX.Application.Security;
using SystemX.Application.Tests.Fakes;
using SystemX.SharedKernel.Caching;
using SystemX.SharedKernel.Context;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.DependencyInjection;
using SystemX.SharedKernel.Idempotency;
using SystemX.SharedKernel.Markers;
using SystemX.SharedKernel.Messaging;
using SystemX.SharedKernel.Pipeline;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Time;
using Xunit;

namespace SystemX.Application.Tests.Decorators;

public sealed class DecoratorChainTests
{
    [RequirePermission("orders.create")]
    public sealed record CreateSecretOrder(string IdempotencyKey, string CustomerSecret)
        : ICommand<string>, IValidatedRequest, IIdempotentRequest, IPersonalData;

    public sealed class CreateSecretOrderValidator : AbstractValidator<CreateSecretOrder>
    {
        public CreateSecretOrderValidator()
        {
            RuleFor(x => x.IdempotencyKey).NotEmpty();
        }
    }

    public sealed class ExecutionCounter
    {
        public int Count { get; set; }
    }

    public sealed class CreateSecretOrderHandler(ExecutionCounter counter) : ICommandHandler<CreateSecretOrder, string>
    {
        public ValueTask<Result<string>> HandleAsync(CreateSecretOrder command, CancellationToken cancellationToken = default)
        {
            counter.Count++;
            return ValueTask.FromResult<Result<string>>($"order:{counter.Count}");
        }
    }

    public sealed record CachedPing(string Key) : IQuery<int>, ICachedQuery
    {
        public string CacheKey => Key;
        public TimeSpan? Duration => TimeSpan.FromMinutes(5);
    }

    public sealed class CachedPingHandler : IQueryHandler<CachedPing, int>
    {
        public int Calls { get; private set; }

        public ValueTask<Result<int>> HandleAsync(CachedPing query, CancellationToken cancellationToken = default)
        {
            Calls++;
            return ValueTask.FromResult<Result<int>>(Calls * 10);
        }
    }

    private sealed class StubUser(bool authenticated, params string[] permissions) : ICurrentUser
    {
        public string? Id => authenticated ? "u-1" : null;
        public bool IsAuthenticated => authenticated;
        public string? UserName => authenticated ? "alice" : null;
        public string? Email => null;
        public IReadOnlyCollection<string> Roles => [];
        public IReadOnlyCollection<string> Permissions => permissions;
        public bool IsInRole(string role) => false;
        public bool HasPermission(string permission) => Array.Exists(permissions, p => p == permission);
        public string? FindClaim(string claimType) => null;
    }

    [Fact]
    public async Task DecoratorChain_EnforcesOrder_Auth_Validation_Idempotency_AndNoPiiLogs()
    {
        FakeLogger<LoggingCommandDecorator<CreateSecretOrder, string>> logger = new();
        FakeIdempotencyStore idempotencyStore = new();
        ExecutionCounter counter = new();

        ServiceCollection services = new();
        services.AddSingleton<ILogger<LoggingCommandDecorator<CreateSecretOrder, string>>>(logger);
        services.AddSingleton<ICurrentUser>(new StubUser(true, "orders.create"));
        services.AddSingleton<ICorrelationContext, FakeCorrelationContext>();
        services.AddSingleton<IIdempotencyStore>(idempotencyStore);
        services.AddSingleton<IMessageSerializer, FakeMessageSerializer>();
        services.AddSingleton<ICacheService, FakeCacheService>();
        services.AddSingleton(counter);

        services.AddSystemX().AddApplication(assemblies: typeof(DecoratorChainTests).Assembly);

        using ServiceProvider sp = services.BuildServiceProvider();
        ICommandDispatcher dispatcher = sp.GetRequiredService<ICommandDispatcher>();

        // 1. Verify outermost decorator is LoggingCommandDecorator
        ICommandHandler<CreateSecretOrder, string> resolved = sp.GetRequiredService<ICommandHandler<CreateSecretOrder, string>>();
        Assert.IsType<LoggingCommandDecorator<CreateSecretOrder, string>>(resolved);

        // 2. First execution runs handler and caches idempotency response
        Result<string> first = await dispatcher.DispatchAsync<CreateSecretOrder, string>(
            new CreateSecretOrder("key-1", "TOP_SECRET_PII"));
        Assert.Equal("order:1", first.ValueOrThrow());
        Assert.Equal(1, counter.Count);

        // 3. Same key + same payload replays saved response without re-running handler
        Result<string> replay = await dispatcher.DispatchAsync<CreateSecretOrder, string>(
            new CreateSecretOrder("key-1", "TOP_SECRET_PII"));
        Assert.Equal("order:1", replay.ValueOrThrow());
        Assert.Equal(1, counter.Count);

        // 4. Same key + different payload returns Conflict
        Result<string> conflict = await dispatcher.DispatchAsync<CreateSecretOrder, string>(
            new CreateSecretOrder("key-1", "DIFFERENT_SECRET"));
        Assert.True(conflict.IsFailure);
        Assert.Equal(ApplicationErrors.IdempotencyConflict, conflict.GetErrors()[0].Code);

        // 5. Logs must never contain PII payload
        Assert.NotEmpty(logger.Messages);
        Assert.All(logger.Messages, m => Assert.DoesNotContain("TOP_SECRET_PII", m));
    }

    [Fact]
    public async Task CachingQueryDecorator_CachesSuccessfulResult()
    {
        FakeCacheService cache = new();
        CachedPingHandler inner = new();
        CachingQueryDecorator<CachedPing, int> decorator = new(inner, cache);

        Result<int> r1 = await decorator.HandleAsync(new CachedPing("ping:1"));
        Result<int> r2 = await decorator.HandleAsync(new CachedPing("ping:1"));

        Assert.Equal(10, r1.ValueOrThrow());
        Assert.Equal(10, r2.ValueOrThrow());
        Assert.Equal(1, inner.Calls);
    }

    [Fact]
    public async Task AuthorizationDecorator_DeniesUnauthenticatedAndMissingPermission()
    {
        CreateSecretOrderHandler inner = new(new ExecutionCounter());

        AuthorizationCommandDecorator<CreateSecretOrder, string> unauth = new(inner, new StubUser(false));
        Result<string> r1 = await unauth.HandleAsync(new CreateSecretOrder("k", "p"));
        Assert.Equal(ErrorType.Unauthorized, r1.GetErrors()[0].Type);

        AuthorizationCommandDecorator<CreateSecretOrder, string> forbidden = new(inner, new StubUser(true));
        Result<string> r2 = await forbidden.HandleAsync(new CreateSecretOrder("k", "p"));
        Assert.Equal(ErrorType.Forbidden, r2.GetErrors()[0].Type);
    }
}
