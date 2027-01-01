namespace SampSharp.Entities;

internal sealed class ComponentNode
{
    public Component? Component;
    public ComponentTypeList? List;
    public ComponentNode? Next;
    public ComponentNode? Previous;

    /// <summary>
    /// The node of the same component in the list of the next base type.
    /// </summary>
    public ComponentNode? NextLevel;

    public void Reset()
    {
        Component = null;
        List = null;
        Previous = null;
        Next = null;
        NextLevel = null;
    }
}
