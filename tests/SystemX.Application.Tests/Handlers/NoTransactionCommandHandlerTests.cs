using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SystemX.Application.Handlers;
using SystemX.Application.Tests.Fakes;
using SystemX.SharedKernel.Context;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Tenancy;
using SystemX.SharedKernel.Time;
using Xunit;
using AppContext = SystemX.Application.Context.AppContext;

namespace SystemX.Application.Tests.Handlers;

public sealed class NoTransactionCommandHandlerTests
{
    private sealed record Cmd(bool ThrowDomain) : ICommand;

    private sealed class Handler(ILogger logger, IClock clock, AppContext ctx)
        : NoTransactionCommandHandler<Cmd>(logger, clock, ctx)
    {
        protected override ValueTask<Result> ExecuteAsync(Cmd command, CancellationToken cancellationToken)
        {
            if (command.ThrowDomain)
            {
                throw new BaseDomainException("Bad domain", "Domain.Bad");
            }

            return ValueTask.FromResult(Result.Success());
        }
    }

    [Fact]
    public async Task HandleAsync_ConvertsDomainExceptionToResultFailure()
    {
        AppContext ctx = new(AnonymousCurrentUser.Instance, NoTenantProvider.Instance, new FakeCorrelationContext());
        Handler handler = new(new FakeLogger<Handler>(), new FixedClock(), ctx);

        Assert.True((await handler.HandleAsync(new Cmd(false))).IsSuccess);

        Result failed = await handler.HandleAsync(new Cmd(true));
        Assert.True(failed.IsFailure);
        Assert.Equal("Domain.Bad", failed.GetErrors()[0].Code);
    }
}
