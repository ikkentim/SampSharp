using System.Linq;
using Microsoft.CodeAnalysis;
using SampSharp.CodeGeneration.Shared.Helpers;
using SampSharp.CodeGeneration.Shared.SyntaxFactories;

namespace SampSharp.CodeGeneration.Shared.Marshalling;

/// <summary>
/// Describes the native export which an open.mp API method calls. This file, like the rest of the marshalling logic, is
/// also compiled into SampSharp.Analyzer so that both agree on what is called and how.
/// </summary>
public static class NativeExport
{
    public static string GetLibrary(AttributeData apiAttribute)
    {
        return apiAttribute.NamedArguments.FirstOrDefault(x => x.Key == "Library").Value.Value as string ?? "SampSharp";
    }

    public static string GetNativeTypeName(AttributeData apiAttribute, ISymbol type)
    {
        return apiAttribute.NamedArguments.FirstOrDefault(x => x.Key == "NativeTypeName").Value.Value as string ?? type.Name;
    }

    public static string GetName(IMethodSymbol method, string nativeTypeName)
    {
        var functionName = method.GetAttribute(Constants.FunctionAttributeFQN)?.ConstructorArguments[0].Value as string
                           ?? StringUtil.FirstCharToLower(method.Name);
        var overload = method.GetAttribute(Constants.OverloadAttributeFQN)?.ConstructorArguments[0].Value as string;

        return $"{nativeTypeName}_{functionName}{overload}";
    }

    /// <summary>
    /// Returns the signature of the native export as expected by the method, without the handle parameter. Everything
    /// which is passed by reference is written as a pointer: <c>ref</c>, <c>out</c> and <c>in</c> make no difference to
    /// the native function.
    /// </summary>
    public static string GetSignature(IMethodSymbol method, IdentifierStubContext[] parameters, IdentifierStubContext returnValue)
    {
        var returnType = returnValue.Generator.GetNativeType(returnValue).ToString();

        if (method.ReturnsByRef || method.ReturnsByRefReadonly)
        {
            returnType += "*";
        }

        var parameterTypes = parameters
            .Select(x => HelperSyntaxFactory.ToForwardInfo(x, true))
            .Select(x => x.RefKind == RefKind.None ? $"{x.Type}" : $"{x.Type}*");

        return $"{returnType}({string.Join(", ", parameterTypes)})";
    }
}
