namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <see cref="ConsoleMessageHandler" /> interface.
/// </summary>
[OpenMpApi]
public readonly partial struct ConsoleMessageHandler
{
    /// <summary>
    /// Handles a console message.
    /// </summary>
    /// <param name="message">The console message to handle.</param>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void HandleConsoleMessage(string message);
}