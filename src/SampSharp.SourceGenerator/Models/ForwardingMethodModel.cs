using SampSharp.CodeGeneration.Shared.Models;
using SampSharp.CodeGeneration.Shared.Helpers;

namespace SampSharp.SourceGenerator.Models;

/// <summary>
/// A method of an implementing type for which a pass-through method is generated.
/// </summary>
public sealed record ForwardingMethodModel(
    string Name,
    string ReturnTypeName,
    bool ReturnsVoid,
    bool ReturnsByRef,
    bool ReturnsByRefReadonly,
    EquatableArray<ParameterModel> Parameters,
    EquatableArray<TypeParameterModel> TypeParameters,
    string LeadingTrivia,
    bool IsNative,
    bool RequiresUnsafe,
    bool HasUnsafeSignature);

/// <summary>
/// A type parameter of a forwarded method, including its constraints.
/// </summary>
public sealed record TypeParameterModel(
    string Name,
    bool HasReferenceTypeConstraint,
    bool HasUnmanagedTypeConstraint,
    bool HasValueTypeConstraint,
    bool HasNotNullConstraint,
    EquatableArray<string> ConstraintTypes,
    bool HasConstructorConstraint);
