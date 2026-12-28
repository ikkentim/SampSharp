namespace SampSharp.CodeGeneration.Shared.Marshalling;

public enum MarshalPhase
{
    Setup,
    Marshal,
    PinnedMarshal,
    Pin,
    NotifyForSuccessfulInvoke,
    UnmarshalCapture,
    Unmarshal,
    CleanupCalleeAllocated,
    CleanupCallerAllocated,
    GuaranteedUnmarshal
}