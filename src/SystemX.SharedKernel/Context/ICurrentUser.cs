namespace SystemX.SharedKernel.Context;

/// <summary>
/// Non-generic shortcut for <see cref="ICurrentUser{TUserId}"/> using <see cref="string"/> as the user identifier type.
/// </summary>
public interface ICurrentUser : ICurrentUser<string>;
