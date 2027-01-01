namespace SampSharp.Entities;

/// <summary>
/// A linked list of the components of one type, with the most recently added component first.
/// </summary>
internal sealed class ComponentTypeList
{
    public ComponentNode? First;
    public int Count;

    /// <summary>
    /// Changes whenever the list changes, to detect changes during enumeration.
    /// </summary>
    public int Version;

    public void AddFirst(ComponentNode node)
    {
        node.List = this;
        node.Next = First;

        if (First != null)
        {
            First.Previous = node;
        }

        First = node;
        Count++;
        Version++;
    }

    public void Remove(ComponentNode node)
    {
        if (node.Previous != null)
        {
            node.Previous.Next = node.Next;
        }
        else
        {
            First = node.Next;
        }

        if (node.Next != null)
        {
            node.Next.Previous = node.Previous;
        }

        Count--;
        Version++;
    }
}
