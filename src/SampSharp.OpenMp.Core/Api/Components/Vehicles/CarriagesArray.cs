using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// Represents an array of carriages linked to a vehicle.
/// </summary>
/// <remarks>
/// This struct is read directly from unmanaged memory and therefore may not contain references to managed objects.
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public readonly struct CarriagesArray
{
    private readonly Buffer _buffer;

    /// <summary>
    /// Gets a copy of the vehicles representing the carriages.
    /// </summary>
    public IVehicle[] Values => ((ReadOnlySpan<IVehicle>)_buffer).ToArray();

    [InlineArray(OpenMpConstants.MAX_VEHICLE_CARRIAGES)]
    private struct Buffer
    {
        private IVehicle _element;
    }
}
