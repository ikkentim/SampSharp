using System.Text;

namespace SampSharp.OpenMp.Core.Std;

/// <summary>
/// Overrides <see cref="StringViewMarshaller.Encoding" /> until disposed. Created by <see cref="Begin" />.
/// </summary>
public sealed class EncodingScope : IDisposable
{
    private static readonly AsyncLocal<EncodingScope?> _current = new();

    private readonly Encoding _encoding;
    private readonly EncodingScope? _parent;
    private bool _disposed;

    private EncodingScope(Encoding encoding)
    {
        _encoding = encoding;
        _parent = _current.Value;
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
    /// Overrides <see cref="StringViewMarshaller.Encoding" /> for the current asynchronous control flow until the returned
    /// scope is disposed.
    /// </summary>
    /// <param name="encoding">The encoding to use.</param>
    /// <returns>The scope, which restores the previous encoding when disposed.</returns>
    /// <remarks>
    /// Event handlers which open.mp invokes while a call inside the scope is running also see the encoding of the scope.
    /// </remarks>
    public static EncodingScope Begin(Encoding encoding)
    {
        ArgumentNullException.ThrowIfNull(encoding);

        var scope = new EncodingScope(encoding);
        _current.Value = scope;
        return scope;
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
