using System.Numerics;
using System.Reflection;
using SampSharp.Entities;
using SampSharp.Entities.SAMP;
using Xunit.Runner.InProc.SystemConsole;

namespace TestMode.Entities.ApiTests;

public class XunitSystem : ISystem
{
    private bool _started;

    public XunitSystem(IServiceProvider serviceProvider)
    {
        ServiceProvider = serviceProvider;
    }

    public static Player Player { get; private set; } = null!;
    public static IServiceProvider ServiceProvider { get; private set; } = null!;

    [Event]
    public void OnGameModeInit(IServerService serverService, IWorldService worldService)
    {
        serverService.AddPlayerClass(1, new Vector3(0, 0, 10), 0);

        
        // An NPC of the NPC component. IServerService.ConnectNpc needs the samp-npc executable, which x64 servers lack.
        worldService.CreateNpc("tester");
    }

    [Event]
    public void OnPlayerConnect(Player player, ITimerService timerService)
    {
        if (!_started && player.IsNpc)
        {
            _started = true;
            Player = player;

            timerService.Delay(sp =>
            {
                _ = RunXUnit();
            }, TimeSpan.FromSeconds(0.5f));
        }
    }

    public async Task RunXUnit()
    {
        var runner = new ConsoleRunner(["-parallel", "none"], Assembly.GetExecutingAssembly());
        var exitCode = await runner.EntryPoint();

        Environment.Exit(exitCode);
    }
}