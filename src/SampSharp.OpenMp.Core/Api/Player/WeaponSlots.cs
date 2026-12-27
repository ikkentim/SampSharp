using System.Runtime.InteropServices;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// Represents the weapon slots of a player, containing data for each weapon slot.
/// </summary>
/// <remarks>
/// This struct is read directly from unmanaged memory and therefore may not contain references to managed objects.
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe struct WeaponSlots
{
    /// <summary>
    /// The maximum number of weapon slots available.
    /// </summary>
    public const int MAX_WEAPON_SLOTS = 13;

    private const int SlotSize = 8;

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

        fixed (byte* ptr = _buffer.Bytes)
        {
            data.CopyTo(new Span<WeaponSlotData>(ptr, MAX_WEAPON_SLOTS));
        }
    }

    /// <summary>
    /// Gets a copy of the weapon slot data, where each index corresponds to a specific weapon slot.
    /// </summary>
    public WeaponSlotData[] Data
    {
        get
        {
            fixed (byte* ptr = _buffer.Bytes)
            {
                return new ReadOnlySpan<WeaponSlotData>(ptr, MAX_WEAPON_SLOTS).ToArray();
            }
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 4)]
    private struct Buffer
    {
        public fixed byte Bytes[MAX_WEAPON_SLOTS * SlotSize];
    }
}
