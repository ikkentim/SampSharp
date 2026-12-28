using System.Collections.Generic;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SampSharp.CodeGeneration.Shared.Marshalling;

public interface IMarshalShapeGenerator
{
    bool UsesNativeIdentifier { get; }

    TypeSyntax GetNativeType(IdentifierStubContext context);

    IEnumerable<StatementSyntax> Generate(MarshalPhase phase, IdentifierStubContext context);
}