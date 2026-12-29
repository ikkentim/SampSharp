using System.Numerics;
using SampSharp.OpenMp.Core.Std;

namespace SampSharp.OpenMp.Core.Api;

// The encodings which open.mp uses in its packets and RPCs, in addition to plain values.
public readonly partial struct NetworkBitStream
{
    private const float CompressedVectorMagnitudeEpsilon = 0.00001f;

    /// <summary>
    /// Reads a string with its length in a single byte.
    /// </summary>
    /// <param name="value">The string which was read.</param>
    /// <returns><see langword="false" /> if there is not enough data left.</returns>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe bool ReadString8(out string value)
    {
        unsafe
        {
            value = string.Empty;
            return Read(out byte length) && ReadStringData(length, out value);
        }
    }

    /// <summary>
    /// Reads a string with its length in two bytes.
    /// </summary>
    /// <param name="value">The string which was read.</param>
    /// <returns><see langword="false" /> if there is not enough data left.</returns>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe bool ReadString16(out string value)
    {
        unsafe
        {
            value = string.Empty;
            return Read(out ushort length) && ReadStringData(length, out value);
        }
    }

    /// <summary>
    /// Reads a string with its length in four bytes.
    /// </summary>
    /// <param name="value">The string which was read.</param>
    /// <returns><see langword="false" /> if there is not enough data left.</returns>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe bool ReadString32(out string value)
    {
        unsafe
        {
            value = string.Empty;
            return Read(out uint length) && ReadStringData(length, out value);
        }
    }

    /// <summary>
    /// Writes a string with its length in a single byte.
    /// </summary>
    /// <param name="value">The string to write.</param>
    /// <exception cref="ArgumentException">The encoded string is longer than 255 bytes.</exception>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe void WriteString8(string value)
    {
        unsafe
        {
            var bytes = Encode(value, byte.MaxValue);
            Write((byte)bytes.Length);
            WriteBytes(bytes);
        }
    }

    /// <summary>
    /// Writes a string with its length in two bytes.
    /// </summary>
    /// <param name="value">The string to write.</param>
    /// <exception cref="ArgumentException">The encoded string is longer than 65535 bytes.</exception>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe void WriteString16(string value)
    {
        unsafe
        {
            var bytes = Encode(value, ushort.MaxValue);
            Write((ushort)bytes.Length);
            WriteBytes(bytes);
        }
    }

    /// <summary>
    /// Writes a string with its length in four bytes.
    /// </summary>
    /// <param name="value">The string to write.</param>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe void WriteString32(string value)
    {
        unsafe
        {
            var bytes = Encode(value, int.MaxValue);
            Write(bytes.Length);
            WriteBytes(bytes);
        }
    }

    /// <summary>
    /// Reads a Huffman compressed string.
    /// </summary>
    /// <param name="value">The string which was read.</param>
    /// <param name="maxLength">The maximum number of bytes of the string. The rest of a longer string is skipped.</param>
    /// <returns><see langword="false" /> if there is not enough data left.</returns>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe bool ReadCompressedString(out string value, int maxLength = 4096)
    {
        unsafe
        {
            ArgumentOutOfRangeException.ThrowIfNegative(maxLength);

            HandleGuard.ThrowIfEmpty(_handle, "NetworkBitStream.ReadCompressedString");

            var buffer = new byte[checked(maxLength + 1)];

            fixed (byte* ptr = buffer)
            {
                if (!NetworkBitStreamInterop.NetworkBitStream_readCompressedString(_handle, ptr, buffer.Length))
                {
                    value = string.Empty;
                    return false;
                }
            }

            var length = buffer.AsSpan().IndexOf((byte)0);
            value = StringViewMarshaller.Encoding.GetString(buffer, 0, length);
            return true;
        }
    }

    /// <summary>
    /// Writes a Huffman compressed string.
    /// </summary>
    /// <param name="value">The string to write. It ends at the first null character.</param>
    /// <exception cref="ArgumentException">The string is too long for this encoding.</exception>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe void WriteCompressedString(string value)
    {
        unsafe
        {
            ArgumentNullException.ThrowIfNull(value);

            HandleGuard.ThrowIfEmpty(_handle, "NetworkBitStream.WriteCompressedString");

            scoped StringViewMarshaller.ManagedToNative marshaller = new();

            try
            {
                Span<byte> buffer = stackalloc byte[StringViewMarshaller.ManagedToNative.BufferSize];
                marshaller.FromManaged(value, buffer);

                if (!NetworkBitStreamInterop.NetworkBitStream_writeCompressedString(_handle, marshaller.ToUnmanaged()))
                {
                    throw new ArgumentException("The string is too long to be compressed.", nameof(value));
                }
            }
            finally
            {
                marshaller.Free();
            }
        }
    }

    /// <summary>
    /// Reads a number between -1 and 1 which is stored in two bytes.
    /// </summary>
    /// <param name="value">The number which was read.</param>
    /// <returns><see langword="false" /> if there is not enough data left.</returns>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe bool ReadCompressedFloat(out float value)
    {
        unsafe
        {
            var success = Read(out ushort compressed);
            value = success ? compressed / 32767.5f - 1 : 0;
            return success;
        }
    }

    /// <summary>
    /// Writes a number between -1 and 1 in two bytes. A number outside this range is clamped to it.
    /// </summary>
    /// <param name="value">The number to write.</param>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe void WriteCompressedFloat(float value)
    {
        unsafe
        {
            Write((ushort)((Math.Clamp(value, -1, 1) + 1) * 32767.5f));
        }
    }

    /// <summary>
    /// Reads a vector which is stored as its length and its direction.
    /// </summary>
    /// <param name="value">The vector which was read.</param>
    /// <returns><see langword="false" /> if there is not enough data left.</returns>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe bool ReadCompressedVector3(out Vector3 value)
    {
        unsafe
        {
            value = default;

            if (!Read(out float magnitude))
            {
                return false;
            }

            if (!(magnitude > CompressedVectorMagnitudeEpsilon))
            {
                return true;
            }

            if (!ReadCompressedFloat(out var x) || !ReadCompressedFloat(out var y) || !ReadCompressedFloat(out var z))
            {
                return false;
            }

            value = new Vector3(x, y, z) * magnitude;
            return true;
        }
    }

    /// <summary>
    /// Writes a vector as its length and its direction, which loses some precision.
    /// </summary>
    /// <param name="value">The vector to write.</param>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe void WriteCompressedVector3(Vector3 value)
    {
        unsafe
        {
            var magnitude = value.Length();
            Write(magnitude);

            if (magnitude > CompressedVectorMagnitudeEpsilon)
            {
                value /= magnitude;
                WriteCompressedFloat(value.X);
                WriteCompressedFloat(value.Y);
                WriteCompressedFloat(value.Z);
            }
        }
    }

    /// <summary>
    /// Reads a normalized quaternion which is stored in 52 bits. A quaternion which is stored as four numbers is read
    /// using <see cref="Read{T}" />.
    /// </summary>
    /// <param name="value">The quaternion which was read.</param>
    /// <returns><see langword="false" /> if there is not enough data left.</returns>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe bool ReadNormalizedQuaternion(out GTAQuat value)
    {
        unsafe
        {
            value = default;

            if (GetNumberOfUnreadBits() < 4 + 3 * 16)
            {
                return false;
            }

            Read(out bool negativeW);
            Read(out bool negativeX);
            Read(out bool negativeY);
            Read(out bool negativeZ);
            Read(out ushort compressedX);
            Read(out ushort compressedY);
            Read(out ushort compressedZ);

            var x = compressedX / 65535.0f;
            var y = compressedY / 65535.0f;
            var z = compressedZ / 65535.0f;
            var w = MathF.Sqrt(Math.Max(0, 1 - x * x - y * y - z * z));

            value = new GTAQuat(negativeX ? -x : x, negativeY ? -y : y, negativeZ ? -z : z, negativeW ? -w : w);
            return true;
        }
    }

    /// <summary>
    /// Writes a normalized quaternion in 52 bits, which loses some precision. A quaternion which is stored as four
    /// numbers is written using <see cref="Write{T}" />.
    /// </summary>
    /// <param name="value">The quaternion to write.</param>
    /// <safety>The bit stream must still exist: not after the event handler which received it has returned, or after its
    /// owner has been disposed.</safety>
    public unsafe void WriteNormalizedQuaternion(GTAQuat value)
    {
        unsafe
        {
            Write(value.W < 0);
            Write(value.X < 0);
            Write(value.Y < 0);
            Write(value.Z < 0);
            Write((ushort)(Math.Abs((double)value.X) * 65535.0));
            Write((ushort)(Math.Abs((double)value.Y) * 65535.0));
            Write((ushort)(Math.Abs((double)value.Z) * 65535.0));
        }
    }

    private unsafe bool ReadStringData(uint length, out string value)
    {
        unsafe
        {
            // Check before allocating: the length may come from a client.
            if (length > GetNumberOfUnreadBits() / 8)
            {
                value = string.Empty;
                return false;
            }

            var bytes = new byte[length];
            var success = ReadBytes(bytes);
            value = StringViewMarshaller.Encoding.GetString(bytes);
            return success;
        }
    }

    private static byte[] Encode(string value, int maxLength)
    {
        ArgumentNullException.ThrowIfNull(value);

        var bytes = StringViewMarshaller.Encoding.GetBytes(value);

        if (bytes.Length > maxLength)
        {
            throw new ArgumentException($"The encoded string is longer than {maxLength} bytes.", nameof(value));
        }

        return bytes;
    }
}
