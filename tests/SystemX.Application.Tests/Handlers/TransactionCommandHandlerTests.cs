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

public sealed class TransactionCommandHandlerTests
{
    private sealed record Cmd(bool Fail) : ICommand<int>;

    private sealed class Handler(ILogger logger, IClock clock, AppContext ctx, ITransactionalUnitOfWork uow)
        : TransactionCommandHandler<Cmd, int>(logger, clock, ctx, uow)
    {
        protected override async ValueTask<Result<int>> ExecuteAsync(Cmd command, CancellationToken cancellationToken)
        {
            await UnitOfWork.SaveChangesAsync(cancellationToken);
            await UnitOfWork.SaveChangesAsync(cancellationToken);
            return command.Fail ? Error.Failure("A.B", "fail") : 42;
        }
    }

    [Fact]
    public async Task HandleAsync_HandlerSavesExplicitly_CommitsOnlyOnSuccess()
    {
        FakeTransactionalUnitOfWork uow = new();
        AppContext ctx = new(AnonymousCurrentUser.Instance, NoTenantProvider.Instance, new FakeCorrelationContext());
        Handler handler = new(new FakeLogger<Handler>(), new FixedClock(), ctx, uow);

        Result<int> ok = await handler.HandleAsync(new Cmd(false));
        Assert.Equal(42, ok.ValueOrThrow());
        Assert.Equal(["BeginTransaction", "SaveChanges", "SaveChanges", "Commit", "Dispose"], uow.Calls);

        uow.Calls.Clear();
        Result<int> fail = await handler.HandleAsync(new Cmd(true));
        Assert.True(fail.IsFailure);
        Assert.Equal(["BeginTransaction", "SaveChanges", "SaveChanges", "Dispose"], uow.Calls);
    }
}
