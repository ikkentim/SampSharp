using SampSharp.Entities;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Entities.Tests;

public class EntityManagerDestroyOrderTests
{
    private readonly EntityManager _manager = new();

    private class ActionComponent : Component
    {
        public Action? Destroying { get; set; }

        public int DestroyCount { get; private set; }

        protected override void OnDestroyComponent()
        {
            DestroyCount++;
            Destroying?.Invoke();
        }
    }

    private class OtherComponent : Component
    {
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void Destroy_should_keep_component_attached_while_it_is_destroyed(int overload)
    {
        var entity = EntityId.NewEntityId();
        var component = _manager.AddComponent<ActionComponent>(entity);
        ActionComponent? found = null;
        component.Destroying = () => found = _manager.GetComponent<ActionComponent>(entity);

        switch (overload)
        {
            case 0:
                _manager.Destroy(component);
                break;
            case 1:
                _manager.Destroy<ActionComponent>(entity);
                break;
            default:
                _manager.Destroy(entity);
                break;
        }

        found.ShouldBeSameAs(component);
        _manager.GetComponents<ActionComponent>().ShouldBeEmpty();
        _manager.Exists(entity).ShouldBeFalse();
    }

    [Fact]
    public void Destroy_should_ignore_component_which_is_being_destroyed()
    {
        var entity = EntityId.NewEntityId();
        var component = _manager.AddComponent<ActionComponent>(entity);
        component.Destroying = () =>
        {
            _manager.Destroy(component);
            _manager.Destroy<ActionComponent>(entity);
            _manager.Destroy(entity);
        };

        _manager.Destroy(component);

        component.DestroyCount.ShouldBe(1);
        _manager.Exists(entity).ShouldBeFalse();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Destroy_should_remove_entity_when_destroyed_from_a_component_callback(bool destroyEntity)
    {
        var entity = EntityId.NewEntityId();
        var other = _manager.AddComponent<OtherComponent>(entity);
        var component = _manager.AddComponent<ActionComponent>(entity);
        component.Destroying = () => _manager.Destroy(entity);

        if (destroyEntity)
        {
            _manager.Destroy(entity);
        }
        else
        {
            _manager.Destroy(component);
        }

        other.IsComponentAlive.ShouldBeFalse();
        component.IsComponentAlive.ShouldBeFalse();
        component.DestroyCount.ShouldBe(1);
        _manager.Exists(entity).ShouldBeFalse();
        _manager.GetRootEntities().ShouldBeEmpty();
    }

    [Fact]
    public void Destroy_should_remove_parent_when_destroyed_from_a_child_callback()
    {
        var parent = EntityId.NewEntityId();
        var child = EntityId.NewEntityId();
        _manager.AddComponent<OtherComponent>(parent);
        var component = _manager.AddComponent<ActionComponent>(child, parent);
        component.Destroying = () => _manager.Destroy(parent);

        _manager.Destroy(component);

        _manager.Exists(child).ShouldBeFalse();
        _manager.Exists(parent).ShouldBeFalse();
        _manager.GetRootEntities().ShouldBeEmpty();
    }

    [Fact]
    public void Destroy_should_not_corrupt_entities_when_parent_has_no_components()
    {
        var parent = EntityId.NewEntityId();
        var child = EntityId.NewEntityId();
        _manager.AddComponent<OtherComponent>(child, parent);

        _manager.Destroy(parent);

        // Entity nodes are pooled; a node which was returned twice would be handed out twice.
        var first = EntityId.NewEntityId();
        var second = EntityId.NewEntityId();
        var firstComponent = _manager.AddComponent<OtherComponent>(first);
        var secondComponent = _manager.AddComponent<OtherComponent>(second);

        _manager.GetComponent<OtherComponent>(first).ShouldBeSameAs(firstComponent);
        _manager.GetComponent<OtherComponent>(second).ShouldBeSameAs(secondComponent);
        _manager.Exists(parent).ShouldBeFalse();
        _manager.Exists(child).ShouldBeFalse();
    }

    [Fact]
    public void Destroy_should_remove_component_when_callback_throws()
    {
        var entity = EntityId.NewEntityId();
        var component = _manager.AddComponent<ActionComponent>(entity);
        component.Destroying = () => throw new InvalidOperationException();

        Should.Throw<InvalidOperationException>(() => _manager.Destroy(component));

        component.IsComponentAlive.ShouldBeFalse();
        _manager.Exists(entity).ShouldBeFalse();
    }

    [Fact]
    public void Destroy_should_keep_component_which_was_added_while_destroying_the_entity()
    {
        var entity = EntityId.NewEntityId();
        var component = _manager.AddComponent<ActionComponent>(entity);
        component.Destroying = () => _manager.AddComponent<OtherComponent>(entity);

        _manager.Destroy(entity);

        var added = _manager.GetComponent<OtherComponent>(entity).ShouldNotBeNull();
        _manager.Destroy(added);
        _manager.Exists(entity).ShouldBeFalse();
    }
}
