using System;

namespace SystemX.SharedKernel.Domain;

/// <summary>
/// Non-generic shortcut for <see cref="IAggregateRoot{TId}"/> using <see cref="Guid"/> as the identifier type.
/// </summary>
public interface IAggregateRoot : IAggregateRoot<Guid>;
