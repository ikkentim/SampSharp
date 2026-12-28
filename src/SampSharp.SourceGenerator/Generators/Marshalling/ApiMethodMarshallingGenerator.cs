using System.Linq;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SampSharp.CodeGeneration.Shared.Marshalling;
using SampSharp.SourceGenerator.Models;
using SampSharp.CodeGeneration.Shared.SyntaxFactories;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace SampSharp.SourceGenerator.Generators.Marshalling;

public class ApiMethodMarshallingGenerator() : MarshallingGeneratorBase(MarshalDirection.ManagedToUnmanaged)
{
    private const string MethodPInvoke = "__PInvoke";
    private const string FieldHandle = "_handle";

    public MemberDeclarationSyntax GenerateNativeMethod(ApiMethodStubGenerationContext ctx)
    {
        var returnType = TypeSyntaxFactory.ReturnTypeName(ctx.ReturnTypeName, ctx.ReturnsByRef, ctx.ReturnsByRefReadonly);

        return MethodDeclaration(returnType, ParseToken(ctx.Identifier))
            .WithModifiers(TokenModel.ToTokenList(ctx.Modifiers))
            .WithParameterList(HelperSyntaxFactory.ToParameterListSyntax(ctx.DeclaredParameters))
            .WithBody(HelperSyntaxFactory.UnsafeBody(AddHandleGuard(ctx, GetMarshallingBlock(ctx))));
    }

    private static BlockSyntax AddHandleGuard(ApiMethodStubGenerationContext ctx, BlockSyntax block)
    {
        var guard = HandleGuardFactory.ThrowIfEmpty(ctx.ContainingTypeName, ctx.Name);

        var statements = block.Statements.Insert(0, guard);

        if (ctx.IsServerLifetime)
        {
            statements = statements.Insert(1, HandleGuardFactory.ThrowIfFreed(ctx.ContainingTypeName, ctx.Name));
        }

        return block.WithStatements(statements);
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
            externName: ctx.ExternName,
            externReturnType: externReturnType, 
            parameters: ctx.Parameters.Select(x => HelperSyntaxFactory.ToForwardInfo(x, true)), 
            parametersPrefix: handleParam);
    }
}
