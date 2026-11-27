using System.Reflection;

namespace SystemX.Persistence.EfCore;

/// <summary>
/// Marker class for assembly scanning of <c>SystemX.Persistence.EfCore</c>.
/// </summary>
public static class AssemblyRef
{
    /// <summary>Gets the <see cref="System.Reflection.Assembly"/> containing <c>SystemX.Persistence.EfCore</c>.</summary>
    public static Assembly Assembly => typeof(AssemblyRef).Assembly;
}
