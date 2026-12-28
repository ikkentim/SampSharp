using Microsoft.CodeAnalysis.CSharp.Syntax;
using SampSharp.SourceGenerator.Helpers;

namespace SampSharp.SourceGenerator.Models;

public sealed record EventInterfaceStubGenerationContext(
    TypeDeclarationModel Declaration,
    EquatableArray<MarshallingStubGenerationContext> Methods,
    string Library,
    string NativeTypeName)
{
    public TypeSyntax Type => Declaration.SelfType;
}
