using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Runtime.CompilerServices;
using SampSharp.OpenMp.Core.Std;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <c>NetworkBitStream</c>: the data of a network packet or RPC.
/// </summary>
/// <remarks>
/// <para>
/// A bit stream which is passed to a network event handler belongs to the server and is only valid until the handler
/// returns. As this is a <c>ref struct</c>, it cannot be stored in a field, captured by a lambda or used across an
/// <c>await</c>. Use <see cref="Create" /> to create a bit stream of your own.
/// </para>
/// <para>
/// Values are not byte aligned: a <see cref="bool" /> takes a single bit. Data which was received from a client is not
/// validated in any way.
/// </para>
/// </remarks>
[NativeMarshalling(typeof(NetworkBitStreamMarshaller))]
public readonly ref partial struct NetworkBitStream
{
    private readonly nint _handle;
    private readonly OwnedNetworkBitStream? _owner;

    /// <summary>
    /// Initializes a new instance of the <see cref="NetworkBitStream" /> struct for a bit stream which is owned by open.mp.
    /// </summary>
    /// <param name="handle">The pointer handle.</param>
    /// <safety>
    /// <paramref name="handle" /> must be zero or point to a bit stream which exists for as long as this value is in scope.
    /// </safety>
    public unsafe NetworkBitStream(nint handle)
    {
        _handle = handle;
    }

    internal NetworkBitStream(OwnedNetworkBitStream owner)
    {
        _owner = owner;
    }

    /// <summary>
    /// Gets the handle, which is 0 once the owner of the bit stream has been disposed.
    /// </summary>
    public nint Handle => _owner is null ? _handle : _owner.Handle;

    /// <summary>
    /// Gets a value indicating whether this value refers to a bit stream.
    /// </summary>
    public bool HasValue => Handle != 0;

    /// <summary>
    /// Creates an empty bit stream, which is freed when the returned object is disposed.
    /// </summary>
    /// <returns>The owner of the new bit stream.</returns>
    public static OwnedNetworkBitStream Create()
    {
        unsafe
        {
            return new OwnedNetworkBitStream(NetworkBitStreamInterop.NetworkBitStream_create());
        }
    }

    /// <summary>
    /// Removes all data and moves the read and write positions to the start.
    /// </summary>
    public void Reset()
    {
        var handle = RequireHandle(nameof(Reset));

        unsafe
        {
            NativeReset(handle);
        }
    }

    /// <summary>
    /// Moves the read position to the start of the data.
    /// </summary>
    public void ResetReadPointer()
    {
        var handle = RequireHandle(nameof(ResetReadPointer));

        unsafe
        {
            NativeResetReadPointer(handle);
        }
    }

    /// <summary>
    /// Moves the write position to the start, which removes all data.
    /// </summary>
    public void ResetWritePointer()
    {
        var handle = RequireHandle(nameof(ResetWritePointer));

        unsafe
        {
            NativeResetWritePointer(handle);
        }
    }

    /// <summary>
    /// Gets the length of the data in bits. This is also the write position.
    /// </summary>
    /// <returns>The number of bits.</returns>
    public int GetNumberOfBitsUsed()
    {
        var handle = RequireHandle(nameof(GetNumberOfBitsUsed));

        unsafe
        {
            return NativeGetNumberOfBitsUsed(handle);
        }
    }

    /// <summary>
    /// Gets the read position in bits.
    /// </summary>
    /// <returns>The read position.</returns>
    public int GetReadOffset()
    {
        var handle = RequireHandle(nameof(GetReadOffset));

        unsafe
        {
            return NativeGetReadOffset(handle);
        }
    }

    /// <summary>
    /// Gets the number of bits which have not been read yet.
    /// </summary>
    /// <returns>The number of bits.</returns>
    public int GetNumberOfUnreadBits()
    {
        var handle = RequireHandle(nameof(GetNumberOfUnreadBits));

        unsafe
        {
            return NativeGetNumberOfUnreadBits(handle);
        }
    }

    /// <summary>
    /// Gets the length of the data in bytes, rounded up.
    /// </summary>
    /// <returns>The number of bytes.</returns>
    public int GetNumberOfBytesUsed()
    {
        return (GetNumberOfBitsUsed() + 7) / 8;
    }

    /// <summary>
    /// Gets the data of the bit stream. The span points to native memory.
    /// </summary>
    /// <returns>The data.</returns>
    /// <safety>
    /// The span must not be used after the next write, after the event handler which received the bit stream has returned,
    /// or after the owner of the bit stream has been disposed.
    /// </safety>
    public unsafe ReadOnlySpan<byte> GetData()
    {
        var handle = RequireHandle(nameof(GetData));
        var length = GetNumberOfBytesUsed();

        unsafe
        {
            return new ReadOnlySpan<byte>(NativeGetData(handle), length);
        }
    }

    /// <summary>
    /// Moves the read position.
    /// </summary>
    /// <param name="offset">The position in bits.</param>
    /// <exception cref="ArgumentOutOfRangeException">The position is outside the data.</exception>
    public void SetReadOffset(int offset)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(offset, GetNumberOfBitsUsed());

        SetReadOffsetUnchecked(offset);
    }

    /// <summary>
    /// Moves the write position back. The data after the position is removed, so it must be written again.
    /// </summary>
    /// <param name="offset">The position in bits. This is a multiple of 8, or the current length.</param>
    /// <exception cref="ArgumentOutOfRangeException">The position is outside the data.</exception>
    /// <exception cref="ArgumentException">The position is not on a byte boundary.</exception>
    public void SetWriteOffset(int offset)
    {
        var length = GetNumberOfBitsUsed();

        ArgumentOutOfRangeException.ThrowIfNegative(offset);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(offset, length);

        // Writing from the middle of a byte combines the new bits with the old ones.
        if (offset % 8 != 0 && offset != length)
        {
            throw new ArgumentException("The position must be a multiple of 8 or the current length.", nameof(offset));
        }

        var handle = RequireHandle(nameof(SetWriteOffset));

        unsafe
        {
            NativeSetWriteOffset(handle, offset);
        }
    }

    /// <summary>
    /// Skips data without reading it.
    /// </summary>
    /// <param name="numberOfBits">The number of bits to skip.</param>
    /// <returns><see langword="false" /> if there are not that many bits left to read; nothing is skipped then.</returns>
    public bool IgnoreBits(int numberOfBits)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(numberOfBits);

        if (numberOfBits > GetNumberOfUnreadBits())
        {
            return false;
        }

        SetReadOffsetUnchecked(GetReadOffset() + numberOfBits);
        return true;
    }

    /// <summary>
    /// Reads a number of bits.
    /// </summary>
    /// <param name="destination">The buffer to read into.</param>
    /// <param name="numberOfBits">The number of bits to read.</param>
    /// <param name="rightAligned">
    /// Whether the bits of a last, partial byte are stored in its least significant bits, as they are in a number.
    /// </param>
    /// <returns><see langword="false" /> if there are not that many bits left to read; nothing is read then.</returns>
    public bool ReadBits(Span<byte> destination, int numberOfBits, bool rightAligned = true)
    {
        ThrowIfOutOfBounds(numberOfBits, destination.Length);

        if (numberOfBits == 0)
        {
            return true;
        }

        var handle = RequireHandle(nameof(ReadBits));

        unsafe
        {
            fixed (byte* ptr = destination)
            {
                return NativeReadBits(handle, ptr, numberOfBits, rightAligned);
            }
        }
    }

    /// <summary>
    /// Writes a number of bits.
    /// </summary>
    /// <param name="source">The buffer to write from.</param>
    /// <param name="numberOfBits">The number of bits to write.</param>
    /// <param name="rightAligned">
    /// Whether the bits of a last, partial byte are taken from its least significant bits, as they are in a number.
    /// </param>
    public void WriteBits(ReadOnlySpan<byte> source, int numberOfBits, bool rightAligned = true)
    {
        ThrowIfOutOfBounds(numberOfBits, source.Length);

        if (numberOfBits == 0)
        {
            return;
        }

        var handle = RequireHandle(nameof(WriteBits));

        unsafe
        {
            fixed (byte* ptr = source)
            {
                NativeWriteBits(handle, ptr, numberOfBits, rightAligned);
            }
        }
    }

    /// <summary>
    /// Reads bytes until the buffer is full.
    /// </summary>
    /// <param name="destination">The buffer to read into.</param>
    /// <returns><see langword="false" /> if there is not enough data left; nothing is read then.</returns>
    public bool ReadBytes(Span<byte> destination)
    {
        return ReadBits(destination, checked(destination.Length * 8));
    }

    /// <summary>
    /// Writes bytes.
    /// </summary>
    /// <param name="source">The bytes to write.</param>
    public void WriteBytes(ReadOnlySpan<byte> source)
    {
        WriteBits(source, checked(source.Length * 8));
    }

    /// <summary>
    /// Reads a value. A <see cref="bool" /> is read as a single bit; any other type as its bytes in memory, which is how
    /// open.mp stores numbers, enums and vectors.
    /// </summary>
    /// <typeparam name="T">The type of the value. It must not contain pointers or handles.</typeparam>
    /// <param name="value">The value which was read.</param>
    /// <returns><see langword="false" /> if there is not enough data left.</returns>
    /// <exception cref="NotSupportedException">
    /// <typeparamref name="T" /> contains a pointer, a handle or an <see cref="nint" />. Its value would be chosen by the
    /// sender of the data.
    /// </exception>
    public bool Read<T>(out T value) where T : unmanaged
    {
        if (!BitStreamValue<T>.CanBeRead)
        {
            throw new NotSupportedException($"Cannot read a '{typeof(T)}' from a bit stream, as it contains a pointer or a handle.");
        }

        var handle = RequireHandle(nameof(Read));

        unsafe
        {
            if (typeof(T) == typeof(bool))
            {
                byte bit = 0;
                var success = NativeReadBits(handle, &bit, 1, true);
                var result = bit != 0;
                value = Unsafe.As<bool, T>(ref result);
                return success;
            }

            T buffer = default;
            if (!NativeReadBits(handle, (byte*)&buffer, sizeof(T) * 8, true))
            {
                value = default;
                return false;
            }

            value = buffer;
            return true;
        }
    }

    /// <summary>
    /// Writes a value. A <see cref="bool" /> is written as a single bit; any other type as its bytes in memory, which is
    /// how open.mp stores numbers, enums and vectors.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value to write.</param>
    public void Write<T>(T value) where T : unmanaged
    {
        var handle = RequireHandle(nameof(Write));

        unsafe
        {
            if (typeof(T) == typeof(bool))
            {
                var bit = Unsafe.As<T, bool>(ref value) ? (byte)1 : (byte)0;
                NativeWriteBits(handle, &bit, 1, true);
                return;
            }

            NativeWriteBits(handle, (byte*)&value, sizeof(T) * 8, true);
        }
    }

    // open.mp expects the length of the data which it sends in bits.
    internal unsafe SpanLite<byte> AsBitSpan()
    {
        var handle = RequireHandle(nameof(AsBitSpan));
        var length = GetNumberOfBitsUsed();

        unsafe
        {
            return new SpanLite<byte>(NativeGetData(handle), length);
        }
    }

    // the handle of a stream of which the owner has been disposed is 0
    private nint RequireHandle(string member)
    {
        var handle = Handle;
        HandleGuard.ThrowIfEmpty(handle, $"NetworkBitStream.{member}");
        return handle;
    }

    private void SetReadOffsetUnchecked(int offset)
    {
        var handle = RequireHandle(nameof(SetReadOffset));

        unsafe
        {
            NativeSetReadOffset(handle, offset);
        }
    }

    private static void ThrowIfOutOfBounds(int numberOfBits, int bufferLength)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(numberOfBits);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(numberOfBits, bufferLength * 8L);
    }

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "NetworkBitStream_reset", ExactSpelling = true)]
    private static unsafe extern void NativeReset(nint handle_);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "NetworkBitStream_resetReadPointer", ExactSpelling = true)]
    private static unsafe extern void NativeResetReadPointer(nint handle_);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "NetworkBitStream_resetWritePointer", ExactSpelling = true)]
    private static unsafe extern void NativeResetWritePointer(nint handle_);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "NetworkBitStream_GetNumberOfBitsUsed", ExactSpelling = true)]
    private static unsafe extern int NativeGetNumberOfBitsUsed(nint handle_);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "NetworkBitStream_GetReadOffset", ExactSpelling = true)]
    private static unsafe extern int NativeGetReadOffset(nint handle_);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "NetworkBitStream_GetNumberOfUnreadBits", ExactSpelling = true)]
    private static unsafe extern int NativeGetNumberOfUnreadBits(nint handle_);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "NetworkBitStream_GetData", ExactSpelling = true)]
    private static unsafe extern byte* NativeGetData(nint handle_);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "NetworkBitStream_SetReadOffset", ExactSpelling = true)]
    private static unsafe extern void NativeSetReadOffset(nint handle_, int offset);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "NetworkBitStream_SetWriteOffset", ExactSpelling = true)]
    private static unsafe extern void NativeSetWriteOffset(nint handle_, int offset);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "NetworkBitStream_ReadBits", ExactSpelling = true)]
    private static unsafe extern BlittableBoolean NativeReadBits(nint handle_, byte* output, int numberOfBits, BlittableBoolean alignBitsToRight);

    [DllImport("SampSharp", CallingConvention = CallingConvention.Cdecl, EntryPoint = "NetworkBitStream_WriteBits", ExactSpelling = true)]
    private static unsafe extern void NativeWriteBits(nint handle_, byte* input, int numberOfBits, BlittableBoolean rightAlignedBits);
}

/// <summary>
/// Marshals a bit stream which open.mp passes to an event handler. Used by generated code.
/// </summary>
[CustomMarshaller(typeof(NetworkBitStream), MarshalMode.Default, typeof(NetworkBitStreamMarshaller))]
public static class NetworkBitStreamMarshaller
{
    /// <summary>
    /// Gets the handle of a bit stream.
    /// </summary>
    /// <param name="managed">The bit stream.</param>
    /// <returns>The handle.</returns>
    public static nint ConvertToUnmanaged(NetworkBitStream managed)
    {
        return managed.Handle;
    }

    /// <summary>
    /// Wraps the handle of a bit stream which open.mp passes to a handler.
    /// </summary>
    /// <param name="unmanaged">The handle.</param>
    /// <returns>The bit stream.</returns>
    public static NetworkBitStream ConvertToManaged(nint unmanaged)
    {
        unsafe
        {
            return new NetworkBitStream(unmanaged);
        }
    }
}

// Reading a pointer or a handle would let the sender of the data choose an address, which safe members then use.
file static class BitStreamValue<T> where T : unmanaged
{
    public static readonly bool CanBeRead = !ContainsAddress(typeof(T));

    private static bool ContainsAddress(Type type)
    {
        if (type.IsPointer || type.IsFunctionPointer || type == typeof(nint) || type == typeof(nuint))
        {
            return true;
        }

        if (type.IsPrimitive || type.IsEnum)
        {
            return false;
        }

        return type
            .GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .Any(x => ContainsAddress(x.FieldType));
    }
}
