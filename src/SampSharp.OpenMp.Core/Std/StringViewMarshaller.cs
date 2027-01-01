using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace SampSharp.OpenMp.Core.Std;

/// <summary>
/// Represents a marshaller entrypoint for marshalling <see langword="string" /> to a native <see cref="StringView" /> structure.
/// </summary>
[CustomMarshaller(typeof(string), MarshalMode.ManagedToUnmanagedIn, typeof(ManagedToNative))]
[CustomMarshaller(typeof(string), MarshalMode.UnmanagedToManagedOut, typeof(ManagedToNative))]
[CustomMarshaller(typeof(string), MarshalMode.ManagedToUnmanagedOut, typeof(NativeToManaged))]
[CustomMarshaller(typeof(string), MarshalMode.UnmanagedToManagedIn, typeof(NativeToManaged))]
[CustomMarshaller(typeof(string), MarshalMode.ManagedToUnmanagedRef, typeof(Bidirectional))]
[CustomMarshaller(typeof(string), MarshalMode.UnmanagedToManagedRef, typeof(Bidirectional))]
public static class StringViewMarshaller
{
    /// <summary>
    /// Encoding used for every managed and native <see cref="string" />
    /// crossing this marshaller. Defaults to UTF-8.
    /// Gamemodes targeting clients with Cyrillic chat usually set
    /// this to Windows-1251 at startup (requires <c>System.Text.Encoding.CodePages</c>
    /// + <c>Encoding.RegisterProvider(CodePagesEncodingProvider.Instance)</c>).
    /// </summary>
    /// <remarks>
    /// Setting this property changes the default of the whole game mode. Inside a scope created by
    /// <see cref="BeginScope" />, the property returns the encoding of the scope instead.
    /// </remarks>
    public static Encoding Encoding
    {
        get => EncodingScope.CurrentEncoding ?? _defaultEncoding;
        set => _defaultEncoding = value;
    }

    private static Encoding _defaultEncoding = Encoding.UTF8;

    /// <summary>
    /// Overrides <see cref="Encoding" /> for the current asynchronous control flow until the returned scope is disposed.
    /// </summary>
    /// <param name="encoding">The encoding to use.</param>
    /// <returns>The scope, which restores the previous encoding when disposed.</returns>
    /// <remarks>
    /// Event handlers which open.mp invokes while a call inside the scope is running also see the encoding of the scope.
    /// </remarks>
    public static EncodingScope BeginScope(Encoding encoding)
    {
        ArgumentNullException.ThrowIfNull(encoding);

        return new EncodingScope(encoding);
    }

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public ref struct ManagedToNative
    {
        public static int BufferSize => 128;

        private unsafe byte* _heapBuffer;
        private int _byteCount;

        private Span<byte> _buffer;

        public void FromManaged(string? managed, Span<byte> buffer)
        {
            _buffer = buffer;

            if (managed == null)
            {
                return;
            }

            // read once, so the byte count and the bytes always match
            var encoding = Encoding;
            _byteCount = encoding.GetByteCount(managed);

            if (_byteCount < buffer.Length)
            {
                encoding.GetBytes(managed, buffer[.._byteCount]);
                buffer[_byteCount] = 0;

                unsafe
                {
                    _heapBuffer = null;
                }
            }
            else
            {
                // buffer on stack too small, allocate on heap
                unsafe
                {
                    _heapBuffer = (byte*)Marshal.AllocHGlobal(_byteCount + 1);

                    var heapBuffer = new Span<byte>(_heapBuffer, _byteCount + 1)
                    {
                        [_byteCount] = 0
                    };
                    encoding.GetBytes(managed, heapBuffer);
                }
            }
        }

        public readonly unsafe StringView ToUnmanaged()
        {
            unsafe
            {
                return _heapBuffer == null
                    ? new StringView((byte*)Unsafe.AsPointer(ref _buffer.GetPinnableReference()), new Size(_byteCount))
                    : new StringView(_heapBuffer, new Size(_byteCount));
            }
        }

        public void Free()
        {
            unsafe
            {
                if (_heapBuffer != null)
                {
                    Marshal.FreeHGlobal((nint)_heapBuffer);
                    _heapBuffer = null;
                }
            }
        }
    }

    public static class NativeToManaged
    {
        public static string? ConvertToManaged(StringView unmanaged)
        {
            return unmanaged.ToString();
        }
    }

    public ref struct Bidirectional
    {
        private unsafe byte* _heapBuffer;
        private int _byteCount;
        private string? _result;

        public void FromManaged(string? managed)
        {
            if (managed == null)
            {
                return;
            }

            var encoding = Encoding;
            _byteCount = encoding.GetByteCount(managed);
            unsafe
            {
                _heapBuffer = (byte*)Marshal.AllocHGlobal(_byteCount + 1);

                var heapBuffer = new Span<byte>(_heapBuffer, _byteCount + 1)
                {
                    [_byteCount] = 0
                };
                encoding.GetBytes(managed, heapBuffer);
            }
        }

        public readonly unsafe StringView ToUnmanaged()
        {
            unsafe
            {
                return new StringView(_heapBuffer, new Size(_byteCount));
            }
        }

        public void FromUnmanaged(StringView value)
        {
            _result = value.ToString();
        }

        public readonly string? ToManaged()
        {
            return _result;
        }

        public void Free()
        {
            unsafe
            {
                if (_heapBuffer != null)
                {
                    Marshal.FreeHGlobal((nint)_heapBuffer);
                    _heapBuffer = null;
                    _byteCount = 0;
                }
            }
        }
    }
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
}