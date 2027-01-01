namespace SampSharp.Entities;

/// <summary>
/// The components attached to one entity, in the order in which they were added. An entity has only a few components, so
/// they are searched by type.
/// </summary>
internal struct EntityComponents
{
    private Component[]? _items;

    public int Count { get; private set; }

    public void Add(Component component)
    {
        if (_items == null)
        {
            _items = new Component[2];
        }
        else if (Count == _items.Length)
        {
            Array.Resize(ref _items, Count * 2);
        }

        _items[Count++] = component;
    }

    public void Remove(Component component)
    {
        var index = Array.IndexOf(_items!, component, 0, Count);

        if (index < 0)
        {
            return;
        }

        Count--;
        Array.Copy(_items!, index + 1, _items!, index, Count - index);
        _items![Count] = null!;
    }

    public void Clear()
    {
        if (Count > 0)
        {
            Array.Clear(_items!, 0, Count);
            Count = 0;
        }
    }

    // The getters return the most recently added component first.

    public readonly T? Get<T>() where T : Component
    {
        for (var i = Count - 1; i >= 0; i--)
        {
            if (_items![i] is T result)
            {
                return result;
            }
        }

        return null;
    }

    public readonly int GetCount<T>() where T : Component
    {
        var count = 0;

        for (var i = 0; i < Count; i++)
        {
            if (_items![i] is T)
            {
                count++;
            }
        }

        return count;
    }

    public readonly T[] GetAll<T>() where T : Component
    {
        var count = GetCount<T>();

        if (count == 0)
        {
            return [];
        }

        var result = new T[count];
        GetAll(result, 0);
        return result;
    }

    public readonly int GetAll<T>(T[] array, int startIndex) where T : Component
    {
        var index = startIndex;

        for (var i = Count - 1; i >= 0; i--)
        {
            if (_items![i] is T component)
            {
                array[index++] = component;
            }
        }

        return index - startIndex;
    }
}
