namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Non-generic shortcut for <see cref="ICreateAudit{TUserId}"/> using <see cref="string"/> as the user identifier type.
/// </summary>
public interface ICreateAudit : ICreateAudit<string>;
