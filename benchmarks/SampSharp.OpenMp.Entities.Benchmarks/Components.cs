using SampSharp.Entities;

namespace SampSharp.OpenMp.Entities.Benchmarks;

// Three levels deep, like the player component.
internal class WorldComponent : Component;

internal sealed class ActorComponent : WorldComponent;

internal sealed class TagComponent : Component;
