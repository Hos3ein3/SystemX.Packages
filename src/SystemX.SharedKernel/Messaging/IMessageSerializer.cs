using System;

namespace SystemX.SharedKernel.Messaging;

/// <summary>
/// Serializes and deserializes integration event payloads for outbox/inbox storage and transport.
/// </summary>
public interface IMessageSerializer
{
    /// <summary>
    /// Serializes <paramref name="message"/> to a string payload.
    /// </summary>
    string Serialize<T>(T message);

    /// <summary>
    /// Deserializes <paramref name="payload"/> into an instance of <paramref name="targetType"/>.
    /// </summary>
    object? Deserialize(string payload, Type targetType);
}
