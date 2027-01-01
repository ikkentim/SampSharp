using System.Collections.Concurrent;

namespace SampSharp.OpenMp.Core;

/// <summary>
/// Holds the log lines of other threads until the main thread writes them, as the logger of open.mp is not thread-safe.
/// </summary>
internal sealed class MainThreadLogQueue
{
    private readonly int _mainThreadId = Environment.CurrentManagedThreadId;
    private readonly ConcurrentQueue<Action> _queue = new();

    // Set while the synchronization context is active. Without it there is nothing to write the queued lines.
    public static volatile MainThreadLogQueue? Active;

    public bool IsMainThread => _mainThreadId == Environment.CurrentManagedThreadId;

    public void Enqueue(Action write)
    {
        _queue.Enqueue(write);
    }

    public void Flush()
    {
        // Lines which are added while flushing wait for the next tick, so a thread which keeps logging cannot stall it
        for (var count = _queue.Count; count > 0 && _queue.TryDequeue(out var write); count--)
        {
            try
            {
                write();
            }
            catch (Exception ex)
            {
                SampSharpExceptionHandler.HandleException("log", ex);
            }
        }
    }
}
