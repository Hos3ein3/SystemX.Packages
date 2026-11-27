namespace SystemX.SharedKernel.Guards;

/// <summary>
/// Entry point for defensive argument validation using <c>Guard.Against.X(...)</c>.
/// </summary>
public sealed class Guard : IGuardClause
{
    private Guard()
    {
    }

    /// <summary>
    /// Gets the singleton <see cref="IGuardClause"/> entry point for guard extensions.
    /// </summary>
    public static IGuardClause Against { get; } = new Guard();
}
