namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Non-generic shortcut for <see cref="IArchivable{TUserId}"/> using <see cref="string"/> as the user identifier type.
/// </summary>
public interface IArchivable : IArchivable<string>;
