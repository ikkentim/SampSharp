using Microsoft.Extensions.DependencyInjection;
using SampSharp.Entities;
using SampSharp.Entities.SAMP;

namespace TestMode.Entities.ApiTests;

public static class TestNpcs
{
    private static int _counter;

    /// <summary>
    /// Creates an NPC with a unique name, as the server frees the name of a destroyed NPC only later.
    /// </summary>
    public static (Npc Npc, Player Player) Create(IServiceProvider services)
    {
        var name = $"test_{++_counter}";
        var npc = services.GetRequiredService<IWorldService>().CreateNpc(name);
        var player = services.GetRequiredService<IEntityManager>().GetComponents<Player>().Single(x => x.Name == name);

        return (npc, player);
    }
}
