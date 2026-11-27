using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SystemX.SharedKernel.Results;
using Xunit;

namespace SystemX.SharedKernel.Tests.Results;

public sealed class ResultTests
{
    private sealed record OrderCreated(string OrderId);
    private sealed record ValidationFailed(string Reason);
    private sealed record OrderNotFound(string OrderId);

    private union CreateOrderResult(OrderCreated, ValidationFailed, OrderNotFound)
    {
        public Result<string> ToResult() => Value switch
        {
            OrderCreated created => created.OrderId,
            ValidationFailed invalid => Error.Validation("Orders.Invalid", invalid.Reason),
            OrderNotFound missing => Error.NotFound("Orders.NotFound", $"Order {missing.OrderId} was not found."),
            _ => Error.Unexpected(ErrorCodes.Common.Unexpected, "Unexpected union case."),
        };
    }

    [Fact]
    public void SuccessAndFailure_ImplicitConversions_Work()
    {
        Result ok = Result.Success();
        Result fail = Error.NotFound(ErrorCodes.Common.NotFound, "Missing");

        Assert.True(ok.IsSuccess);
        Assert.False(ok.IsFailure);
        Assert.False(fail.IsSuccess);
        Assert.True(fail.IsFailure);
        Assert.Single(fail.GetErrors());
    }

    [Fact]
    public void GenericResult_ImplicitConversions_AndPatternMatching_Work()
    {
        Result<int> ok = 42;
        Result<int> fail = Error.Validation(ErrorCodes.Common.Validation, "Bad input");

        Assert.True(ok.TryGetValue(out int val));
        Assert.Equal(42, val);
        Assert.False(fail.TryGetValue(out _));

        string matchedOk = ok.Match(v => $"ok:{v}", errs => $"err:{errs.Count}");
        string matchedFail = fail.Match(v => $"ok:{v}", errs => $"err:{errs[0].Code}");

        Assert.Equal("ok:42", matchedOk);
        Assert.Equal($"err:{ErrorCodes.Common.Validation}", matchedFail);
    }

    [Fact]
    public async Task Map_Bind_Tap_Ensure_Combine_AndAsyncVariants_Work()
    {
        int tapped = 0;
        Result<string> chained = Result<int>.Success(10)
            .Ensure(x => x > 0, Error.Validation(ErrorCodes.Common.Validation, "Must be positive"))
            .Tap(x => tapped = x)
            .Map(x => x * 2)
            .Bind(x => Result<string>.Success($"v={x}"));

        Assert.Equal(10, tapped);
        Assert.Equal("v=20", chained.ValueOrThrow());

        Result<int> failedEnsure = Result<int>.Success(-5)
            .Ensure(x => x > 0, Error.Validation(ErrorCodes.Common.Validation, "Must be positive"));
        Assert.True(failedEnsure.IsFailure);
        Assert.Equal(99, failedEnsure.ValueOrDefault(99));

        Result combined = ResultExtensions.Combine(
            Result.Success(),
            Error.Conflict(ErrorCodes.Common.Conflict, "Dup"),
            Error.Forbidden(ErrorCodes.Common.Forbidden, "No access"));
        Assert.True(combined.IsFailure);
        Assert.Equal(2, combined.GetErrors().Count);

        Result<int> asyncMapped = await Result<int>.Success(3)
            .MapAsync((x, _) => ValueTask.FromResult(x + 4), CancellationToken.None);
        Assert.Equal(7, asyncMapped.ValueOrThrow());

        Result<string> asyncBound = await asyncMapped
            .BindAsync((x, _) => ValueTask.FromResult<Result<string>>($"n={x}"), CancellationToken.None);
        Assert.Equal("n=7", asyncBound.ValueOrThrow());

        string asyncMatched = await asyncBound.MatchAsync(
            (v, _) => ValueTask.FromResult(v),
            (e, _) => ValueTask.FromResult(e[0].Code),
            CancellationToken.None);
        Assert.Equal("n=7", asyncMatched);
    }

    [Fact]
    public void CustomHandlerUnion_CompilesAndConvertsToResult()
    {
        CreateOrderResult created = new OrderCreated("ORD-1");
        CreateOrderResult missing = new OrderNotFound("ORD-2");

        Result<string> r1 = created.ToResult();
        Result<string> r2 = missing.ToResult();

        Assert.Equal("ORD-1", r1.ValueOrThrow());
        Assert.True(r2.IsFailure);
        Assert.Equal(ErrorType.NotFound, r2.GetErrors()[0].Type);
    }

    [Fact]
    public void Failure_ImplicitConversionsFromArrayAndList_Work()
    {
        Failure fromArray = new[] { Error.Failure("A.B", "msg") };
        Failure fromList = new List<Error> { Error.Failure("C.D", "msg2") };

        Assert.Single(fromArray.Errors);
        Assert.Single(fromList.Errors);
    }
}
