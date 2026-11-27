using System.Reflection;

namespace SystemX.SharedKernel;

/// <summary>
/// Marker class for assembly scanning of <c>SystemX.SharedKernel</c>.
/// </summary>
public static class AssemblyRef
{
    /// <summary>
    /// Gets the <see cref="System.Reflection.Assembly"/> containing <c>SystemX.SharedKernel</c>.
    /// </summary>
    public static Assembly Assembly => typeof(AssemblyRef).Assembly;
}
