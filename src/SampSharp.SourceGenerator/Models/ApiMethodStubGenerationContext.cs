using SampSharp.CodeGeneration.Shared.Models;
using SampSharp.CodeGeneration.Shared.Helpers;
using SampSharp.CodeGeneration.Shared.Marshalling;

namespace SampSharp.SourceGenerator.Models;

public sealed record ApiMethodStubGenerationContext(
    string Name,
    bool ReturnsVoid,
    bool ReturnsByRef,
    bool ReturnsNonNullableReference,
    EquatableArray<IdentifierStubContext> Parameters,
    IdentifierStubContext ReturnValue,
    string Identifier,
    EquatableArray<TokenModel> Modifiers,
    string ReturnTypeName,
    bool ReturnsByRefReadonly,
    EquatableArray<ParameterModel> DeclaredParameters,
    string ContainingTypeName,
    string Library,
    string ExternName,
    bool IsServerLifetime)
    : MarshallingStubGenerationContext(Name, ReturnsVoid, ReturnsByRef, ReturnsNonNullableReference, Parameters, ReturnValue);
