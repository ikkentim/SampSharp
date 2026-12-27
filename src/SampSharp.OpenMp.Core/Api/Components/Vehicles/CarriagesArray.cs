using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// Represents an array of carriages linked to a vehicle.
/// </summary>
/// <remarks>
/// This struct is read directly from unmanaged memory and therefore may not contain references to managed objects.
/// When obtained by reference from an open.mp object, the data is only valid for as long as that object exists.
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public readonly struct CarriagesArray
{
    private readonly Buffer _buffer;

    /// <summary>
    /// Gets the vehicles representing the carriages. The span refers to the data of this instance; use <c>ToArray()</c> to keep a copy.
    /// </summary>
    [UnscopedRef]
    public ReadOnlySpan<IVehicle> Values => _buffer;

    [InlineArray(OpenMpConstants.MAX_VEHICLE_CARRIAGES)]
    private struct Buffer
    {
        private IVehicle _element;
    }
}
