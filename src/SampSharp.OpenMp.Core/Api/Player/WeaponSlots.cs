using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// Represents the weapon slots of a player, containing data for each weapon slot.
/// </summary>
/// <remarks>
/// This struct is read directly from unmanaged memory and therefore may not contain references to managed objects.
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public readonly struct WeaponSlots
{
    /// <summary>
    /// The maximum number of weapon slots available.
    /// </summary>
    public const int MAX_WEAPON_SLOTS = 13;

    private readonly Buffer _buffer;

    /// <summary>
    /// Initializes a new instance of the <see cref="WeaponSlots" /> struct.
    /// </summary>
    /// <param name="data">The array of weapon slot data.</param>
    /// <exception cref="ArgumentException">Thrown if the length of <paramref name="data" /> is not equal to <see cref="MAX_WEAPON_SLOTS" />.</exception>
    public WeaponSlots(WeaponSlotData[] data)
    {
        ArgumentNullException.ThrowIfNull(data);

        if (data.Length != MAX_WEAPON_SLOTS)
        {
            throw new ArgumentException("Slot count should be MAX_WEAPON_SLOTS", nameof(data));
        }

        data.CopyTo((Span<WeaponSlotData>)_buffer);
    }

    /// <summary>
    /// Gets the weapon slot data, where each index corresponds to a specific weapon slot. The span refers to the data of this instance; use <c>ToArray()</c> to keep a copy.
    /// </summary>
    [UnscopedRef]
    public ReadOnlySpan<WeaponSlotData> Data => _buffer;

    [InlineArray(MAX_WEAPON_SLOTS)]
    private struct Buffer
    {
        private WeaponSlotData _element;
    }
}
