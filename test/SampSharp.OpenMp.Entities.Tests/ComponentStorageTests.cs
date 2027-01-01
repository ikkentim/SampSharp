using SampSharp.Entities;
using Shouldly;
using Xunit;

namespace SampSharp.OpenMp.Entities.Tests;

public class ComponentStorageTests
{
    private readonly EntityManager _manager = new();

    [Fact]
    public void GetComponents_should_return_newest_first()
    {
        var entity = EntityId.NewEntityId();
        var first = _manager.AddComponent<Derived>(entity);
        var second = _manager.AddComponent<Base>(entity);
        var third = _manager.AddComponent<Derived>(entity);

        _manager.GetComponents<Base>().ShouldBe([third, second, first]);
        _manager.GetComponents<Base>(entity).ShouldBe([third, second, first]);
        _manager.GetComponents<Derived>(entity).ShouldBe([third, first]);
        _manager.GetComponent<Base>().ShouldBe(third);
        _manager.GetComponent<Base>(entity).ShouldBe(third);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void Destroy_should_remove_component_from_every_type(int index)
    {
        var entity = EntityId.NewEntityId();
        Derived[] components = [_manager.AddComponent<Derived>(entity), _manager.AddComponent<Derived>(entity), _manager.AddComponent<Derived>(entity)];

        _manager.Destroy(components[index]);

        Component[] expected = components.Where((_, i) => i != index).Reverse().ToArray<Component>();
        _manager.GetComponents<Derived>().ShouldBe(expected);
        _manager.GetComponents<Base>().ShouldBe(expected);
        _manager.GetComponents<Component>().ShouldBe(expected);
        _manager.GetComponents<Component>(entity).ShouldBe(expected);
    }

    [Fact]
    public void AddComponent_should_throw_when_component_is_already_added()
    {
        var component = _manager.AddComponent<Base>(EntityId.NewEntityId());
        var other = EntityId.NewEntityId();

        Should.Throw<ArgumentException>(() => _manager.AddComponent(other, component));

        _manager.Exists(other).ShouldBeFalse();
    }

    [Fact]
    public void AddComponent_should_use_private_constructor()
    {
        _manager.AddComponent<PrivateConstructor>(EntityId.NewEntityId()).ShouldNotBeNull();
    }

    [Fact]
    public void EnumerateComponents_should_return_newest_first()
    {
        var first = _manager.AddComponent<Derived>(EntityId.NewEntityId());
        var second = _manager.AddComponent<Base>(EntityId.NewEntityId());

        _manager.EnumerateComponents<Base>().ToArray().ShouldBe([second, first]);
    }

    [Fact]
    public void EnumerateComponents_should_be_empty_when_type_was_never_added()
    {
        _manager.EnumerateComponents<Base>().ShouldBeEmpty();
    }

    [Fact]
    public void EnumerateComponents_should_throw_when_component_is_destroyed_during_enumeration()
    {
        _manager.AddComponent<Base>(EntityId.NewEntityId());
        _manager.AddComponent<Base>(EntityId.NewEntityId());

        Should.Throw<InvalidOperationException>(() =>
        {
            foreach (var component in _manager.EnumerateComponents<Base>())
            {
                component.Destroy();
            }
        });
    }

    private class Base : Component;

    private sealed class Derived : Base;

    private sealed class PrivateConstructor : Component
    {
        private PrivateConstructor()
        {
        }
    }
}
