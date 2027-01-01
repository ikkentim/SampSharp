using System.Text;

namespace SampSharp.OpenMp.Core.Std;

/// <summary>
/// Overrides <see cref="StringViewMarshaller.Encoding" /> until disposed. Created by
/// <see cref="StringViewMarshaller.BeginScope" />.
/// </summary>
public sealed class EncodingScope : IDisposable
{
    private static readonly AsyncLocal<EncodingScope?> _current = new();

    private readonly Encoding _encoding;
    private readonly EncodingScope? _parent;
    private bool _disposed;

    internal EncodingScope(Encoding encoding)
    {
        _encoding = encoding;
        _parent = _current.Value;
        _current.Value = this;
    }

    internal static Encoding? CurrentEncoding
    {
        get
        {
            // A task which was started inside a scope keeps a reference to it after it has been disposed.
            var scope = _current.Value;
            while (scope is { _disposed: true })
            {
                scope = scope._parent;
            }

            return scope?._encoding;
        }
    }

    /// <summary>
    /// Ends this scope and restores the encoding of the surrounding scope.
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        if (_current.Value == this)
        {
            _current.Value = _parent;
        }
    }
}
