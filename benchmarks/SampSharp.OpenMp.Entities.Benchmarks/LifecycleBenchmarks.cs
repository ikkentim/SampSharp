using BenchmarkDotNet.Attributes;
using SampSharp.Entities;

namespace SampSharp.OpenMp.Entities.Benchmarks;

/// <summary>
/// Creating and destroying all entities of a world.
/// </summary>
[MemoryDiagnoser]
public class LifecycleBenchmarks
{
    private EntityId[] _entities = [];

    [Params(100, 1_000, 10_000)]
    public int Entities { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _entities = new EntityId[Entities];

        for (var i = 0; i < _entities.Length; i++)
        {
            _entities[i] = EntityId.NewEntityId();
        }
    }

    [Benchmark]
    public IEntityManager Add()
    {
        return Fill();
    }

    [Benchmark]
    public IEntityManager AddAndDestroyOldestFirst()
    {
        var manager = Fill();

        for (var i = 0; i < _entities.Length; i++)
        {
            manager.Destroy(_entities[i]);
        }

        return manager;
    }

    [Benchmark]
    public IEntityManager AddAndDestroyNewestFirst()
    {
        var manager = Fill();

        for (var i = _entities.Length - 1; i >= 0; i--)
        {
            manager.Destroy(_entities[i]);
        }

        return manager;
    }

    private IEntityManager Fill()
    {
        var manager = new EntityManager();

        foreach (var entity in _entities)
        {
            manager.AddComponent<ActorComponent>(entity);
        }

        return manager;
    }
}
