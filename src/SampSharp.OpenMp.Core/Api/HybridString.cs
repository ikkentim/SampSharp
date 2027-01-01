using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using SampSharp.OpenMp.Core.Std;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// Represents a string that can be either stack-allocated or heap-allocated.
/// </summary>
[NumberedTypeGenerator(nameof(Size), 24)]
[NumberedTypeGenerator(nameof(Size), 25)]
[NumberedTypeGenerator(nameof(Size), 32)]
[NumberedTypeGenerator(nameof(Size), 46)]
[StructLayout(LayoutKind.Sequential)]
[DebuggerDisplay("{DebuggerDisplay(),nq}")]
public readonly struct HybridString16
{
    private const int Size = 16;
        
    // First bit is 1 if dynamic and 0 if static; the rest are the length
    private readonly Size _lenDynamic;
        
    [MarshalAs(UnmanagedType.ByValArray, SizeConst = Size)]
    private readonly byte[]? _static;

    /// <summary>
    /// Initializes a new instance of the <see cref="HybridString16" /> struct.
    /// </summary>
    /// <param name="inp">The value to set.</param>
    /// <remarks>
    /// A value which does not fit in the static storage is stored in unmanaged memory, which must be freed with <see cref="Free" />.
    /// </remarks>
    public HybridString16(string? inp)
    {
        _static = new byte[Size];

        if (inp == null)
        {
            return;
        }

        var encoding = Encoding;
        var length = encoding.GetByteCount(inp);

        if (length < Size) // last byte is for null terminator
        {
            encoding.GetBytes(inp, 0, inp.Length, _static, 0);
            _lenDynamic = new Size(new nint((long)length << 1));
        }
        else
        {
            var storage = HybridStringDynamicStorage.Allocate(length + 1);

            unsafe
            {
                var data = new Span<byte>(storage.Data, length + 1);
                encoding.GetBytes(inp, data);
                data[length] = 0;
            }

            MemoryMarshal.Write(_static, in storage);
            _lenDynamic = new Size(new nint(((long)length << 1) | 1));
        }
    }

    /// <summary>
    /// Frees the unmanaged memory of a dynamic string. Does nothing for a static string.
    /// </summary>
    /// <safety>
    /// This string and its copies share the memory, so none of them may be used or freed afterwards. A string which has
    /// been read from open.mp must not be freed, as open.mp owns its memory.
    /// </safety>
    public unsafe void Free()
    {
        if (!IsDynamic)
        {
            return;
        }

        var storage = GetDynamicStorage();

        unsafe
        {
            storage.FreePointer((nint)storage.Data);
        }
    }

    /// <summary>
    /// Copies the value of this <see cref="HybridString16" /> to a destination <see cref="Span{T}" />.
    /// </summary>
    /// <param name="dest">The destination span.</param>
    public void CopyTo(Span<byte> dest)
    {
        MemoryMarshal.Cast<byte, Size>(dest)[0] = Length;

        AsSpan().CopyTo(dest[Std.Size.Length..]);
    }

    /// <summary>
    /// Gets a value indicating whether the string is dynamic (heap allocated).
    /// </summary>
    public bool IsDynamic
    {
        get
        {
            return (_lenDynamic.Value.ToInt64() & 1) != 0;
        }
    }

    /// <summary>
    /// Gets the length of the string.
    /// </summary>
    public int Length
    {
        get
        {
            return (int)(_lenDynamic.Value.ToInt64() >> 1);
        }
    }

    /// <summary>
    /// Gets a span representing this string.
    /// </summary>
    /// <returns>The span representing this string.</returns>
    public Span<byte> AsSpan()
    {
        unsafe
        {
            return IsDynamic
                ? new Span<byte>(GetDynamicStorage().Data, Length)
                : new Span<byte>(_static, 0, Length);
        }
    }
    
    private HybridStringDynamicStorage GetDynamicStorage()
    {
        unsafe
        {
            fixed (byte* ptr = _static)
            {
                return *(HybridStringDynamicStorage*)ptr;
            }
        }
    }

    /// <inheritdoc />
    public override string ToString()
    {
        return Encoding.GetString(AsSpan());
    }

    internal string DebuggerDisplay()
    {
        string value;

        try
        {
            value = ToString();
        }
        catch
        {
            value = "<error>";
        }
        return $"HybridString<{Size}> {{Length = {Length}, IsDynamic = {IsDynamic}, Value = {value}}}";
    }

    private static Encoding Encoding => StringViewMarshaller.Encoding;
}