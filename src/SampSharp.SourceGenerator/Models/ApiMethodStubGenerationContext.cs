using SampSharp.SourceGenerator.Helpers;
using SampSharp.SourceGenerator.Marshalling;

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
    string ExternName)
    : MarshallingStubGenerationContext(Name, ReturnsVoid, ReturnsByRef, ReturnsNonNullableReference, Parameters, ReturnValue);
