using SampSharp.OpenMp.Core.Api;
using INPC = SampSharp.OpenMp.Core.Api.INPC;

namespace SampSharp.Entities.SAMP;

/// <summary>
/// Provides methods for getting ECS entities/components for open.mp entities. For entities created through
/// <c>SampSharp.Entities</c>, the existing entities and components are returned. For foreign entities (entities
/// created
/// through other scripts or open.mp components) new ECS entities and components are created and returned where
/// possible.
/// </summary>
public interface IOmpEntityProvider
{
    /// <summary>
    /// Gets the entity for the specified actor.
    /// </summary>
    /// <param name="actor">The actor to get the entity for.</param>
    /// <returns>The actor entity.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe EntityId GetEntity(IActor actor);

    /// <summary>
    /// Gets the entity for the specified NPC.
    /// </summary>
    /// <param name="npc">The NPC to get the entity for.</param>
    /// <returns>The NPC entity.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe EntityId GetEntity(INPC npc);

    /// <summary>
    /// Gets the entity for the specified gang zone.
    /// </summary>
    /// <param name="gangZone">The gang zone to get the entity for.</param>
    /// <returns>The gang zone entity.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe EntityId GetEntity(IGangZone gangZone);

    /// <summary>
    /// Gets the entity for the specified menu.
    /// </summary>
    /// <param name="menu">The menu to get the entity for.</param>
    /// <returns>The menu entity.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe EntityId GetEntity(IMenu menu);

    /// <summary>
    /// Gets the entity for the specified object.
    /// </summary>
    /// <param name="object">The object to get the entity for.</param>
    /// <returns>The object entity.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe EntityId GetEntity(IObject @object);

    /// <summary>
    /// Gets the entity for the specified pickup.
    /// </summary>
    /// <param name="pickup">The pickup to get the entity for.</param>
    /// <returns>The pickup entity.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe EntityId GetEntity(IPickup pickup);

    /// <summary>
    /// Gets the entity for the specified player.
    /// </summary>
    /// <param name="player">The player to get the entity for.</param>
    /// <returns>The player entity.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe EntityId GetEntity(IPlayer player);

    /// <summary>
    /// Gets the entity for the specified player object.
    /// </summary>
    /// <param name="player">The owner of the player object.</param>
    /// <param name="playerObject">The player object to get the entity for.</param>
    /// <returns>The player object entity.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe EntityId GetEntity(IPlayerObject playerObject, IPlayer player = default);

    /// <summary>
    /// Gets the entity for the specified player text draw.
    /// </summary>
    /// <param name="player">The owner of the player text draw.</param>
    /// <param name="playerTextDraw">The player text draw to get the entity for.</param>
    /// <returns>The player text draw entity.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe EntityId GetEntity(IPlayerTextDraw playerTextDraw, IPlayer player = default);

    /// <summary>
    /// Gets the entity for the specified player text label.
    /// </summary>
    /// <param name="player">The owner of the player text label.</param>
    /// <param name="playerTextLabel">The player text label to get the entity for.</param>
    /// <returns>The player text label entity.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe EntityId GetEntity(IPlayerTextLabel playerTextLabel, IPlayer player = default);

    /// <summary>
    /// Gets the entity for the specified text draw.
    /// </summary>
    /// <param name="textDraw">The text draw to get the entity for.</param>
    /// <returns>The text draw entity.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe EntityId GetEntity(ITextDraw textDraw);

    /// <summary>
    /// Gets the entity for the specified text label.
    /// </summary>
    /// <param name="textLabel">The text label to get the entity for.</param>
    /// <returns>The text label entity.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe EntityId GetEntity(ITextLabel textLabel);

    /// <summary>
    /// Gets the entity for the specified vehicle.
    /// </summary>
    /// <param name="vehicle">The vehicle to get the entity for.</param>
    /// <returns>The vehicle entity.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe EntityId GetEntity(IVehicle vehicle);

    /// <summary>
    /// Gets the component for the specified player class.
    /// </summary>
    /// <param name="playerClass">The player class to get the component for.</param>
    /// <returns>The player class component.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe Class? GetComponent(IClass playerClass);

    /// <summary>
    /// Gets the entity for the specified player class.
    /// </summary>
    /// <param name="playerClass">The player class to get the entity for.</param>
    /// <returns>The player class entity.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe EntityId GetEntity(IClass playerClass);

    /// <summary>
    /// Gets the component for the specified actor.
    /// </summary>
    /// <param name="actor">The actor to get the component for.</param>
    /// <returns>The actor component.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe Actor? GetComponent(IActor actor);

    /// <summary>
    /// Gets the component for the specified NPC.
    /// </summary>
    /// <param name="npc">The NPC to get the component for.</param>
    /// <returns>The NPC component.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe Npc? GetComponent(INPC npc);

    /// <summary>
    /// Gets the component for the specified gang zone.
    /// </summary>
    /// <param name="gangZone">The gang zone to get the component for.</param>
    /// <returns>The gang zone component.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe BaseGangZone? GetComponent(IGangZone gangZone);

    /// <summary>
    /// Gets the component for the specified menu.
    /// </summary>
    /// <param name="menu">The menu to get the component for.</param>
    /// <returns>The menu component.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe Menu? GetComponent(IMenu menu);

    /// <summary>
    /// Gets the component for the specified object.
    /// </summary>
    /// <param name="object">The object to get the component for.</param>
    /// <returns>The object component.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe GlobalObject? GetComponent(IObject @object);

    /// <summary>
    /// Gets the component for the specified pickup.
    /// </summary>
    /// <param name="pickup">The pickup to get the component for.</param>
    /// <returns>The pickup component.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe BasePickup? GetComponent(IPickup pickup);

    /// <summary>
    /// Gets the component for the specified player.
    /// </summary>
    /// <param name="player">The player to get the component for.</param>
    /// <returns>The player component.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe Player? GetComponent(IPlayer player);

    /// <summary>
    /// Gets the component for the specified player object.
    /// </summary>
    /// <param name="player">The owner of the player object.</param>
    /// <param name="playerObject">The player object to get the component for.</param>
    /// <returns>The player object component.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe PlayerObject? GetComponent(IPlayerObject playerObject, IPlayer player = default);

    /// <summary>
    /// Gets the component for the specified player text draw.
    /// </summary>
    /// <param name="player">The owner of the player text draw.</param>
    /// <param name="playerTextDraw">The player text draw to get the component for.</param>
    /// <returns>The player text draw component.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe PlayerTextDraw? GetComponent(IPlayerTextDraw playerTextDraw, IPlayer player = default);

    /// <summary>
    /// Gets the component for the specified player text label.
    /// </summary>
    /// <param name="player">The owner of the player text label.</param>
    /// <param name="playerTextLabel">The player text label to get the component for.</param>
    /// <returns>The player text label component.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe PlayerTextLabel? GetComponent(IPlayerTextLabel playerTextLabel, IPlayer player = default);

    /// <summary>
    /// Gets the component for the specified text draw.
    /// </summary>
    /// <param name="textDraw">The text draw to get the component for.</param>
    /// <returns>The text draw component.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe TextDraw? GetComponent(ITextDraw textDraw);

    /// <summary>
    /// Gets the component for the specified text label.
    /// </summary>
    /// <param name="textLabel">The text label to get the component for.</param>
    /// <returns>The text label component.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe TextLabel? GetComponent(ITextLabel textLabel);

    /// <summary>
    /// Gets the component for the specified vehicle.
    /// </summary>
    /// <param name="vehicle">The vehicle to get the component for.</param>
    /// <returns>The vehicle component.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe Vehicle? GetComponent(IVehicle vehicle);

    /// <summary>
    /// Gets the player class with the specified identifier.
    /// </summary>
    /// <param name="id">The identifier of the player class.</param>
    /// <returns>The player class with the specified identifier or <see langword="null" /> if no player class could be found.</returns>
    Class? GetPlayerClass(int id);

    /// <summary>
    /// Gets the actor with the specified identifier.
    /// </summary>
    /// <param name="id">The identifier of the actor.</param>
    /// <returns>The actor with the specified identifier or <see langword="null" /> if no actor could be found.</returns>
    Actor? GetActor(int id);

    /// <summary>
    /// Gets the NPC with the specified identifier.
    /// </summary>
    /// <param name="id">The identifier of the NPC.</param>
    /// <returns>The NPC with the specified identifier or <see langword="null" /> if no NPC could be found.</returns>
    Npc? GetNpc(int id);

    /// <summary>
    /// Gets the gang zone with the specified identifier.
    /// </summary>
    /// <param name="id">The identifier of the gang zone.</param>
    /// <returns>The gang zone with the specified identifier or <see langword="null" /> if no gang zone could be found.</returns>
    BaseGangZone? GetGangZone(int id);

    /// <summary>
    /// Gets the menu with the specified identifier.
    /// </summary>
    /// <param name="id">The identifier of the menu.</param>
    /// <returns>The menu with the specified identifier or <see langword="null" /> if no menu could be found.</returns>
    Menu? GetMenu(int id);

    /// <summary>
    /// Gets the object with the specified identifier.
    /// </summary>
    /// <param name="id">The identifier of the object.</param>
    /// <returns>The object with the specified identifier or <see langword="null" /> if no object could be found.</returns>
    GlobalObject? GetObject(int id);

    /// <summary>
    /// Gets the pickup with the specified identifier.
    /// </summary>
    /// <param name="id">The identifier of the pickup.</param>
    /// <returns>The pickup with the specified identifier or <see langword="null" /> if no pickup could be found.</returns>
    BasePickup? GetPickup(int id);

    /// <summary>
    /// Gets the player with the specified identifier.
    /// </summary>
    /// <param name="id">The identifier of the player.</param>
    /// <returns>The player with the specified identifier or <see langword="null" /> if no player could be found.</returns>
    Player? GetPlayer(int id);

    /// <summary>
    /// Gets the player object with the specified identifier.
    /// </summary>
    /// <param name="player">The owner of the player object.</param>
    /// <param name="id">The identifier of the player object.</param>
    /// <returns>The player object with the specified identifier or <see langword="null" /> if no player object could be found.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe PlayerObject? GetPlayerObject(IPlayer player, int id);

    /// <summary>
    /// Gets the actor with the specified identifier.
    /// </summary>
    /// <param name="player">The owner of the player text draw.</param>
    /// <param name="id">The identifier of the actor.</param>
    /// <returns>The actor with the specified identifier or <see langword="null" /> if no actor could be found.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe PlayerTextDraw? GetPlayerTextDraw(IPlayer player, int id);

    /// <summary>
    /// Gets the actor with the specified identifier.
    /// </summary>
    /// <param name="player">The owner of the player text label.</param>
    /// <param name="id">The identifier of the actor.</param>
    /// <returns>The actor with the specified identifier or <see langword="null" /> if no actor could be found.</returns>
    /// <safety>Native objects passed in must not have been destroyed by open.mp.</safety>
    unsafe PlayerTextLabel? GetPlayerTextLabel(IPlayer player, int id);

    /// <summary>
    /// Gets the actor with the specified identifier.
    /// </summary>
    /// <param name="id">The identifier of the actor.</param>
    /// <returns>The actor with the specified identifier or <see langword="null" /> if no actor could be found.</returns>
    TextDraw? GetTextDraw(int id);

    /// <summary>
    /// Gets the actor with the specified identifier.
    /// </summary>
    /// <param name="id">The identifier of the actor.</param>
    /// <returns>The actor with the specified identifier or <see langword="null" /> if no actor could be found.</returns>
    TextLabel? GetTextLabel(int id);

    /// <summary>
    /// Gets the actor with the specified identifier.
    /// </summary>
    /// <param name="id">The identifier of the actor.</param>
    /// <returns>The actor with the specified identifier or <see langword="null" /> if no actor could be found.</returns>
    Vehicle? GetVehicle(int id);
}