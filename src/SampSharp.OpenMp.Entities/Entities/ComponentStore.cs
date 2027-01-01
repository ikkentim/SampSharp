using Microsoft.Extensions.ObjectPool;

namespace SampSharp.Entities;

/// <summary>
/// Keeps track of the components of all entities by component type. A component is listed under its own type and every
/// base type of its type.
/// </summary>
internal sealed class ComponentStore(ObjectPool<ComponentNode> nodePool)
{
    private readonly Dictionary<Type, ComponentTypeList> _lists = new();

    public T? Get<T>() where T : Component
    {
        return _lists.TryGetValue(typeof(T), out var list)
            ? (T?)list.First?.Component
            : null;
    }

    public T[] GetAll<T>() where T : Component
    {
        if (!_lists.TryGetValue(typeof(T), out var list) || list.Count == 0)
        {
            return [];
        }

        var result = new T[list.Count];
        var index = 0;

        for (var node = list.First; node != null; node = node.Next)
        {
            result[index++] = (T)node.Component!;
        }

        return result;
    }

    public ComponentEnumerable<T> Enumerate<T>() where T : Component
    {
        return new ComponentEnumerable<T>(_lists.GetValueOrDefault(typeof(T)));
    }

    public void Add(Component component)
    {
        ComponentNode? previousLevel = null;
        var type = component.GetType();

        while (true)
        {
            var node = nodePool.Get();
            node.Component = component;
            GetList(type).AddFirst(node);

            // The component remembers its nodes, so it can be removed without searching the lists.
            if (previousLevel == null)
            {
                component.FirstNode = node;
            }
            else
            {
                previousLevel.NextLevel = node;
            }

            previousLevel = node;

            if (type == typeof(Component))
            {
                break;
            }

            type = type.BaseType!;
        }
    }

    public void Remove(Component component)
    {
        var node = component.FirstNode;
        component.FirstNode = null;

        while (node != null)
        {
            var nextLevel = node.NextLevel;
            node.List!.Remove(node);
            nodePool.Return(node);
            node = nextLevel;
        }
    }

    private ComponentTypeList GetList(Type type)
    {
        if (!_lists.TryGetValue(type, out var list))
        {
            _lists[type] = list = new ComponentTypeList();
        }

        return list;
    }
}
