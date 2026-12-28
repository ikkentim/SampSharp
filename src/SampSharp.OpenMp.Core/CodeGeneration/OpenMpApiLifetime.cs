namespace SampSharp.OpenMp.Core;

/// <summary>
/// Specifies how long the native object of an open.mp API struct lives. This determines whether callers of its members
/// have to take care, see <see cref="OpenMpApiAttribute.Lifetime" />.
/// </summary>
public enum OpenMpApiLifetime
{
    /// <summary>
    /// open.mp may destroy the object at any time, such as a player or a vehicle. Every member which calls native code
    /// through its handle has to be <c>unsafe</c>.
    /// </summary>
    Untracked,

    /// <summary>
    /// The object lives as long as the server does, such as the core and the components. Members do not have to be
    /// <c>unsafe</c>, unless their signature contains a handle or a pointer. The generated code throws once open.mp has
    /// freed the object, while the server shuts down.
    /// </summary>
    Server
}
