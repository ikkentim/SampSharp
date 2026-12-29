using System.Collections.Immutable;
using System.Composition;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SampSharp.Analyzer;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace SampSharp.CodeFixes;

[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(Sash0010MakeMethodUnsafeCodeFixProvider)), Shared]
public class Sash0010MakeMethodUnsafeCodeFixProvider : CodeFixProvider
{
    private const string Title = "Make method unsafe";

    public sealed override ImmutableArray<string> FixableDiagnosticIds => [AnalyzerIds.Sash0010ApiStructMethodMustBeUnsafe.Id];

    public sealed override FixAllProvider GetFixAllProvider()
    {
        return WellKnownFixAllProviders.BatchFixer;
    }

    public sealed override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        var diagnostic = context.Diagnostics[0];

        var method = root
            ?.FindToken(diagnostic.Location.SourceSpan.Start).Parent
            ?.AncestorsAndSelf()
            .OfType<MethodDeclarationSyntax>()
            .FirstOrDefault();

        if (root == null || method == null)
        {
            return;
        }

        context.RegisterCodeFix(
            CodeAction.Create(
                title: Title,
                createChangedDocument: _ => Task.FromResult(context.Document.WithSyntaxRoot(root.ReplaceNode(method, MakeUnsafe(method)))),
                equivalenceKey: Title),
            diagnostic);
    }

    private static MethodDeclarationSyntax MakeUnsafe(MethodDeclarationSyntax method)
    {
        // 'partial' has to remain the last modifier.
        var index = method.Modifiers.IndexOf(SyntaxKind.PartialKeyword);
        var partial = method.Modifiers[index];

        var unsafeKeyword = Token(partial.LeadingTrivia, SyntaxKind.UnsafeKeyword, TriviaList(Space));
        var modifiers = method.Modifiers
            .Replace(partial, partial.WithLeadingTrivia())
            .Insert(index, unsafeKeyword);

        return method.WithModifiers(modifiers);
    }
}
