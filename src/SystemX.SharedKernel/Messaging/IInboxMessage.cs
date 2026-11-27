using System;

namespace SystemX.SharedKernel.Messaging;

/// <summary>
/// Non-generic shortcut for <see cref="IInboxMessage{TId}"/> using <see cref="Guid"/> as the identifier type.
/// </summary>
public interface IInboxMessage : IInboxMessage<Guid>;
