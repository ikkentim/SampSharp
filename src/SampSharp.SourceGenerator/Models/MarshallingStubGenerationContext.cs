using System.Linq;
using SampSharp.CodeGeneration.Shared.Helpers;
using SampSharp.CodeGeneration.Shared.Marshalling;

namespace SampSharp.SourceGenerator.Models;

/// <summary>
/// A method for which a marshalling stub is generated.
/// </summary>
/// <param name="Name">The name of the method.</param>
/// <param name="ReturnsVoid">Whether the method returns void.</param>
/// <param name="ReturnsByRef">Whether the method returns by reference, readonly or not.</param>
/// <param name="ReturnsNonNullableReference">Whether the method returns a non-nullable reference type.</param>
/// <param name="Parameters">The marshalling information of the parameters.</param>
/// <param name="ReturnValue">The marshalling information of the return value.</param>
public record MarshallingStubGenerationContext(
    string Name,
    bool ReturnsVoid,
    bool ReturnsByRef,
    bool ReturnsNonNullableReference,
    EquatableArray<IdentifierStubContext> Parameters,
    IdentifierStubContext ReturnValue)
{
    public bool RequiresMarshalling => ReturnValue.Shape != MarshallerShape.None || Parameters.Any(p => p.Shape != MarshallerShape.None);
}
