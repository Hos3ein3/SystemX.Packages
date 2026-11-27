namespace SystemX.SharedKernel.Context;

/// <summary>
/// Non-generic shortcut for <see cref="ICurrentClient{TClientId}"/> using <see cref="string"/> as the client identifier type.
/// </summary>
public interface ICurrentClient : ICurrentClient<string>;
