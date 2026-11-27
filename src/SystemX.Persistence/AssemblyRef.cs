using System.Reflection;

namespace SystemX.Persistence;

/// <summary>
/// Marker class for assembly scanning of <c>SystemX.Persistence</c>.
/// </summary>
public static class AssemblyRef
{
    /// <summary>Gets the <see cref="System.Reflection.Assembly"/> containing <c>SystemX.Persistence</c>.</summary>
    public static Assembly Assembly => typeof(AssemblyRef).Assembly;
}
