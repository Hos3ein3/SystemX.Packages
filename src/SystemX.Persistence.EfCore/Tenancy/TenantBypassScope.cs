using System;
using System.Threading;

namespace SystemX.Persistence.EfCore.Tenancy;

/// <summary>
/// <see cref="AsyncLocal{T}"/>-backed <see cref="ITenantBypass"/> implementation supporting nested scopes.
/// </summary>
public sealed class TenantBypassScope : ITenantBypass
{
    private static readonly AsyncLocal<int> Depth = new();

    /// <inheritdoc />
    public bool IsBypassed => Depth.Value > 0;

    /// <inheritdoc />
    public IDisposable BeginBypass()
    {
        Depth.Value++;
        return new Scope();
    }

    private sealed class Scope : IDisposable
    {
        private bool _disposed;

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            Depth.Value = Math.Max(0, Depth.Value - 1);
        }
    }
}
