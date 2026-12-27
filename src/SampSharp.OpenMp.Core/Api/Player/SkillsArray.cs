using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// Represents an array of skill levels for a player, where each index corresponds to a specific skill.
/// </summary>
/// <remarks>
/// This struct is read directly from unmanaged memory and therefore may not contain references to managed objects.
/// When obtained by reference from an open.mp object, the data is only valid for as long as that object exists.
/// </remarks>
[StructLayout(LayoutKind.Sequential)]
public readonly struct SkillsArray
{
    private readonly Buffer _buffer;

    /// <summary>
    /// Gets the values. The span refers to the data of this instance; use <c>ToArray()</c> to keep a copy.
    /// </summary>
    [UnscopedRef]
    public ReadOnlySpan<ushort> Values => _buffer;

    [InlineArray(OpenMpConstants.NUM_SKILL_LEVELS)]
    private struct Buffer
    {
        private ushort _element;
    }
}
