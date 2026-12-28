using System.Numerics;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <see cref="IRaceCheckpointData" /> interface.
/// </summary>
[OpenMpApi(typeof(ICheckpointDataBase))]
public readonly partial struct IRaceCheckpointData
{
    /// <summary>
    /// Gets the type of this race checkpoint.
    /// </summary>
    /// <returns>The checkpoint type.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    [OpenMpApiFunction("getType")]
    public unsafe partial RaceCheckpointType GetCheckpointType();

    /// <summary>
    /// Sets the type of this race checkpoint.
    /// </summary>
    /// <param name="type">The checkpoint type to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetType(RaceCheckpointType type);

    /// <summary>
    /// Gets the next checkpoint position in the race sequence.
    /// </summary>
    /// <returns>The position of the next checkpoint.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial Vector3 GetNextPosition();

    /// <summary>
    /// Sets the next checkpoint position in the race sequence.
    /// </summary>
    /// <param name="nextPosition">The next checkpoint position to set.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void SetNextPosition(ref Vector3 nextPosition);
}