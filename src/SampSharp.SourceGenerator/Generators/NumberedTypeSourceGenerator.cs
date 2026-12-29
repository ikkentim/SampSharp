using SampSharp.CodeGeneration.Shared;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SampSharp.SourceGenerator.SyntaxFactories;
using Microsoft.CodeAnalysis.Text;
using SampSharp.CodeGeneration.Shared.Helpers;
using SampSharp.SourceGenerator.Models;
using SampSharp.CodeGeneration.Shared.SyntaxFactories;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace SampSharp.SourceGenerator.Generators;

[Generator]
public class NumberedTypeSourceGenerator : IIncrementalGenerator
{
    /// <summary>
    /// The name of the pipeline step which produces the models.
    /// </summary>
    public const string TrackingName = "NumberedTypeModels";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var models = context.SyntaxProvider.ForAttributeWithMetadataName(Constants.NumberedTypeGeneratorAttributeFQN,
                predicate: static (s, _) => s is StructDeclarationSyntax,
                transform: static (ctx, _) => GetModel(ctx))
            .Where(x => x is not null)
            .WithTrackingName(TrackingName);

        context.RegisterSourceOutput(models, static (spc, model) => Execute(model!, spc));
    }

    private static NumberedTypeModel? GetModel(GeneratorAttributeSyntaxContext context)
    {
        var symbol = (INamedTypeSymbol)context.TargetSymbol;

        // Get the original struct declaration
        if (symbol.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() is not StructDeclarationSyntax declaration)
        {
            return null;
        }

        var compilation = context.SemanticModel.Compilation;

        // Get the struct with fully qualified types. The rewritten syntax may lack whitespace between tokens, so
        // normalize it before converting it to text.
        var qualified = FullyQualifyTypes(declaration, compilation)
            .WithoutLeadingTrivia()
            .NormalizeWhitespace(elasticTrivia: true)
            .ToFullString();

        var variants = context.Attributes.Select(x => new NumberedVariantModel(
            x.ConstructorArguments[0].Value as string ?? "unknown",
            (int)x.ConstructorArguments[1].Value!));

        var parseOptions = (CSharpParseOptions)declaration.SyntaxTree.Options;

        return new NumberedTypeModel(
            symbol.Name,
            NamespaceFactory.GetNamespaceName(symbol),
            qualified,
            declaration.GetLeadingTrivia().ToFullString(),
            compilation.Options.NullableContextOptions == NullableContextOptions.Enable,
            parseOptions.PreprocessorSymbolNames.ToEquatableArray(),
            variants.ToEquatableArray());
    }

    private static void Execute(NumberedTypeModel model, SourceProductionContext context)
    {
        foreach (var variant in model.Variants)
        {
            var newStructName = GetNewStructName(model.Name, variant.Value);
            var source = GenerateNewStructSource(model, newStructName, variant);

            context.AddSource($"{newStructName}.g.cs", source);
        }
    }

    private static string GetNewStructName(string originalName, int value)
    {
        var numberIndex = originalName.Length - 1;
        while (numberIndex >= 0 && char.IsDigit(originalName[numberIndex]))
        {
            numberIndex--;
        }

        var baseName = originalName.Substring(0, numberIndex + 1);
        return $"{baseName}{value}";
    }

    private static SourceText GenerateNewStructSource(NumberedTypeModel model, string newStructName, NumberedVariantModel variant)
    {
        var fieldName = variant.Field;
        var value = variant.Value;
        var parseOptions = CSharpParseOptions.Default.WithPreprocessorSymbols(model.PreprocessorSymbols);
        var qualifiedStruct = (StructDeclarationSyntax)ParseMemberDeclaration(model.Declaration, options: parseOptions)!;

        // Rename the struct
        var updatedStruct = qualifiedStruct.WithIdentifier(Identifier(newStructName));

        // Enable nullable if required
        if (model.NullableEnabled)
        {
            
            updatedStruct = updatedStruct.WithOpenBraceToken(
                updatedStruct.OpenBraceToken.WithTrailingTrivia(TriviaList(
                Trivia(
                    NullableDirectiveTrivia(
                        Token(SyntaxKind.EnableKeyword),
                        true)))));
        }

        // Replace the constant field value
        var members = updatedStruct.Members.Select(member =>
        {
            if (member is FieldDeclarationSyntax fieldDeclaration && fieldDeclaration.Modifiers.Any(SyntaxKind.ConstKeyword) &&
                fieldDeclaration.Declaration.Variables.Any(v => v.Identifier.Text == fieldName))
            {
                // Update the constant value
                var updatedVariables = fieldDeclaration.Declaration.Variables.Select(variable =>
                {
                    if (variable.Identifier.Text == fieldName)
                    {
                        return variable.WithInitializer(
                            EqualsValueClause(LiteralExpression(SyntaxKind.NumericLiteralExpression, Literal(value))));
                    }

                    return variable;
                });

                var updatedDeclaration = fieldDeclaration.Declaration.WithVariables(SeparatedList(updatedVariables));
                return fieldDeclaration.WithDeclaration(updatedDeclaration);
            }

            if (member is ConstructorDeclarationSyntax constructor)
            {
                // Replace the type name in constructors
                var updatedConstructor = constructor.WithIdentifier(Identifier(newStructName));
                return updatedConstructor;
            }

            return member; // Keep other members unchanged
        });

        // Update the struct with modified members
        updatedStruct = updatedStruct.WithMembers(List(members));
        
        // Ensure attributes have fully qualified names
        var updatedAttributes = updatedStruct.AttributeLists.Select(attributeList =>
            AttributeList(SeparatedList(
                attributeList.Attributes.Where(attribute => !attribute.Name.ToString().Contains("NumberedTypeGenerator")))))
            .Where(x => x.Attributes.Count > 0);
        
        updatedAttributes = updatedAttributes.Append(AttributeFactory.GeneratedCode());

        updatedStruct = updatedStruct
            .WithAttributeLists(
                List(updatedAttributes))
            .WithLeadingTrivia(
                ParseLeadingTrivia(model.LeadingTrivia));

        // Generate the updated namespace and code
        var unit = NamespaceFactory.UnitInNamespace(model.Namespace, updatedStruct);

        // Without a namespace the first token belongs to the struct, so keep its leading trivia.
        unit = unit.WithLeadingTrivia(
            unit.GetLeadingTrivia().InsertRange(0, [
                TriviaFactory.AutoGeneratedComment(),
                TriviaFactory.NullableEnable()
            ]));

        var sourceText = unit.NormalizeWhitespace(elasticTrivia: true)
            .GetText(Encoding.UTF8);

        return sourceText;
    }

    private static StructDeclarationSyntax FullyQualifyTypes(StructDeclarationSyntax structDeclaration, Compilation compilation)
    {
        // Traverse the original tree and resolve symbols
        var semanticModel = compilation.GetSemanticModel(structDeclaration.SyntaxTree);

        // Create a new rewriter that works on symbols tied to the original syntax tree
        var rewriter = new FullyQualifiedTypeRewriter(semanticModel);
        return (StructDeclarationSyntax)rewriter.Visit(structDeclaration);
    }
}
