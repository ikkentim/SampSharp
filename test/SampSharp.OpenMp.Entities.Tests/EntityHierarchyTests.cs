using SampSharp.Entities;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Entities.Tests;

public class EntityHierarchyTests
{
    private readonly EntityManager _manager = new();
    private readonly EntityId _parent = EntityId.NewEntityId();

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void Destroy_should_keep_siblings_of_destroyed_child(int index)
    {
        _manager.AddComponent<Marker>(_parent);
        EntityId[] children = [AddChild(), AddChild(), AddChild()];

        _manager.Destroy(children[index]);

        // The most recently added child comes first
        var expected = children.Where((_, i) => i != index).Reverse().ToArray();
        _manager.GetChildren(_parent).ShouldBe(expected);
        _manager.GetComponentsInChildren<Marker>(_parent).Select(x => x.Entity).ShouldBe(expected);

        // The remaining siblings are still linked to each other
        _manager.Destroy(expected[0]);
        _manager.GetChildren(_parent).ShouldBe([expected[1]]);

        _manager.Destroy(_parent);
        _manager.Exists(expected[1]).ShouldBeFalse();
        _manager.GetRootEntities().ShouldBeEmpty();
    }

    [Fact]
    public void AddComponent_should_throw_when_parent_differs_from_current_parent()
    {
        var child = AddChild();
        var other = EntityId.NewEntityId();

        Should.Throw<ArgumentException>(() => _manager.AddComponent<Marker>(child, other));

        _manager.GetParent(child).ShouldBe(_parent);
        _manager.Exists(other).ShouldBeFalse();
        _manager.GetComponents<Marker>(child).ShouldHaveSingleItem();
    }

    [Fact]
    public void AddComponent_should_throw_when_parent_is_given_for_root_entity()
    {
        var root = EntityId.NewEntityId();
        _manager.AddComponent<Marker>(root);

        Should.Throw<ArgumentException>(() => _manager.AddComponent<Marker>(root, _parent));

        _manager.GetParent(root).ShouldBe(EntityId.Empty);
    }

    [Fact]
    public void GetComponentsInChildren_should_be_empty_when_no_child_has_the_type()
    {
        _manager.AddComponent<Other>(_parent);
        AddChild();

        _manager.GetComponentsInChildren<Other>(_parent).ShouldBeEmpty();
    }

    [Fact]
    public void GetComponentsInParent_should_be_empty_when_no_parent_has_the_type()
    {
        _manager.AddComponent<Marker>(_parent);
        var child = AddChild();
        _manager.AddComponent<Other>(child);

        _manager.GetComponentsInParent<Other>(child).ShouldBeEmpty();
    }

    [Fact]
    public void GetComponentsInChildren_should_be_empty_when_entity_does_not_exist()
    {
        _manager.GetComponentsInChildren<Marker>(_parent).ShouldBeEmpty();
        _manager.GetComponentsInParent<Marker>(_parent).ShouldBeEmpty();
    }

    private EntityId AddChild()
    {
        var child = EntityId.NewEntityId();
        _manager.AddComponent<Marker>(child, _parent);
        return child;
    }

    private sealed class Marker : Component;

    private sealed class Other : Component;
}
