namespace SampSharp.Entities;

/// <summary>
/// The boxed boolean values which event handlers return, so that a bool result does not allocate.
/// </summary>
internal static class BoxedBool
{
    public static readonly object True = true;
    public static readonly object False = false;

    public static object From(bool value)
    {
        return value ? True : False;
    }
}
