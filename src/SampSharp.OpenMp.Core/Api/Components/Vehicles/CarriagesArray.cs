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
    // one field per element of OpenMpConstants.MAX_VEHICLE_CARRIAGES
    private readonly IVehicle _first;
    private readonly IVehicle _second;
    private readonly IVehicle _third;

    /// <summary>
    /// Gets a copy of the vehicles representing the carriages.
    /// </summary>
    public IVehicle[] Values => [_first, _second, _third];
}
