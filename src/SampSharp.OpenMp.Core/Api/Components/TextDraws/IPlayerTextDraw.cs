namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// This type represents a pointer to an unmanaged open.mp <see cref="IPlayerTextDraw" /> interface.
/// </summary>
[OpenMpApi(typeof(ITextDrawBase))]
public readonly partial struct IPlayerTextDraw
{
    /// <summary>
    /// Shows the player-specific text draw.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void Show();

    /// <summary>
    /// Hides the player-specific text draw.
    /// </summary>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial void Hide();

    /// <summary>
    /// Determines whether the player-specific text draw is currently shown.
    /// </summary>
    /// <returns><see langword="true" /> if the text draw is shown; otherwise, <see langword="false" />.</returns>
    /// <safety>The native object this value refers to must not have been destroyed by open.mp.</safety>
    public unsafe partial bool IsShown();
}