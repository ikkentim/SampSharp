using SampSharp.CodeGeneration.Shared;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SampSharp.SourceGenerator.Models;
using SampSharp.CodeGeneration.Shared.SyntaxFactories;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;
using static SampSharp.CodeGeneration.Shared.SyntaxFactories.TypeSyntaxFactory;

namespace SampSharp.SourceGenerator.Generators.ApiStructs;

public static class CastMembersGenerator
{
    public static IEnumerable<MemberDeclarationSyntax> GenerateCastMembers(StructStubGenerationContext ctx)
    {
        var isFirst = true;
        var generatedFromComponentHandle = false;

        foreach (var impl in ctx.ImplementingTypes)
        {
            var castType = ParseTypeName(impl.CastTypeName);
            var block = CreateCastBlock(ctx, isFirst, impl);

            yield return ConversionOperatorDeclaration(
                    Token(SyntaxKind.ExplicitKeyword),
                    castType)
                .WithModifiers(
                    TokenList(
                        Token(SyntaxKind.PublicKeyword), 
                        Token(SyntaxKind.StaticKeyword)))
                .WithParameterList(
                    ParameterList(
                        SingletonSeparatedList(
                            Parameter(
                                    Identifier("value"))
                                .WithType(
                                    ctx.Type))))
                .WithLeadingTrivia(
                    TriviaFactory.DocsOpCast(ctx.Type, castType))
                .WithBody(HelperSyntaxFactory.UnsafeBody(block));

            // Generate reverse cast (impl.Type -> ctx.Type)
            var reverseBlock = CreateReverseCastBlock(ctx, isFirst, impl);
            yield return ConversionOperatorDeclaration(
                    Token(SyntaxKind.ExplicitKeyword),
                    ctx.Type)
                .WithModifiers(
                    TokenList(
                        Token(SyntaxKind.PublicKeyword),
                        Token(SyntaxKind.StaticKeyword),
                        Token(SyntaxKind.UnsafeKeyword)))
                .WithParameterList(
                    ParameterList(
                        SingletonSeparatedList(
                            Parameter(
                                    Identifier("value"))
                                .WithType(
                                    castType))))
                .WithLeadingTrivia(
                    TriviaFactory.DocsOpCast(castType, ctx.Type))
                .WithBody(HelperSyntaxFactory.UnsafeBody(reverseBlock));

            isFirst = false;

            if (!generatedFromComponentHandle && impl.IsComponent)
            {
                yield return GenerateFromComponentHandle(ctx);
                generatedFromComponentHandle = true;
            }
        }
    }

    private static BlockSyntax CreateCastBlock(StructStubGenerationContext ctx, bool isFirst, ImplementingType impl)
    {
        BlockSyntax block;
        var castType = ParseTypeName(impl.CastTypeName);

        if (isFirst)
        {
            block = Block(SingletonList<StatementSyntax>(
                ReturnStatement(
                    ObjectCreationExpression(castType)
                        .WithArgumentList(
                            ArgumentList(
                                SingletonSeparatedList(
                                    Argument(
                                        MemberAccessExpression(
                                            SyntaxKind.SimpleMemberAccessExpression,
                                            IdentifierName("value"),
                                            IdentifierName("Handle")))))))));
        }
        else
        {
            if (impl.CastPath.Count == 1)
            {
                var func = GenerateExternFunctionCast(ctx, impl.Name);

                var invoke = InvocationExpression(
                        IdentifierName("__PInvoke"))
                    .WithArgumentList(
                        ArgumentList(
                            SingletonSeparatedList(
                                Argument(
                                    MemberAccessExpression(
                                        SyntaxKind.SimpleMemberAccessExpression,
                                        IdentifierName("value"),
                                        IdentifierName("Handle"))))));

                var ret = ReturnStatement(
                    ObjectCreationExpression(castType)
                        .WithArgumentList(
                            ArgumentList(
                                SingletonSeparatedList(
                                    Argument(invoke)))));

                block = Block(
                    List<StatementSyntax>([
                        ret,
                        func
                    ]));
            }
            else
            {
                var cast = impl.CastPath.Aggregate((ExpressionSyntax)IdentifierName("value"), (current, c) => CastExpression(ParseTypeName(c), current));

                block = Block(SingletonList<StatementSyntax>(
                    ReturnStatement(cast)));
            }
        }

        return block;
    }

    private static BlockSyntax CreateReverseCastBlock(StructStubGenerationContext ctx, bool isFirst, ImplementingType impl)
    {
        BlockSyntax block;
        var castType = ParseTypeName(impl.CastTypeName);

        if (isFirst)
        {
            // First implementing type: direct handle access
            block = Block(SingletonList<StatementSyntax>(
                ReturnStatement(
                    ObjectCreationExpression(ctx.Type)
                        .WithArgumentList(
                            ArgumentList(
                                SingletonSeparatedList(
                                    Argument(
                                        MemberAccessExpression(
                                            SyntaxKind.SimpleMemberAccessExpression,
                                            IdentifierName("value"),
                                            IdentifierName("Handle")))))))));
        }
        else
        {
            if (impl.CastPath.Count == 1)
            {
                // Use extern function for the reverse cast
                var func = GenerateExternFunctionCastReverse(ctx, impl.Name);

                var invoke = InvocationExpression(
                        IdentifierName("__PInvoke"))
                    .WithArgumentList(
                        ArgumentList(
                            SingletonSeparatedList(
                                Argument(
                                    MemberAccessExpression(
                                        SyntaxKind.SimpleMemberAccessExpression,
                                        IdentifierName("value"),
                                        IdentifierName("Handle"))))));

                var ret = ReturnStatement(
                    ObjectCreationExpression(ctx.Type)
                        .WithArgumentList(
                            ArgumentList(
                                SingletonSeparatedList(
                                    Argument(invoke)))));

                block = Block(
                    List<StatementSyntax>([
                        ret,
                        func
                    ]));
            }
            else
            {
                // For multi-step cast paths, apply the reverse cast chain directly
                var cast = impl.CastPath.AsEnumerable().Reverse().Aggregate(
                    (ExpressionSyntax)IdentifierName("value"), 
                    (current, c) => CastExpression(ParseTypeName(c), current));

                // Wrap the result in a cast to ctx.Type
                var finalCast = CastExpression(ctx.Type, cast);

                block = Block(SingletonList<StatementSyntax>(
                    ReturnStatement(finalCast)));
            }
        }

        return block;
    }

    private static MethodDeclarationSyntax GenerateFromComponentHandle(StructStubGenerationContext ctx)
    {
        return MethodDeclaration(
                ParseName("nint"), 
                "FromComponentHandle")
            .WithModifiers(
                TokenList(
                    Token(SyntaxKind.PublicKeyword),
                    Token(SyntaxKind.StaticKeyword),
                    Token(SyntaxKind.UnsafeKeyword)))
            .WithParameterList(
                ParameterList(
                    SingletonSeparatedList(
                        Parameter(
                                Identifier("handle"))
                            .WithType(
                                ParseName("nint")))))
            .WithLeadingTrivia(
                TriviaFactory.InheritDoc())
            .WithBody(
                HelperSyntaxFactory.UnsafeBody(Block(
                    SingletonList<StatementSyntax>(
                        ReturnStatement(
                            MemberAccessExpression(
                                SyntaxKind.SimpleMemberAccessExpression,
                                ParenthesizedExpression(
                                    CastExpression(
                                        ctx.Type,
                                        ObjectCreationExpression(
                                                TypeNameGlobal(Constants.IComponentFQN))
                                            .WithArgumentList(
                                                ArgumentList(
                                                    SingletonSeparatedList(
                                                        Argument(
                                                            ParseName("handle"))))))), 
                                IdentifierName("Handle")))))));
    }


    private static LocalFunctionStatementSyntax GenerateExternFunctionCast(StructStubGenerationContext ctx, string target)
    {
        return HelperSyntaxFactory.GenerateExternFunction(
            library: ctx.Library, 
            externName: $"cast_{ctx.Declaration.Name}_to_{target}",
            externReturnType: IntPtrType, 
            parameters: [new HelperSyntaxFactory.ParamForwardInfo("ptr", IntPtrType, RefKind.None)]);
    }

    private static LocalFunctionStatementSyntax GenerateExternFunctionCastReverse(StructStubGenerationContext ctx, string source)
    {
        return HelperSyntaxFactory.GenerateExternFunction(
            library: ctx.Library, 
            externName: $"cast_{source}_to_{ctx.Declaration.Name}",
            externReturnType: IntPtrType, 
            parameters: [new HelperSyntaxFactory.ParamForwardInfo("ptr", IntPtrType, RefKind.None)]);
    }
}