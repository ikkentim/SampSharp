using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SampSharp.CodeGeneration.Shared.Helpers;
using SampSharp.SourceGenerator.SyntaxFactories;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace SampSharp.SourceGenerator.Models;

/// <summary>
/// The declaration of a type for which members are generated.
/// </summary>
public sealed record TypeDeclarationModel(
    string Name,
    string HintName,
    string Identifier,
    string Namespace,
    EquatableArray<TokenModel> Modifiers,
    string? TypeParameters,
    EquatableArray<string> TypeParameterNames)
{
    public static TypeDeclarationModel Create(INamedTypeSymbol symbol, TypeDeclarationSyntax syntax)
    {
        return new TypeDeclarationModel(
            symbol.Name,
            symbol.ToHintName(),
            syntax.Identifier.Text,
            NamespaceFactory.GetNamespaceName(symbol),
            TokenModel.FromTokens(syntax.Modifiers),
            syntax.TypeParameterList?.ToString(),
            (syntax.TypeParameterList?.Parameters.Select(x => x.Identifier.Text) ?? []).ToEquatableArray());
    }

    /// <summary>
    /// Gets the type as referred to from within its own declaration.
    /// </summary>
    public TypeSyntax SelfType => TypeParameters == null
        ? ParseTypeName(Name)
        : GenericName(SyntaxFactory.Identifier(Name))
            .WithTypeArgumentList(
                TypeArgumentList(
                    SeparatedList<TypeSyntax>(
                        TypeParameterNames.Select(x => IdentifierName(x)))));

    public TypeParameterListSyntax? TypeParameterList => TypeParameters == null
        ? null
        : ((TypeDeclarationSyntax)ParseMemberDeclaration($"interface _{TypeParameters} {{ }}")!).TypeParameterList;
}
