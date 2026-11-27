namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Non-generic shortcut for <see cref="IModifyAudit{TUserId}"/> using <see cref="string"/> as the user identifier type.
/// </summary>
public interface IModifyAudit : IModifyAudit<string>;
