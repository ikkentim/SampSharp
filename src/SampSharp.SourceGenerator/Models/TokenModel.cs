using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using SampSharp.CodeGeneration.Shared.Helpers;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace SampSharp.SourceGenerator.Models;

/// <summary>
/// A keyword token, including its trivia.
/// </summary>
public sealed record TokenModel(SyntaxKind Kind, string LeadingTrivia, string TrailingTrivia)
{
    public static EquatableArray<TokenModel> FromTokens(SyntaxTokenList tokens)
    {
        return tokens.Select(x => new TokenModel(x.Kind(), x.LeadingTrivia.ToFullString(), x.TrailingTrivia.ToFullString()))
            .ToEquatableArray();
    }

    public static SyntaxTokenList ToTokenList(EquatableArray<TokenModel> tokens)
    {
        return TokenList(tokens.Select(x => Token(ParseLeadingTrivia(x.LeadingTrivia), x.Kind, ParseTrailingTrivia(x.TrailingTrivia))));
    }
}
