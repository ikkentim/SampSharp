using System.Runtime.InteropServices;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// Represents an array of skill levels for a player, where each index corresponds to a specific skill.
/// </summary>
/// <remarks>
/// This struct is read directly from unmanaged memory and therefore may not contain references to managed objects.
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe struct SkillsArray
{
    private readonly Buffer _buffer;

    /// <summary>
    /// Gets a copy of the values.
    /// </summary>
    public ushort[] Values
    {
        get
        {
            fixed (ushort* ptr = _buffer.Items)
            {
                return new ReadOnlySpan<ushort>(ptr, OpenMpConstants.NUM_SKILL_LEVELS).ToArray();
            }
        }
    }

    private struct Buffer
    {
        public fixed ushort Items[OpenMpConstants.NUM_SKILL_LEVELS];
    }
}
