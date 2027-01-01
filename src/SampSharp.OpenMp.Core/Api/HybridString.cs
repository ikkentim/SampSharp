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
    /// <param name="inp">The value to set. A value which does not fit is truncated.</param>
    public HybridString16(string? inp)
    {
        _static = new byte[Size];

        if (inp == null)
        {
            return;
        }

        var bytes = Encoding.GetBytes(inp);
        var length = Math.Min(bytes.Length, Size - 1); // last byte is for null terminator

        // Do not cut a character in half: step back over the continuation bytes of UTF-8
        while (length > 0 && length < bytes.Length && (bytes[length] & 0xC0) == 0x80)
        {
            length--;
        }

        bytes.AsSpan(0, length).CopyTo(_static);
        _lenDynamic = new Size(new nint((long)length << 1));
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

    private static Encoding Encoding => Encoding.UTF8;
}