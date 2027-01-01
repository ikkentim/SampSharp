using SampSharp.OpenMp.Core.Api;
using SampSharp.OpenMp.Core.Std.Chrono;

namespace SampSharp.OpenMp.Core;

[Extension(0x05e87f7adbdc0b7d)]
internal sealed class SynchronizationContextExtension : Extension, ICoreEventHandler
{
    private static volatile SynchronizationContextExtension? _active;
    private readonly SampSharpSynchronizationContext _context = new();
    private readonly ICore _core;

    private readonly int _mainThreadId = Environment.CurrentManagedThreadId;

    public SynchronizationContextExtension(ICore core)
    {
        _core = core;
        _active = this;

        core.GetEventDispatcher().AddEventHandler(this);

        SynchronizationContext.SetSynchronizationContext(_context);
    }

    public static SynchronizationContextExtension Active => _active ?? throw new InvalidOperationException("No active synchronization context.");

    // For callers which also work without a synchronization context
    public static SynchronizationContextExtension? ActiveOrNull => _active;

    // Lines of other threads, written on the next tick
    public MainThreadLogQueue Log { get; } = new();

    public void OnTick(Microseconds elapsed, TimePoint now)
    {
        Log.Flush();

        while (true)
        {
            var message = _context.GetMessage();

            if (message == null)
            {
                break;
            }

            try
            {
                message.Execute();
            }
            catch (Exception ex)
            {
                SampSharpExceptionHandler.HandleException("async", ex);
            }
        }
    }

    public bool IsMainThread()
    {
        return _mainThreadId == Environment.CurrentManagedThreadId;
    }

    public void Post(Action continuation)
    {
        _context.Post(_ => continuation(), null);
    }

    protected override void Cleanup()
    {
        // Lines which are logged from now on are written directly, as there are no more ticks
        _active = null;
        Log.Flush();
        
        SynchronizationContext.SetSynchronizationContext(null);

        _core.GetEventDispatcher().RemoveEventHandler(this);
    }
}