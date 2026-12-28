using Microsoft.CodeAnalysis;

namespace SampSharp.CodeGeneration.Shared.Marshalling;

/// <summary>
/// Information about a marshaller mode as provided by the CustomMarshallerAttribute on the marshaller entry point. It
/// holds symbols, so it must not be stored in the generator pipeline.
/// </summary>
/// <param name="ManagedType">The managed type to marshal.</param>
/// <param name="MarshalMode">The marshalling mode this applies to.</param>
/// <param name="MarshallerType">The type used for marshalling.</param>
public record CustomMarshallerInfo(ITypeSymbol ManagedType, MarshalMode MarshalMode, ITypeSymbol MarshallerType)
{
    public bool IsStateful => MarshallerType is { IsStatic: false, IsValueType: true };
    public bool IsStateless => MarshallerType.IsStatic;

    public bool IsValid => IsStateful || IsStateless;
}
