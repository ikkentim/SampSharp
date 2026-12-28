using SampSharp.OpenMp.Core.Api;
using System.Runtime.InteropServices;

namespace SampSharp.OpenMp.Core;

/// <summary>
/// Represents the context in which the application is started.
/// </summary>
public sealed class StartupContext : IStartupContext
{
    // Delegates must be kept in memory to prevent GC
    // ReSharper disable PrivateFieldCanBeConvertedToLocalVariable
    private readonly Action _cleanup;
    private readonly Action _ready;
    private readonly OnFreeComponentDelegate _freeComponent;
    // ReSharper restore PrivateFieldCanBeConvertedToLocalVariable

    /// <summary>
    /// The API version of the native open.mp component which supports this version of the managed API. This is used to check for version mismatches between the managed and native
    /// components.
    /// </summary>
    private const int SupportedApiVersion = 2;

    private IStartup? _configurator;

    /// <summary>
    /// Initializes a new instance of the <see cref="StartupContext" /> class.
    /// </summary>
    /// <param name="init">The initialization parameters.</param>
    public StartupContext(SampSharpInitParams init)
    {
        VersionCheck(init);
        Core = init.Core;
        ComponentList = init.ComponentList;
        Info = init.Info;
        UnhandledExceptionHandler = FallbackExceptionHandler;

        // Keep delegates in memory to prevent GC
        _cleanup = OnCleanup;
        _ready = OnReady;
        _freeComponent = OnFreeComponent;

        var cleanupPtr = Marshal.GetFunctionPointerForDelegate(_cleanup);
        var readyPtr = Marshal.GetFunctionPointerForDelegate(_ready);
        var freeComponentPtr = Marshal.GetFunctionPointerForDelegate(_freeComponent);

        unsafe
        {
            init.SetOnCleanup(cleanupPtr);
            init.SetOnReady(readyPtr);
            init.SetOnFreeComponent(freeComponentPtr);
        }
    }

    /// <inheritdoc />
    public ICore Core { get; }

    /// <inheritdoc />
    public IComponentList ComponentList { get; }

    /// <inheritdoc />
    public SampSharpInfo Info { get; }

    /// <inheritdoc />
    public IStartup Configurator => _configurator ?? throw new InvalidOperationException("The configurator has not been set.");

    /// <inheritdoc />
    public ExceptionHandler UnhandledExceptionHandler
    {
        get;
        set
        {
            field = value;
            SampSharpExceptionHandler.SetExceptionHandler(value);
        }
    }

    /// <inheritdoc />
    public void ResetExceptionHandler()
    {
        UnhandledExceptionHandler = FallbackExceptionHandler;
    }

    /// <inheritdoc />
    public event EventHandler? Cleanup;

    /// <inheritdoc />
    public event EventHandler? Ready;

    /// <inheritdoc />
    public event EventHandler? Initialized;

    /// <inheritdoc />
    public event EventHandler<IComponent>? ComponentFreed;

    /// <summary>
    /// Internal method. Do not invoke manually.
    /// </summary>
    public void InitializeUsing(IStartup configurator)
    {
        _configurator = configurator;

        StartupHooks.Run();

        configurator.Initialize(this);
        Initialized?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Internal method. Do not invoke manually.
    /// </summary>
    public static void MainInfoProvider()
    {
        LaunchInstructions.Write();
        Environment.ExitCode = 1;
    }

    private static void VersionCheck(SampSharpInitParams init)
    {
        unsafe
        {
            var initParamsSizeMatches = init.Size.Value == sizeof(SampSharpInitParams);
            var infoSizeMatches = init.Info.Size.Value == sizeof(SampSharpInfo);
            var apiVersionMatches = init.Info.ApiVersion == SupportedApiVersion;

            if (initParamsSizeMatches && infoSizeMatches && apiVersionMatches)
            {
                return;
            }

            var version = typeof(StartupContext).Assembly.GetName().Version!.ToString(3);

            var message = $"SampSharp version mismatch. The SampSharp open.mp component does not support SampSharp.OpenMp.Core v{version}. See https://sampsharp.net/docs/support/version-mismatch.html for more details.";

            if (initParamsSizeMatches && infoSizeMatches)
            {
                init.Core.LogLine(LogLevel.Error, message);
            }

            Environment.FailFast(message);
        }
    }

    private void FallbackExceptionHandler(string context, Exception ex)
    {
        Core.LogLine(LogLevel.Error, $"Unhandled exception during {context}:");
        Core.LogLine(LogLevel.Error, ex.ToString());
    }

    private void OnCleanup()
    {
        Cleanup?.Invoke(this, EventArgs.Empty);
        HandleGuard.MarkShutDown();
    }

    private void OnReady()
    {
        Ready?.Invoke(this, EventArgs.Empty);
    }

    private void OnFreeComponent(IComponent component)
    {
        // handlers may still use the component
        ComponentFreed?.Invoke(this, component);

        // IComponent is not the first base of INPCComponent, so that component has a different handle
        var npcs = ComponentList.QueryComponent<INPCComponent>();
        if (npcs.HasValue && (IComponent)npcs == component)
        {
            HandleGuard.MarkFreed(npcs.Handle);
        }

        HandleGuard.MarkFreed(component.Handle);
    }

    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    private delegate void OnFreeComponentDelegate(IComponent component);
}