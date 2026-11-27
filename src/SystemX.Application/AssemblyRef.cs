using System.Reflection;

namespace SystemX.Application;

/// <summary>
/// Marker class for assembly scanning of <c>SystemX.Application</c>.
/// </summary>
public static class AssemblyRef
{
    /// <summary>
    /// Gets the <see cref="System.Reflection.Assembly"/> containing <c>SystemX.Application</c>.
    /// </summary>
    public static Assembly Assembly => typeof(AssemblyRef).Assembly;
}
