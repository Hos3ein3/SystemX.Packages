namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Non-generic shortcut for <see cref="ISoftDelete{TUserId}"/> using <see cref="string"/> as the user identifier type.
/// </summary>
public interface ISoftDelete : ISoftDelete<string>;
