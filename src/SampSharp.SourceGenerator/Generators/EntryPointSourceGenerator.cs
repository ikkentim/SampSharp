using SampSharp.CodeGeneration.Shared;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using SampSharp.CodeGeneration.Shared.SyntaxFactories;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;
using static SampSharp.CodeGeneration.Shared.SyntaxFactories.TypeSyntaxFactory;

namespace SampSharp.SourceGenerator.Generators;

[Generator]
public class EntryPointSourceGenerator : IIncrementalGenerator
{
    /// <summary>
    /// The name of the pipeline step which produces the models.
    /// </summary>
    public const string TrackingName = "EntryPointModels";

    // Includes the classes which contain a nested class.
    private static readonly SymbolDisplayFormat _nameFormat =
        SymbolDisplayFormat.FullyQualifiedFormat.WithGlobalNamespaceStyle(SymbolDisplayGlobalNamespaceStyle.Omitted);

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var provider = context.SyntaxProvider.CreateSyntaxProvider(
                (node, _) => node is ClassDeclarationSyntax { BaseList: not null },
                (ctx, ct) =>
                {
                    var classDeclaration = (ClassDeclarationSyntax)ctx.Node;
                    var semanticModel = ctx.SemanticModel;

                    if (semanticModel.GetDeclaredSymbol(classDeclaration, ct) is { IsAbstract: false } classSymbol)
                    {
                        var interf = semanticModel.Compilation.GetTypeByMetadataName("SampSharp.OpenMp.Core.IStartup");
                        if (interf != null && classSymbol.AllInterfaces.Contains(interf))
                        {
                            return classSymbol.ToDisplayString(_nameFormat);
                        }
                    }

                    return null;
                })
            .Where(name => name != null)
            .WithTrackingName(TrackingName);

        // A partial class is found once for every part which has a base list.
        context.RegisterSourceOutput(provider.Collect().SelectMany((names, _) => names.Distinct()), Execute);
    }

    private static void Execute(SourceProductionContext ctx, string? startupName)
    {
        var source = Generate(startupName!);
        
        ctx.AddSource("EntryPoint.g.cs", source);
    }

    private static SourceText Generate(string startupName)
    {
        var startup = TypeNameGlobal(startupName);

        var unit = CompilationUnit()
            .WithMembers(
                SingletonList<MemberDeclarationSyntax>(
                    NamespaceDeclaration(ParseName("SampSharp"))
                    .WithMembers(
                        SingletonList<MemberDeclarationSyntax>(
                            ClassDeclaration("Entrypoint")
                            .WithModifiers(
                                TokenList(
                                    Token(SyntaxKind.PublicKeyword), 
                                    Token(SyntaxKind.StaticKeyword)))
                            .WithAttributeLists(
                                List([
                                    AttributeFactory.GeneratedCode()
                                ]))
                            .WithMembers(
                                List<MemberDeclarationSyntax>([
                                    FieldDeclaration(
                                            VariableDeclaration(
                                                    startup)
                                            .WithVariables(
                                                SingletonSeparatedList(
                                                    VariableDeclarator(
                                                        Identifier("_startup"))
                                                    .WithInitializer(
                                                        EqualsValueClause(
                                                            ImplicitObjectCreationExpression())))))
                                        .WithModifiers(
                                            TokenList(
                                                Token(SyntaxKind.PrivateKeyword),
                                                Token(SyntaxKind.StaticKeyword),
                                                Token(SyntaxKind.ReadOnlyKeyword))),
                                        FieldDeclaration(
                                            VariableDeclaration(
                                                TypeNameGlobal(Constants.StartupContextFQN))
                                            .WithVariables(
                                                SingletonSeparatedList(
                                                    VariableDeclarator(
                                                        Identifier("_context")))))
                                        .WithModifiers(
                                            TokenList(
                                                Token(SyntaxKind.PrivateKeyword), 
                                                Token(SyntaxKind.StaticKeyword))),
                                        MethodDeclaration(
                                            PredefinedType(
                                                Token(SyntaxKind.VoidKeyword)),
                                            Identifier("Initialize"))
                                        .WithAttributeLists(
                                            SingletonList(
                                                AttributeFactory.UnmanagedCallersOnly()))
                                        .WithModifiers(
                                            TokenList(
                                                Token(SyntaxKind.PublicKeyword),
                                                Token(SyntaxKind.StaticKeyword)))
                                        .WithParameterList(
                                            ParameterList(
                                                SingletonSeparatedList(
                                                    Parameter(
                                                            Identifier("inf"))
                                                    .WithType(
                                                        TypeNameGlobal(Constants.InitParamsFQN)))))
                                        .WithBody(
                                            Block(
                                                ExpressionStatement(
                                                    AssignmentExpression(
                                                        SyntaxKind.SimpleAssignmentExpression,
                                                        IdentifierName("_context"),
                                                        ObjectCreationExpression(
                                                                TypeNameGlobal(Constants.StartupContextFQN))
                                                        .WithArgumentList(
                                                            ArgumentList(
                                                                SingletonSeparatedList(
                                                                    Argument(
                                                                        IdentifierName(
                                                                            Identifier("inf")))))))),
                                                ExpressionStatement(
                                                    InvocationExpression(
                                                        MemberAccessExpression(
                                                            SyntaxKind.SimpleMemberAccessExpression,
                                                            IdentifierName("_context"),
                                                            IdentifierName("InitializeUsing")))
                                                    .WithArgumentList(
                                                        ArgumentList(
                                                            SingletonSeparatedList(
                                                                Argument(
                                                                    IdentifierName("_startup")))))))),
                                        MethodDeclaration(
                                            PredefinedType(
                                                Token(SyntaxKind.VoidKeyword)),
                                            Identifier("Main"))
                                        .WithModifiers(
                                            TokenList(
                                                Token(SyntaxKind.PublicKeyword), 
                                                Token(SyntaxKind.StaticKeyword)))
                                        .WithBody(
                                            Block(
                                                SingletonList<StatementSyntax>(
                                                    StatementFactory.Invoke(Constants.StartupContextFQN, "MainInfoProvider"))))
                                ]))))));

        var sourceText = unit.NormalizeWhitespace(elasticTrivia: true)
            .GetText(Encoding.UTF8);

        return sourceText;
    }
}