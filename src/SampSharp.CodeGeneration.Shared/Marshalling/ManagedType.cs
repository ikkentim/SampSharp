using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SampSharp.CodeGeneration.Shared.SyntaxFactories;

namespace SampSharp.CodeGeneration.Shared.Marshalling;

/// <summary>
/// A type used in a marshalling stub.
/// </summary>
/// <param name="FullName">The fully qualified name of the type as written in the generated code.</param>
/// <param name="IsRefLikeType">Whether the type is a ref struct.</param>
public sealed record ManagedType(string FullName, bool IsRefLikeType)
{
    public ManagedType(ITypeSymbol symbol) : this(TypeSyntaxFactory.TypeTextGlobal(symbol), symbol.IsRefLikeType) { }

    public TypeSyntax TypeName => SyntaxFactory.ParseTypeName(FullName);
}
