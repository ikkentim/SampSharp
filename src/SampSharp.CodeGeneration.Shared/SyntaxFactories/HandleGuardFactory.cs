using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace SampSharp.CodeGeneration.Shared.SyntaxFactories;

public static class HandleGuardFactory
{
    /// <summary>
    /// Returns the statement <c>HandleGuard.ThrowIfEmpty(_handle, "Type.Member");</c>.
    /// </summary>
    public static StatementSyntax ThrowIfEmpty(string typeName, string memberName)
    {
        return Guard("ThrowIfEmpty", typeName, memberName);
    }

    /// <summary>
    /// Returns the statement <c>HandleGuard.ThrowIfFreed(_handle, "Type.Member");</c>.
    /// </summary>
    public static StatementSyntax ThrowIfFreed(string typeName, string memberName)
    {
        return Guard("ThrowIfFreed", typeName, memberName);
    }

    private static ExpressionStatementSyntax Guard(string guard, string typeName, string memberName)
    {
        return ExpressionStatement(
            InvocationExpression(
                    MemberAccessExpression(
                        SyntaxKind.SimpleMemberAccessExpression,
                        TypeSyntaxFactory.TypeNameGlobal(Constants.HandleGuardFQN),
                        IdentifierName(guard)))
                .WithArgumentList(
                    ArgumentList(
                        SeparatedList([
                            Argument(IdentifierName("_handle")),
                            Argument(LiteralExpression(SyntaxKind.StringLiteralExpression, Literal($"{typeName}.{memberName}")))
                        ]))));
    }
}
