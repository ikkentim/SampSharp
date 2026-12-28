namespace SampSharp.CodeGeneration.Shared.Marshalling;

public enum MarshalMode
{
    Default,
    ManagedToUnmanagedIn,
    ManagedToUnmanagedRef,
    ManagedToUnmanagedOut,
    UnmanagedToManagedIn,
    UnmanagedToManagedRef,
    UnmanagedToManagedOut,
    Other
}