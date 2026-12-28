using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace SampSharp.SourceGenerator.SyntaxFactories;

/// <summary>
/// Creates the namespace which contains the generated members.
/// </summary>
public static class NamespaceFactory
{
    /// <summary>
    /// Returns the namespace of <paramref name="symbol" />, or an empty string for the global namespace.
    /// </summary>
    public static string GetNamespaceName(ISymbol symbol)
    {
        return symbol.ContainingNamespace.IsGlobalNamespace
            ? string.Empty
            : symbol.ContainingNamespace.ToDisplayString();
    }

    /// <summary>
    /// Returns a compilation unit with <paramref name="member" /> declared in <paramref name="namespaceName" />. The
    /// member is declared directly in the compilation unit if the namespace name is empty.
    /// </summary>
    public static CompilationUnitSyntax UnitInNamespace(string namespaceName, MemberDeclarationSyntax member)
    {
        return CompilationUnit()
            .AddMembers(namespaceName.Length == 0
                ? member
                : NamespaceDeclaration(ParseName(namespaceName)).AddMembers(member));
    }
}
