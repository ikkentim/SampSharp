namespace SampSharp.OpenMp.Core.Api;

/// <summary>
/// Sizes of fixed arrays which open.mp indexes without checking the index.
/// </summary>
internal static class OpenMpLimits
{
    public const int GameTextStyles = 16;
    public const int MenuColumns = 2;
    public const int VehicleCarriages = 3;

    public static bool IsGameTextStyle(int style)
    {
        return (uint)style < GameTextStyles;
    }
}
