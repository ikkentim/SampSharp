using System.Reflection;
using System.Runtime.Loader;

namespace SampSharp.OpenMp.Core;

/// <summary>
/// Runs the startup hooks listed in the <c>DOTNET_STARTUP_HOOKS</c> environment variable.
/// </summary>
/// <remarks>
/// The runtime runs these right before <c>Main</c>, which is never invoked when the runtime is hosted by the SampSharp
/// component. <c>dotnet watch</c> uses a startup hook to apply hot reload changes.
/// </remarks>
internal static class StartupHooks
{
    private static bool _hasRun;

    public static void Run()
    {
        if (_hasRun || (AppContext.TryGetSwitch("System.StartupHookProvider.IsSupported", out var isSupported) && !isSupported))
        {
            return;
        }

        _hasRun = true;

        Run(AppContext.GetData("STARTUP_HOOKS") as string);
    }

    internal static void Run(string? hooks)
    {
        foreach (var hook in hooks?.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries) ?? [])
        {
            try
            {
                // An entry is either the path or the name of an assembly
                var assembly = Path.IsPathFullyQualified(hook)
                    ? AssemblyLoadContext.Default.LoadFromAssemblyPath(hook)
                    : AssemblyLoadContext.Default.LoadFromAssemblyName(new AssemblyName(hook));

                var initialize = assembly.GetType("StartupHook", true)!
                        .GetMethod("Initialize", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, [])
                    ?? throw new MissingMethodException("StartupHook", "Initialize");

                initialize.Invoke(null, null);
            }
            catch (Exception e)
            {
                Console.WriteLine($"SampSharp: startup hook '{hook}' failed: {e}");
            }
        }
    }
}
