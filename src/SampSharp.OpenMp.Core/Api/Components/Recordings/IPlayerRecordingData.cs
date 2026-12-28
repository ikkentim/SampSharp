namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <see cref="IPlayerRecordingData" /> interface.
/// </summary>
[OpenMpApi(typeof(IExtension))]
public readonly partial struct IPlayerRecordingData
{
    /// <inheritdoc />
    public static UID ExtensionId => new(0x34DB532857286482);

    /// <summary>
    /// Starts recording the player's movements and actions.
    /// </summary>
    /// <param name="type">The type of recording to start (e.g., driver, on foot).</param>
    /// <param name="file">The file path where the recording will be saved.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void Start(PlayerRecordingType type, string file);

    /// <summary>
    /// Stops the current player recording.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void Stop();
}