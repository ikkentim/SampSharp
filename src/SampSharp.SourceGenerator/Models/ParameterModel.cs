using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using SampSharp.SourceGenerator.Helpers;
using SampSharp.SourceGenerator.SyntaxFactories;

namespace SampSharp.SourceGenerator.Models;

/// <summary>
/// A parameter of a generated method.
/// </summary>
public sealed record ParameterModel(string Name, string TypeName, RefKind RefKind)
{
    public static EquatableArray<ParameterModel> FromSymbols(IEnumerable<IParameterSymbol> parameters)
    {
        return parameters.Select(x => new ParameterModel(x.Name, TypeSyntaxFactory.TypeTextGlobal(x.Type), x.RefKind))
            .ToEquatableArray();
    }
}
