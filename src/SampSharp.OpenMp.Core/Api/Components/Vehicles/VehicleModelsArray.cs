using System.Runtime.InteropServices;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// Represents an array of vehicle models.
/// </summary>
/// <remarks>
/// This struct is read directly from unmanaged memory and therefore may not contain references to managed objects.
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe struct VehicleModelsArray
{
    private readonly Buffer _buffer;

    /// <summary>
    /// Gets a copy of the values.
    /// </summary>
    public byte[] Values
    {
        get
        {
            fixed (byte* ptr = _buffer.Items)
            {
                return new ReadOnlySpan<byte>(ptr, OpenMpConstants.MAX_VEHICLE_MODELS).ToArray();
            }
        }
    }

    private struct Buffer
    {
        public fixed byte Items[OpenMpConstants.MAX_VEHICLE_MODELS];
    }
}
