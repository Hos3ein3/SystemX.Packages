using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SystemX.Application.Handlers;
using SystemX.Application.Tests.Fakes;
using SystemX.SharedKernel.Context;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Repositories;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Tenancy;
using SystemX.SharedKernel.Time;
using Xunit;
using AppContext = SystemX.Application.Context.AppContext;

namespace SystemX.Application.Tests.Handlers;

public sealed class TransactionSaveCommandHandlerTests
{
    private sealed record Cmd(bool Fail, bool Throw) : ICommand;

    private sealed class Handler(ILogger logger, IClock clock, AppContext ctx, ITransactionalUnitOfWork uow)
        : TransactionSaveCommandHandler<Cmd>(logger, clock, ctx, uow)
    {
        protected override ValueTask<Result> ExecuteAsync(Cmd command, CancellationToken cancellationToken)
        {
            if (command.Throw)
            {
                throw new InvalidOperationException("Boom");
            }

            return ValueTask.FromResult(command.Fail ? Result.Fail(Error.Failure("A.B", "fail")) : Result.Success());
        }
    }

    [Fact]
    public async Task HandleAsync_SuccessFailureAndException_FollowMode2Rules()
    {
        FakeTransactionalUnitOfWork uow = new();
        AppContext ctx = new(AnonymousCurrentUser.Instance, NoTenantProvider.Instance, new FakeCorrelationContext());
        Handler handler = new(new FakeLogger<Handler>(), new FixedClock(), ctx, uow);

        Result ok = await handler.HandleAsync(new Cmd(false, false));
        Assert.True(ok.IsSuccess);
        Assert.Equal(["BeginTransaction", "SaveChanges", "Commit", "Dispose"], uow.Calls);

        uow.Calls.Clear();
        Result fail = await handler.HandleAsync(new Cmd(true, false));
        Assert.True(fail.IsFailure);
        Assert.Equal(["BeginTransaction", "Dispose"], uow.Calls);

        uow.Calls.Clear();
        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(new Cmd(false, true)).AsTask());
        Assert.Equal(["BeginTransaction", "Dispose"], uow.Calls);
    }
}
