using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using SampSharp.CodeGeneration.Shared;
using SampSharp.CodeGeneration.Shared.Helpers;

namespace SampSharp.Analyzer.Analyzers;

/// <summary>
/// An open.mp api struct is a pointer to a native object of which the lifetime is not tracked. The source generator
/// implements its partial methods by calling native code through that pointer, so callers must take care. This does not
/// apply to a struct with <c>OpenMpApiLifetime.Server</c>, unless the signature of the method contains a handle or a pointer.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class Sash0010ApiStructMethodMustBeUnsafeAnalyzer : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [AnalyzerIds.Sash0010ApiStructMethodMustBeUnsafe];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterSyntaxNodeAction(AnalyzeSyntaxNode, SyntaxKind.MethodDeclaration);
    }

    private static void AnalyzeSyntaxNode(SyntaxNodeAnalysisContext context)
    {
        var method = (MethodDeclarationSyntax)context.Node;

        // Only the declarations which the source generator implements.
        if (!method.Modifiers.Any(SyntaxKind.PartialKeyword) ||
            method.Modifiers.Any(SyntaxKind.StaticKeyword) ||
            method.Modifiers.Any(SyntaxKind.UnsafeKeyword) ||
            method.TypeParameterList != null ||
            method.Body != null ||
            method.ExpressionBody != null ||
            method.Parent is not StructDeclarationSyntax)
        {
            return;
        }

        var apiAttributeType = context.Compilation.GetTypeByMetadataName(Constants.ApiAttributeFQN);

        if (apiAttributeType == null)
        {
            return;
        }

        var symbol = context.SemanticModel.GetDeclaredSymbol(method, context.CancellationToken);
        var containingType = symbol?.ContainingType;

        if (containingType == null ||
            !containingType.GetAttributes().Any(x => SymbolEqualityComparer.Default.Equals(x.AttributeClass, apiAttributeType)))
        {
            return;
        }

        // The generated code guarantees the lifetime of an object which lives as long as the server does.
        if (containingType.IsServerLifetimeApi() && !symbol!.HasUnsafeSignature())
        {
            return;
        }

        context.ReportDiagnostic(Diagnostic.Create(
            AnalyzerIds.Sash0010ApiStructMethodMustBeUnsafe,
            method.Identifier.GetLocation(),
            method.Identifier.ToString()));
    }
}
