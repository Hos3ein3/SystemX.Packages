namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Non-generic shortcut for <see cref="IAudit{TUserId}"/> using <see cref="string"/> as the user identifier type.
/// </summary>
public interface IAudit : IAudit<string>, ICreateAudit, IModifyAudit;
