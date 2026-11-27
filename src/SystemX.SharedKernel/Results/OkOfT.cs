namespace SystemX.SharedKernel.Results;

/// <summary>
/// Represents a successful outcome carrying a value of type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of the success value.</typeparam>
/// <param name="Value">The success value.</param>
public readonly record struct Ok<T>(T Value);
