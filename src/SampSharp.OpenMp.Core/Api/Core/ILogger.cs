using System.Text;

namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <see cref="ILogger" /> interface.
/// </summary>
[OpenMpApi(Lifetime = OpenMpApiLifetime.Server)]
public readonly partial struct ILogger
{
    /// <summary>
    /// Prints a new line to the console.
    /// </summary>
    /// <param name="msg">The message to log.</param>
    /// <safety>The message must point to a null-terminated string.</safety>
    public unsafe partial void PrintLn(byte* msg);

    /// <summary>
    /// Prints a new line to the console with the specified severity level.
    /// </summary>
    /// <param name="level">The severity level at which to log the line.</param>
    /// <param name="msg">The message to log.</param>
    /// <safety>The message must point to a null-terminated string.</safety>
    public unsafe partial void LogLn(LogLevel level, byte* msg);

    /// <summary>
    /// Prints a new line to the console in UTF-8 encoding.
    /// </summary>
    /// <param name="msg">The message to log.</param>
    /// <safety>The message must point to a null-terminated string.</safety>
    public unsafe partial void PrintLnU8(byte* msg);
    /// <summary>
    /// Prints a new line to the console of the specified log type in UTF-8 encoding.
    /// </summary>
    /// <param name="level">The severity level at which to log the line.</param>
    /// <param name="msg">The message to log.</param>
    /// <safety>The message must point to a null-terminated string.</safety>
    public unsafe partial void LogLnU8(LogLevel level, byte* msg);

    /// <summary>
    /// Logs a new line to the console with the specified severity level.
    /// </summary>
    /// <param name="level">The severity level at which to log the line.</param>
    /// <param name="msg">The message to log.</param>
    /// <remarks>
    /// The logger of open.mp is not thread-safe. When the synchronization context is used, a line from another thread than
    /// the main thread is written during the next tick.
    /// </remarks>
    public void LogLine(LogLevel level, string msg)
    {
        HandleGuard.ThrowIfEmpty(_handle, "ILogger.LogLine");
        HandleGuard.ThrowIfFreed(_handle, "ILogger.LogLine");

        ArgumentNullException.ThrowIfNull(msg);

        if (SynchronizationContextExtension.ActiveOrNull is { } context && !context.IsMainThread())
        {
            EnqueueLogLine(context.Log, this, level, msg);
            return;
        }

        var arr = new byte[Encoding.UTF8.GetByteCount(msg) + 1];
        Encoding.UTF8.GetBytes(msg, arr);

        unsafe
        {
            fixed (byte* msgPtr = arr)
            {
                LogLn(level, msgPtr);
            }
        }
    }

    /// <summary>
    /// Prints a new line to the console.
    /// </summary>
    /// <param name="msg">The message to log.</param>
    /// <remarks>
    /// The logger of open.mp is not thread-safe. When the synchronization context is used, a line from another thread than
    /// the main thread is written during the next tick.
    /// </remarks>
    public void PrintLine(string msg)
    {
        HandleGuard.ThrowIfEmpty(_handle, "ILogger.PrintLine");
        HandleGuard.ThrowIfFreed(_handle, "ILogger.PrintLine");

        ArgumentNullException.ThrowIfNull(msg);

        if (SynchronizationContextExtension.ActiveOrNull is { } context && !context.IsMainThread())
        {
            EnqueuePrintLine(context.Log, this, msg);
            return;
        }

        var arr = new byte[Encoding.UTF8.GetByteCount(msg) + 1];
        Encoding.UTF8.GetBytes(msg, arr);

        unsafe
        {
            fixed (byte* msgPtr = arr)
            {
                PrintLn(msgPtr);
            }
        }
    }

    // Separate methods, so the closure is only allocated for lines which are queued
    private static void EnqueueLogLine(MainThreadLogQueue queue, ILogger logger, LogLevel level, string msg)
    {
        queue.Enqueue(() => logger.LogLine(level, msg));
    }

    private static void EnqueuePrintLine(MainThreadLogQueue queue, ILogger logger, string msg)
    {
        queue.Enqueue(() => logger.PrintLine(msg));
    }
}