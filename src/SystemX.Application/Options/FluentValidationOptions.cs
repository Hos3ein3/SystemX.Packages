using System.Globalization;
using FluentValidation;

namespace SystemX.Application.Options;

/// <summary>
/// Configuration options for FluentValidation behavior inside <c>SystemX.Application</c>.
/// </summary>
public sealed class FluentValidationOptions
{
    /// <summary>
    /// Gets or sets the default <see cref="CascadeMode"/> for FluentValidation validators.
    /// Explicitly defaults to <see cref="CascadeMode.Continue"/> so all rule failures across a request
    /// are collected in a single validation pass and returned together to the caller.
    /// </summary>
    public CascadeMode DefaultCascadeMode { get; set; } = CascadeMode.Continue;

    /// <summary>
    /// Gets or sets an optional <see cref="CultureInfo"/> used when formatting validation messages.
    /// When <see langword="null"/>, the current thread culture is used.
    /// </summary>
    public CultureInfo? Culture { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether FluentValidation failures with <see cref="Severity.Warning"/>
    /// are included as validation errors. Defaults to <see langword="false"/>.
    /// </summary>
    public bool IncludeWarnings { get; set; }
}
