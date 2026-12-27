using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// Represents an array of vehicle models.
/// </summary>
/// <remarks>
/// This struct is read directly from unmanaged memory and therefore may not contain references to managed objects.
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public readonly struct VehicleModelsArray
{
    private readonly Buffer _buffer;

    /// <summary>
    /// Gets a copy of the values.
    /// </summary>
    public byte[] Values => ((ReadOnlySpan<byte>)_buffer).ToArray();

    [InlineArray(OpenMpConstants.MAX_VEHICLE_MODELS)]
    private struct Buffer
    {
        private byte _element;
    }
}
