namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Marks an append-only entity that is inserted once and never updated or deleted (for example ledger rows, audit logs, or event records).
/// Implemented and enforced by the persistence layer.
/// </summary>
public interface IOnlyInsertEntity;
