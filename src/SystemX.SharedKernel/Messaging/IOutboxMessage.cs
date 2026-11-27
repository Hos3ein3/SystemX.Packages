using System;

namespace SystemX.SharedKernel.Messaging;

/// <summary>
/// Non-generic shortcut for <see cref="IOutboxMessage{TId}"/> using <see cref="Guid"/> as the identifier type.
/// </summary>
public interface IOutboxMessage : IOutboxMessage<Guid>;
