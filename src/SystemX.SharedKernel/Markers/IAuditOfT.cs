namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Combines <see cref="ICreateAudit{TUserId}"/> and <see cref="IModifyAudit{TUserId}"/>.
/// </summary>
/// <typeparam name="TUserId">The type of the user identifier.</typeparam>
public interface IAudit<TUserId> : ICreateAudit<TUserId>, IModifyAudit<TUserId>;
