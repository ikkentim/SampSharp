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
/// returns. Do not store it. Use <see cref="Create" /> to create a bit stream of your own.
/// </para>
/// <para>
/// Values are not byte aligned: a <see cref="bool" /> takes a single bit. Data which was received from a client is not
/// validated in any way.
/// </para>
/// </remarks>
[OpenMpApi]
public readonly partial struct NetworkBitStream
{
    /// <summary>
    /// Creates an empty bit stream, which is freed when the returned object is disposed.
    /// </summary>
    /// <returns>The owner of the new bit stream.</returns>
    public static OwnedNetworkBitStream Create()
    {
        unsafe
        {
            return new OwnedNetworkBitStream(new NetworkBitStream(NetworkBitStreamInterop.NetworkBitStream_create()));
        }
    }

    /// <summary>
    /// Removes all data and moves the read and write positions to the start.
    /// </summary>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe partial void Reset();

    /// <summary>
    /// Moves the read position to the start of the data.
    /// </summary>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe partial void ResetReadPointer();

    /// <summary>
    /// Moves the write position to the start, which removes all data.
    /// </summary>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe partial void ResetWritePointer();

    /// <summary>
    /// Gets the length of the data in bits. This is also the write position.
    /// </summary>
    /// <returns>The number of bits.</returns>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    [OpenMpApiFunction("GetNumberOfBitsUsed")]
    public unsafe partial int GetNumberOfBitsUsed();

    /// <summary>
    /// Gets the read position in bits.
    /// </summary>
    /// <returns>The read position.</returns>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    [OpenMpApiFunction("GetReadOffset")]
    public unsafe partial int GetReadOffset();

    /// <summary>
    /// Gets the number of bits which have not been read yet.
    /// </summary>
    /// <returns>The number of bits.</returns>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    [OpenMpApiFunction("GetNumberOfUnreadBits")]
    public unsafe partial int GetNumberOfUnreadBits();

    /// <summary>
    /// Gets the length of the data in bytes, rounded up.
    /// </summary>
    /// <returns>The number of bytes.</returns>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe int GetNumberOfBytesUsed()
    {
        unsafe
        {
            return (GetNumberOfBitsUsed() + 7) / 8;
        }
    }

    /// <summary>
    /// Gets the data of the bit stream. The span points to native memory and is only valid until the next write.
    /// It must not be used after the bit stream has ceased to exist.
    /// </summary>
    /// <returns>The data.</returns>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe ReadOnlySpan<byte> GetData()
    {
        unsafe
        {
            return new ReadOnlySpan<byte>(GetDataPointer(), GetNumberOfBytesUsed());
        }
    }

    /// <summary>
    /// Moves the read position.
    /// </summary>
    /// <param name="offset">The position in bits.</param>
    /// <exception cref="ArgumentOutOfRangeException">The position is outside the data.</exception>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe void SetReadOffset(int offset)
    {
        unsafe
        {
            ArgumentOutOfRangeException.ThrowIfNegative(offset);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(offset, GetNumberOfBitsUsed());

            SetReadOffsetNative(offset);
        }
    }

    /// <summary>
    /// Moves the write position back. The data after the position is removed, so it must be written again.
    /// </summary>
    /// <param name="offset">The position in bits. This is a multiple of 8, or the current length.</param>
    /// <exception cref="ArgumentOutOfRangeException">The position is outside the data.</exception>
    /// <exception cref="ArgumentException">The position is not on a byte boundary.</exception>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe void SetWriteOffset(int offset)
    {
        unsafe
        {
            var length = GetNumberOfBitsUsed();

            ArgumentOutOfRangeException.ThrowIfNegative(offset);
            ArgumentOutOfRangeException.ThrowIfGreaterThan(offset, length);

            // Writing from the middle of a byte combines the new bits with the old ones.
            if (offset % 8 != 0 && offset != length)
            {
                throw new ArgumentException("The position must be a multiple of 8 or the current length.", nameof(offset));
            }

            SetWriteOffsetNative(offset);
        }
    }

    /// <summary>
    /// Skips data without reading it.
    /// </summary>
    /// <param name="numberOfBits">The number of bits to skip.</param>
    /// <returns><see langword="false" /> if there are not that many bits left to read; nothing is skipped then.</returns>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe bool IgnoreBits(int numberOfBits)
    {
        unsafe
        {
            ArgumentOutOfRangeException.ThrowIfNegative(numberOfBits);

            if (numberOfBits > GetNumberOfUnreadBits())
            {
                return false;
            }

            SetReadOffsetNative(GetReadOffset() + numberOfBits);
            return true;
        }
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
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe bool ReadBits(Span<byte> destination, int numberOfBits, bool rightAligned = true)
    {
        unsafe
        {
            ThrowIfOutOfBounds(numberOfBits, destination.Length);

            if (numberOfBits == 0)
            {
                return true;
            }

            fixed (byte* ptr = destination)
            {
                return ReadBitsNative(ptr, numberOfBits, rightAligned);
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
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe void WriteBits(ReadOnlySpan<byte> source, int numberOfBits, bool rightAligned = true)
    {
        unsafe
        {
            ThrowIfOutOfBounds(numberOfBits, source.Length);

            if (numberOfBits == 0)
            {
                return;
            }

            fixed (byte* ptr = source)
            {
                WriteBitsNative(ptr, numberOfBits, rightAligned);
            }
        }
    }

    /// <summary>
    /// Reads bytes until the buffer is full.
    /// </summary>
    /// <param name="destination">The buffer to read into.</param>
    /// <returns><see langword="false" /> if there is not enough data left; nothing is read then.</returns>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe bool ReadBytes(Span<byte> destination)
    {
        unsafe
        {
            return ReadBits(destination, checked(destination.Length * 8));
        }
    }

    /// <summary>
    /// Writes bytes.
    /// </summary>
    /// <param name="source">The bytes to write.</param>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe void WriteBytes(ReadOnlySpan<byte> source)
    {
        unsafe
        {
            WriteBits(source, checked(source.Length * 8));
        }
    }

    /// <summary>
    /// Reads a value. A <see cref="bool" /> is read as a single bit; any other type as its bytes in memory, which is how
    /// open.mp stores numbers, enums and vectors.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value which was read.</param>
    /// <returns><see langword="false" /> if there is not enough data left.</returns>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe bool Read<T>(out T value) where T : unmanaged
    {
        unsafe
        {
            if (typeof(T) == typeof(bool))
            {
                byte bit = 0;
                var success = ReadBitsNative(&bit, 1, true);
                var result = bit != 0;
                value = Unsafe.As<bool, T>(ref result);
                return success;
            }

            T buffer = default;
            if (!ReadBitsNative((byte*)&buffer, sizeof(T) * 8, true))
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
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe void Write<T>(T value) where T : unmanaged
    {
        unsafe
        {
            if (typeof(T) == typeof(bool))
            {
                var bit = Unsafe.As<T, bool>(ref value) ? (byte)1 : (byte)0;
                WriteBitsNative(&bit, 1, true);
                return;
            }

            WriteBitsNative((byte*)&value, sizeof(T) * 8, true);
        }
    }

    // open.mp expects the length of the data which it sends in bits.
    internal unsafe SpanLite<byte> AsBitSpan()
    {
        unsafe
        {
            return new SpanLite<byte>(GetDataPointer(), GetNumberOfBitsUsed());
        }
    }

    private static void ThrowIfOutOfBounds(int numberOfBits, int bufferLength)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(numberOfBits);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(numberOfBits, bufferLength * 8L);
    }

    [OpenMpApiFunction("GetData")]
    private unsafe partial byte* GetDataPointer();

    [OpenMpApiFunction("SetReadOffset")]
    private unsafe partial void SetReadOffsetNative(int offset);

    [OpenMpApiFunction("SetWriteOffset")]
    private unsafe partial void SetWriteOffsetNative(int offset);

    [OpenMpApiFunction("ReadBits")]
    private unsafe partial bool ReadBitsNative(byte* output, int numberOfBits, bool alignBitsToRight);

    [OpenMpApiFunction("WriteBits")]
    private unsafe partial void WriteBitsNative(byte* input, int numberOfBits, bool rightAlignedBits);
}
