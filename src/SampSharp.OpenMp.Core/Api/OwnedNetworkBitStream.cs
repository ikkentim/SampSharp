namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// Owns a bit stream which was created using <see cref="NetworkBitStream.Create" /> and frees it when disposed.
/// </summary>
public sealed class OwnedNetworkBitStream : IDisposable
{
    internal OwnedNetworkBitStream(nint handle)
    {
        Handle = handle;
    }

    internal nint Handle { get; private set; }

    /// <summary>
    /// Gets the bit stream. Using it after this object has been disposed throws.
    /// </summary>
    /// <exception cref="ObjectDisposedException">This object has been disposed.</exception>
    public NetworkBitStream Stream
    {
        get
        {
            ObjectDisposedException.ThrowIf(Handle == 0, this);
            return new NetworkBitStream(this);
        }
    }

    /// <summary>
    /// Frees the bit stream.
    /// </summary>
    public void Dispose()
    {
        if (Handle != 0)
        {
            unsafe
            {
                NetworkBitStreamInterop.NetworkBitStream_delete(Handle);
            }

            Handle = 0;
        }
    }
}
