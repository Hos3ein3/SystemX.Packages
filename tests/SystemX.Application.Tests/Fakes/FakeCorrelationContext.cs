using System;
using SystemX.SharedKernel.Context;

namespace SystemX.Application.Tests.Fakes;

public sealed class FakeCorrelationContext : ICorrelationContext
{
    public string CorrelationId { get; private set; } = "corr-1";
    public string? CausationId { get; private set; } = "cause-1";
    public string? TraceId { get; private set; } = "trace-1";

    public IDisposable BeginScope(string correlationId, string? causationId = null, string? traceId = null)
    {
        string prevCorr = CorrelationId;
        string? prevCause = CausationId;
        string? prevTrace = TraceId;

        CorrelationId = correlationId;
        CausationId = causationId;
        TraceId = traceId;

        return new Scope(() =>
        {
            CorrelationId = prevCorr;
            CausationId = prevCause;
            TraceId = prevTrace;
        });
    }

    private sealed class Scope(Action onDispose) : IDisposable
    {
        public void Dispose() => onDispose();
    }
}
