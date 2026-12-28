using SampSharp.CodeGeneration.Shared;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SampSharp.CodeGeneration.Shared.Helpers;
using SampSharp.SourceGenerator.Models;
using SampSharp.CodeGeneration.Shared.SyntaxFactories;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace SampSharp.SourceGenerator.Generators.ApiStructs;

public static class InterfaceMemberGenerator
{
    public const string InterfaceName = "IManagedInterface";

    /// <summary>
    /// Returns the model of the interface member for a public method of an API struct.
    /// </summary>
    public static InterfaceMemberModel CreateMemberModel(MethodDeclarationSyntax method)
    {
        method = method.WithBody(null).WithSemicolonToken(Token(SyntaxKind.SemicolonToken));
        method = method.WithParameterList(ParameterList(SeparatedList(method.ParameterList.Parameters.Select(x => x.WithAttributeLists([])))));

        var trivia = method.GetLeadingTrivia();

        var modifiers = method.Modifiers;
        var partialIdx = modifiers.IndexOf(SyntaxKind.PartialKeyword);

        if (partialIdx >= 0)
        {
            modifiers = modifiers.RemoveAt(partialIdx);
        }

        method = method
            .WithAttributeLists([])
            .WithModifiers(modifiers)
            .WithoutLeadingTrivia();

        // The rewritten syntax may lack whitespace between tokens, so normalize it before converting it to text.
        return new InterfaceMemberModel(trivia.ToFullString(), method.NormalizeWhitespace(elasticTrivia: true).ToFullString());
    }

    public static IEnumerable<MemberDeclarationSyntax> GenerateNativeMethods(StructStubGenerationContext ctx)
    {
        var publicMembers = ctx.InterfaceMembers
            .Select(x => ParseMemberDeclaration(x.Declaration)!.WithLeadingTrivia(ParseLeadingTrivia(x.LeadingTrivia)))
            .ToList();


        yield return InterfaceDeclaration(InterfaceName)
            .WithModifiers(TokenList(
                Token(SyntaxKind.PublicKeyword),
                Token(SyntaxKind.PartialKeyword)
            ))
            .WithMembers(List(publicMembers))
            .WithBaseList(BaseList(
                SingletonSeparatedList<BaseTypeSyntax>(
                    SimpleBaseType(
                        TypeSyntaxFactory.TypeNameGlobal(Constants.UnmanagedInterfaceFQN)))))
            .WithLeadingTrivia(
                TriviaFactory.Docs("Represents the managed interface implemented by its unmanaged counterpart.", []));
    }
}

