namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Marks an entity created by seed or migration where updates are allowed, but insert and delete are disallowed from application code.
/// Implemented and enforced by the persistence layer.
/// </summary>
public interface IOnlyModifyEntity;
