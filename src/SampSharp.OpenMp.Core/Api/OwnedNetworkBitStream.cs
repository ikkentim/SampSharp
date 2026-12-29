namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// Owns a bit stream which was created using <see cref="NetworkBitStream.Create" /> and frees it when disposed.
/// </summary>
public sealed class OwnedNetworkBitStream : IDisposable
{
    private NetworkBitStream _stream;

    internal OwnedNetworkBitStream(NetworkBitStream stream)
    {
        _stream = stream;
    }

    /// <summary>
    /// Gets the bit stream. It must not be used after this object has been disposed.
    /// </summary>
    /// <exception cref="ObjectDisposedException">This object has been disposed.</exception>
    public NetworkBitStream Stream
    {
        get
        {
            ObjectDisposedException.ThrowIf(!_stream.HasValue, this);
            return _stream;
        }
    }

    /// <summary>
    /// Frees the bit stream.
    /// </summary>
    public void Dispose()
    {
        if (_stream.HasValue)
        {
            unsafe
            {
                NetworkBitStreamInterop.NetworkBitStream_delete(_stream.Handle);
            }
            _stream = default;
        }
    }
}
