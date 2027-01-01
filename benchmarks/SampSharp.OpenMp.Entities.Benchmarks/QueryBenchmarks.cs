using BenchmarkDotNet.Attributes;
using SampSharp.Entities;

namespace SampSharp.OpenMp.Entities.Benchmarks;

/// <summary>
/// Querying and changing a world which already contains entities. Every entity has a parent with a component and a child.
/// </summary>
[MemoryDiagnoser]
public class QueryBenchmarks
{
    private readonly EntityManager _manager = new();
    private EntityId _parent;
    private EntityId _entity;

    [Params(100, 10_000)]
    public int Entities { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        for (var i = 0; i < Entities; i++)
        {
            var parent = EntityId.NewEntityId();
            var entity = EntityId.NewEntityId();

            _manager.AddComponent<TagComponent>(parent);
            _manager.AddComponent<ActorComponent>(entity, parent);
            _manager.AddComponent<TagComponent>(EntityId.NewEntityId(), entity);

            if (i == Entities / 2)
            {
                _parent = parent;
                _entity = entity;
            }
        }
    }

    [Benchmark]
    public bool Exists()
    {
        return _manager.Exists(_entity);
    }

    [Benchmark]
    public object? GetComponentOfEntity()
    {
        return _manager.GetComponent<WorldComponent>(_entity);
    }

    [Benchmark]
    public object[] GetComponentsOfEntity()
    {
        return _manager.GetComponents<WorldComponent>(_entity);
    }

    [Benchmark]
    public object? GetComponentOfAnyEntity()
    {
        return _manager.GetComponent<WorldComponent>();
    }

    [Benchmark]
    public object[] GetAllComponents()
    {
        return _manager.GetComponents<WorldComponent>();
    }

    [Benchmark]
    public int EnumerateAllComponents()
    {
        var count = 0;

        foreach (var _ in _manager.EnumerateComponents<WorldComponent>())
        {
            count++;
        }

        return count;
    }

    [Benchmark]
    public object? GetComponentInParent()
    {
        return _manager.GetComponentInParent<TagComponent>(_entity);
    }

    [Benchmark]
    public object[] GetComponentsInChildren()
    {
        return _manager.GetComponentsInChildren<TagComponent>(_parent);
    }

    [Benchmark]
    public void AddAndDestroyComponent()
    {
        _manager.AddComponent<ActorComponent>(_entity).Destroy();
    }
}
