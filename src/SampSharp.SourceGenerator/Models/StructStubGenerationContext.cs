using Microsoft.CodeAnalysis.CSharp.Syntax;
using SampSharp.CodeGeneration.Shared.Helpers;

namespace SampSharp.SourceGenerator.Models;

public sealed record StructStubGenerationContext(
    TypeDeclarationModel Declaration,
    string GlobalName,
    EquatableArray<ApiMethodStubGenerationContext> Methods,
    EquatableArray<ImplementingType> ImplementingTypes,
    bool IsPartial,
    string Library,
    EquatableArray<InterfaceMemberModel> InterfaceMembers,
    bool IsServerLifetime)
{
    public TypeSyntax Type => Declaration.SelfType;
}

/// <summary>
/// A type implemented by an API struct.
/// </summary>
/// <param name="Name">The name of the type.</param>
/// <param name="GlobalName">The fully qualified name of the type.</param>
/// <param name="CastTypeName">The name of the type as used in casts, which refers to the type parameters of the struct.</param>
/// <param name="IsComponent">Whether the type is IComponent.</param>
/// <param name="CastPath">The names of the types to cast through to reach this type.</param>
/// <param name="Methods">The methods to forward to this type.</param>
public sealed record ImplementingType(
    string Name,
    string GlobalName,
    string CastTypeName,
    bool IsComponent,
    EquatableArray<string> CastPath,
    EquatableArray<ForwardingMethodModel> Methods);

/// <summary>
/// A public method of an API struct which is declared on its managed interface.
/// </summary>
public sealed record InterfaceMemberModel(string LeadingTrivia, string Declaration);
