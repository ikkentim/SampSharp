namespace SampSharp.Entities.SAMP;

/// <summary>
/// Marks the entity of the NPC which is being created. The server raises OnNPCCreate from within the native call, so
/// the entity, including its parent, has to exist before that call.
/// </summary>
internal sealed class CreatingNpc : Component;
