namespace SampSharp.Entities;

/// <summary>
/// A linked list of the components of one type, with the most recently added component first.
/// </summary>
internal sealed class ComponentTypeList
{
    public ComponentNode? First;
    public int Count;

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

        // The removed node keeps referring to the next node, for enumerators which have yet to visit it.
        node.Component = null;
        node.Previous = null;
        Count--;
    }
}
