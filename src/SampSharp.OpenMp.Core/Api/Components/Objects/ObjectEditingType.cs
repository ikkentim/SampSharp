namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// Represents the type of object a player is editing.
/// </summary>
public enum ObjectEditingType
{
    /// <summary>
    /// The player is not editing an object.
    /// </summary>
    None = 0,

    /// <summary>
    /// The player is editing a global object or player object.
    /// </summary>
    Object = 1,

    /// <summary>
    /// The player is editing an attached object.
    /// </summary>
    AttachedObject = 2
}
