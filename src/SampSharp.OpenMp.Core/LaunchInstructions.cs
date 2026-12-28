namespace SampSharp.OpenMp.Core;

internal static class LaunchInstructions
{
    public static void Write()
    {
        Console.WriteLine("-------------------------------------");
        Console.WriteLine("SampSharp");
        Console.WriteLine("-------------------------------------");
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine("ERROR: This SampSharp gamemode must be run using an open.mp server.");
        Console.ResetColor();
        Console.WriteLine("See https://sampsharp.net/docs/getting-started/quick-start.html for more information.");
        Console.WriteLine();
    }
}
