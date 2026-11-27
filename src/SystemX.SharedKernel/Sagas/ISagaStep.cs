using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;
using SystemX.SharedKernel.Results;

namespace SystemX.SharedKernel.Sagas;

/// <summary>
/// Represents an executable and compensatable step in a saga.
/// </summary>
[Experimental("SX0002")]
public interface ISagaStep
{
    /// <summary>Gets the unique step name.</summary>
    string Name { get; }

    /// <summary>Executes the forward action for this step.</summary>
    ValueTask<Result> ExecuteAsync(ISagaState state, CancellationToken cancellationToken = default);

    /// <summary>Executes the compensating action to undo this step on failure.</summary>
    ValueTask<Result> CompensateAsync(ISagaState state, CancellationToken cancellationToken = default);
}
