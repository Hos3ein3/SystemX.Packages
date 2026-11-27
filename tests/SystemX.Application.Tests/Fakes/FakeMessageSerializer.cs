using System;
using System.Text.Json;
using SystemX.SharedKernel.Messaging;

namespace SystemX.Application.Tests.Fakes;

public sealed class FakeMessageSerializer : IMessageSerializer
{
    public string Serialize<T>(T message) => JsonSerializer.Serialize(message);

    public object? Deserialize(string payload, Type targetType) => JsonSerializer.Deserialize(payload, targetType);
}
