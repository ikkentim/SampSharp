namespace SampSharp.Entities;

internal sealed class ComponentNode
{
    /// <summary>
    /// The component of this node, or <see langword="null" /> if the node has been removed.
    /// </summary>
    public Component? Component;
    public ComponentTypeList? List;
    public ComponentNode? Next;
    public ComponentNode? Previous;

    /// <summary>
    /// The node of the same component in the list of the next base type.
    /// </summary>
    public ComponentNode? NextLevel;
}
