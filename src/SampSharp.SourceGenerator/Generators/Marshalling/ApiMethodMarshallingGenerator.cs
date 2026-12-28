using System.Linq;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SampSharp.SourceGenerator.Helpers;
using SampSharp.SourceGenerator.Marshalling;
using SampSharp.SourceGenerator.Models;
using SampSharp.SourceGenerator.SyntaxFactories;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace SampSharp.SourceGenerator.Generators.Marshalling;

public class ApiMethodMarshallingGenerator() : MarshallingGeneratorBase(MarshalDirection.ManagedToUnmanaged)
{
    private const string MethodPInvoke = "__PInvoke";
    private const string FieldHandle = "_handle";

    public MemberDeclarationSyntax GenerateNativeMethod(ApiMethodStubGenerationContext ctx)
    {
        return MethodDeclaration(TypeSyntaxFactory.TypeNameGlobal(ctx.Symbol), ctx.Declaration.Identifier)
            .WithModifiers(ctx.Declaration.Modifiers)
            .WithParameterList(HelperSyntaxFactory.ToParameterListSyntax(ctx.Symbol.Parameters))
            .WithBody(AddHandleGuard(ctx, GetMarshallingBlock(ctx)));
    }

    private static BlockSyntax AddHandleGuard(ApiMethodStubGenerationContext ctx, BlockSyntax block)
    {
        var guard = HandleGuardFactory.ThrowIfEmpty(ctx.Symbol.ContainingType.Name, ctx.Symbol.Name);

        return block.WithStatements(block.Statements.Insert(0, guard));
    }

    protected override BlockSyntax GetMarshallingBlock(MarshallingStubGenerationContext ctx)
    {
        var block = base.GetMarshallingBlock(ctx);

        block = block.WithStatements(
            block.Statements.Add(
                GenerateExternFunction((ApiMethodStubGenerationContext)ctx)));

        return block;
    }

    protected override ExpressionSyntax GetInvocation(MarshallingStubGenerationContext ctx)
    {
        return InvocationExpression(IdentifierName(MethodPInvoke))
            .WithArgumentList(
                ArgumentList(
                    SingletonSeparatedList(Argument(IdentifierName(FieldHandle)))
                        .AddRange(
                            GetInvocationArguments(ctx))
                )
            );
    }

    private static LocalFunctionStatementSyntax GenerateExternFunction(ApiMethodStubGenerationContext ctx)
    {
        // Extern P/Invoke

        var externReturnType = ctx.ReturnValue.Generator.GetNativeType(ctx.ReturnValue);

        if(ctx.ReturnsByRef)
        {
            externReturnType = ctx.RequiresMarshalling
                ? PointerType(externReturnType)
                : RefType(externReturnType);
        }

        
        var handleParam = Parameter(Identifier("handle_")).WithType(TypeSyntaxFactory.IntPtrType);

        return HelperSyntaxFactory.GenerateExternFunction(
            library: ctx.Library, 
            externName: ToExternName(ctx),
            externReturnType: externReturnType, 
            parameters: ctx.Parameters.Select(x => HelperSyntaxFactory.ToForwardInfo(x, true)), 
            parametersPrefix: handleParam);
    }

    /// <summary>
    /// Returns the signature of the native export as expected by the method. Everything which is passed as a pointer is
    /// written as a pointer: <c>ref</c>, <c>out</c> and <c>in</c> make no difference to the native function.
    /// </summary>
    public static string ToNativeSignature(ApiMethodStubGenerationContext ctx)
    {
        var externFunction = GenerateExternFunction(ctx);

        var returnType = externFunction.ReturnType is RefTypeSyntax refType
            ? $"{refType.Type}*"
            : $"{externFunction.ReturnType}";

        var parameterTypes = externFunction.ParameterList.Parameters
            .Select(x => x.Modifiers.Count > 0 ? $"{x.Type}*" : $"{x.Type}");

        return $"{returnType}({string.Join(", ", parameterTypes)})";
    }

    /// <summary>
    /// Returns the name of the native export which the method calls.
    /// </summary>
    public static string ToExternName(ApiMethodStubGenerationContext ctx)
    {
        var functionName = ctx.Symbol.GetAttribute(Constants.FunctionAttributeFQN)?.ConstructorArguments[0].Value as string
                           ?? StringUtil.FirstCharToLower(ctx.Symbol.Name);
        var overload = ctx.Symbol.GetAttribute(Constants.OverloadAttributeFQN)?.ConstructorArguments[0].Value as string;

        return $"{ctx.NativeTypeName}_{functionName}{overload}";
    }
}