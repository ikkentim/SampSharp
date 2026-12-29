using SampSharp.CodeGeneration.Shared.Models;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SampSharp.CodeGeneration.Shared.Helpers;
using SampSharp.SourceGenerator.Models;
using SampSharp.CodeGeneration.Shared.SyntaxFactories;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;
using static SampSharp.CodeGeneration.Shared.SyntaxFactories.HelperSyntaxFactory;
using static SampSharp.CodeGeneration.Shared.SyntaxFactories.TypeSyntaxFactory;

namespace SampSharp.SourceGenerator.Generators.ApiStructs;

public static class ForwardingMembersGenerator
{
    /// <summary>
    /// Returns the models of the methods of the specified type which are to be forwarded.
    /// </summary>
    public static EquatableArray<ForwardingMethodModel> CreateMethodModels(ITypeSymbol implementingType)
    {
        // only forward public ordinary methods, excluding Equals
        return implementingType.GetMembers()
            .OfType<IMethodSymbol>()
            .Where(x => !x.IsStatic && x is
            {
                MethodKind: MethodKind.Ordinary,
                Name: not "Equals" and not "GetHashCode",
                DeclaredAccessibility: Accessibility.Public
            })
            .Select(CreateMethodModel)
            .ToEquatableArray();
    }

    private static ForwardingMethodModel CreateMethodModel(IMethodSymbol method)
    {
        var leadingTrivia = method.DeclaringSyntaxReferences
            .Select(x => x.GetSyntax())
            .OfType<MethodDeclarationSyntax>()
            .FirstOrDefault(x => x.HasLeadingTrivia)?
            .GetLeadingTrivia()
            .ToFullString() ?? string.Empty;

        var returnTypeName = TypeTextGlobal(method.ReturnType);
        if (method.ReturnNullableAnnotation == NullableAnnotation.Annotated)
        {
            returnTypeName += "?";
        }

        var isNative = method.DeclaringSyntaxReferences
            .Any(x => x.GetSyntax() is MethodDeclarationSyntax declaration && declaration.Modifiers.Any(SyntaxKind.PartialKeyword));

        return new ForwardingMethodModel(
            method.Name,
            returnTypeName,
            method.ReturnsVoid,
            method.ReturnsByRef,
            method.ReturnsByRefReadonly,
            ParameterModel.FromSymbols(method.Parameters),
            method.TypeParameters.Select(CreateTypeParameterModel).ToEquatableArray(),
            leadingTrivia,
            isNative,
            method.RequiresUnsafe(),
            method.HasUnsafeSignature());
    }

    private static TypeParameterModel CreateTypeParameterModel(ITypeParameterSymbol x)
    {
        return new TypeParameterModel(
            x.Name,
            x.HasReferenceTypeConstraint,
            x.HasUnmanagedTypeConstraint,
            x.HasValueTypeConstraint,
            x.HasNotNullConstraint,
            x.ConstraintTypes.Select(c => c.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)).ToEquatableArray(),
            x.HasConstructorConstraint);
    }

    /// <summary>
    /// Returns members for implementing the types specified in the CodeGen attribute.
    /// </summary>
    public static SyntaxList<MemberDeclarationSyntax> GenerateImplementingTypeMembers(StructStubGenerationContext ctx)
    {
        var result = List<MemberDeclarationSyntax>();

        foreach (var impl in ctx.ImplementingTypes)
        {
            foreach (var implementingMethod in impl.Methods)
            {
                // For an object which lives as long as the server the forwarding member guarantees the lifetime itself,
                // so the obligation only remains for what the caller passes in.
                var callerMustTakeCare = implementingMethod.RequiresUnsafe &&
                                         (!ctx.IsServerLifetime || implementingMethod.HasUnsafeSignature);

                // the documentation of the target must not put an obligation on the callers of a safe member
                var documentation = callerMustTakeCare
                    ? implementingMethod.LeadingTrivia
                    : WithoutSafetyDocumentation(implementingMethod.LeadingTrivia);

                var method = MethodDeclaration(
                        ReturnTypeName(implementingMethod.ReturnTypeName, implementingMethod.ReturnsByRef, implementingMethod.ReturnsByRefReadonly), 
                        implementingMethod.Name)
                    .WithParameterList(ToParameterListSyntax(implementingMethod.Parameters))
                    .WithModifiers(
                        TokenList(
                            Token(SyntaxKind.PublicKeyword)))
                    .WithLeadingTrivia(ParseLeadingTrivia(documentation));

                SimpleNameSyntax memberName = IdentifierName(implementingMethod.Name);
                if (implementingMethod.TypeParameters.Count > 0)
                {
                    method = method.WithTypeParameterList(
                        TypeParameterList(
                            SeparatedList(
                                implementingMethod.TypeParameters.Select(x => TypeParameter(x.Name)))));

                    memberName = GenericName(
                            Identifier(implementingMethod.Name))
                        .WithTypeArgumentList(
                            TypeArgumentList(
                                SeparatedList<TypeSyntax>(
                                    implementingMethod.TypeParameters.Select(x => IdentifierName(x.Name)))));
                }

                method = method.WithConstraintClauses(
                    List(
                        implementingMethod.TypeParameters
                            .Select(x => TypeParameterConstraintClause(IdentifierName(x.Name))
                                .WithConstraints(
                                    ToConstraintList(x)))));    

                var target = ParenthesizedExpression(
                    CastExpression(
                        ParseTypeName(impl.CastTypeName),
                        ThisExpression()));

                var invocation =  
                    InvocationExpression(
                            MemberAccessExpression(
                                SyntaxKind.SimpleMemberAccessExpression,
                                target,
                                memberName))
                        .WithArgumentList(
                            ArgumentList(
                                SeparatedList(
                                    implementingMethod.Parameters.Select(symbol => WithPInvokeParameterRefToken(Argument(IdentifierName(symbol.Name)), symbol.RefKind)))));
                

                if (implementingMethod.ReturnsVoid)
                {
                    method = method.WithBody(
                        Block(Guarded(ctx, implementingMethod, ExpressionStatement(invocation))));
                }
                else if (implementingMethod.ReturnsByRef || implementingMethod.ReturnsByRefReadonly)
                {
                    method = method.WithBody(
                        Block(Guarded(ctx, implementingMethod, ReturnStatement(
                                    RefExpression(invocation)))));
                }
                else
                {
                    method = method.WithBody(
                        Block(Guarded(ctx, implementingMethod, ReturnStatement(invocation))));
                }

                if (implementingMethod.RequiresUnsafe)
                {
                    if (callerMustTakeCare)
                    {
                        method = method.AddModifiers(Token(SyntaxKind.UnsafeKeyword));
                    }

                    method = method.WithBody(UnsafeBody(method.Body!));
                }

                result = result.Add(method);
            }
        }

        return result;
    }

    private static string WithoutSafetyDocumentation(string trivia)
    {
        return Regex.Replace(trivia, @"[ \t]*///[ \t]*<safety>.*?</safety>[ \t]*\r?\n", string.Empty, RegexOptions.Singleline);
    }

    /// <summary>
    /// Prefixes the forwarding statement with a handle guard if the target method is a native method, so the exception
    /// names the type the member was called on. Hand written members decide for themselves whether they accept an empty
    /// handle.
    /// </summary>
    private static SyntaxList<StatementSyntax> Guarded(StructStubGenerationContext ctx, ForwardingMethodModel target, StatementSyntax statement)
    {
        var result = SingletonList(statement);

        if (ctx.IsServerLifetime)
        {
            result = result.Insert(0, HandleGuardFactory.ThrowIfFreed(ctx.Declaration.Name, target.Name));
        }

        return target.IsNative || ctx.IsServerLifetime
            ? result.Insert(0, HandleGuardFactory.ThrowIfEmpty(ctx.Declaration.Name, target.Name))
            : result;
    }

    private static SeparatedSyntaxList<TypeParameterConstraintSyntax> ToConstraintList(TypeParameterModel x)
    {
        var result = SeparatedList<TypeParameterConstraintSyntax>();

        if (x.HasReferenceTypeConstraint)
        {
            result = result.Add(ClassOrStructConstraint(SyntaxKind.ClassConstraint));
        }
        
        if (x.HasUnmanagedTypeConstraint)
        {
            result = result.Add(TypeConstraint(IdentifierName("unmanaged")));
        }
        else if (x.HasValueTypeConstraint)
        {
            result = result.Add(ClassOrStructConstraint(SyntaxKind.StructConstraint));
        }

        if (x.HasNotNullConstraint)
        {
            result = result.Add(TypeConstraint(IdentifierName("notnull")));
        }
        

        result = result.AddRange(x.ConstraintTypes.Select(ToTypeConstraint));
        
        if (x.HasConstructorConstraint)
        {
            result = result.Add(ClassOrStructConstraint(SyntaxKind.ConstructorConstraint));
        }

        return result;
    }

    private static TypeParameterConstraintSyntax ToTypeConstraint(string typeName)
    {
        return TypeConstraint(ParseTypeName(typeName));
    }
}
