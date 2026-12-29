using PlayerComponent = SampSharp.Entities.SAMP.Player;

namespace SampSharp.Entities.SAMP.Commands;

/// <summary>
/// Checks whether a player has permission to invoke a specific command.
/// Used only for player commands; console commands do not require permission checks.
/// </summary>
/// <remarks>
/// Any number of permission checkers can be registered in the service collection. They are consulted in the order in which
/// they were registered; the first one which returns a value other than <see langword="null" /> decides. If none of them
/// does, or none is registered, the player may invoke the command.
/// </remarks>
public interface IPermissionChecker
{
    /// <summary>
    /// Checks if the given player has permission to invoke a command.
    /// </summary>
    /// <param name="player">The player entity.</param>
    /// <param name="command">The command definition with metadata tags.</param>
    /// <returns>
    /// <see langword="true" /> to allow the command, <see langword="false" /> to deny it, or <see langword="null" /> if this
    /// checker has no opinion about it, which leaves the decision to the next checker.
    /// </returns>
    bool? HasPermission(PlayerComponent player, CommandDefinition command);
}