using System.Collections.Concurrent;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using SampSharp.CodeGeneration.Shared;
using SampSharp.CodeGeneration.Shared.Marshalling;

namespace SampSharp.Analyzer.Analyzers;

/// <summary>
/// Reports open.mp api methods which resolve to the same native export with different native signatures.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public class Sash0009ConflictingNativeSignaturesAnalyzer : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [AnalyzerIds.Sash0009ConflictingNativeSignatures];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(AnalyzeCompilation);
    }

    private static void AnalyzeCompilation(CompilationStartAnalysisContext context)
    {
        var apiAttributeType = context.Compilation.GetTypeByMetadataName(Constants.ApiAttributeFQN);

        if (apiAttributeType == null)
        {
            return;
        }

        var factory = new IdentifierStubContextFactory(WellKnownMarshallerTypes.Create(context.Compilation));
        var declarations = new ConcurrentBag<Declaration>();

        context.RegisterSymbolAction(symbolContext =>
        {
            var type = (INamedTypeSymbol)symbolContext.Symbol;
            var attribute = type.GetAttributes()
                .FirstOrDefault(x => SymbolEqualityComparer.Default.Equals(x.AttributeClass, apiAttributeType));

            if (attribute == null)
            {
                return;
            }

            var library = NativeExport.GetLibrary(attribute);
            var nativeTypeName = NativeExport.GetNativeTypeName(attribute, type);

            // the same methods as the source generator generates an import for
            var methods = type.GetMembers()
                .OfType<IMethodSymbol>()
                .Where(x => x.IsPartialDefinition && !x.IsStatic && !x.IsGenericMethod);

            foreach (var method in methods)
            {
                var parameters = method.Parameters
                    .Select(x => factory.Create(x, MarshalDirection.ManagedToUnmanaged))
                    .ToArray();
                var returnValue = factory.Create(method, MarshalDirection.ManagedToUnmanaged);

                declarations.Add(new Declaration(
                    method,
                    library,
                    NativeExport.GetName(method, nativeTypeName),
                    NativeExport.GetSignature(method, parameters, returnValue)));
            }
        }, SymbolKind.NamedType);

        // Export names are checked across all types: multiple types can share a native type name.
        context.RegisterCompilationEndAction(endContext =>
        {
            var conflicts = declarations
                .GroupBy(x => (x.Library, x.Name))
                .Where(x => x.Select(y => y.Signature).Distinct().Count() > 1);

            foreach (var conflict in conflicts)
            {
                foreach (var declaration in conflict)
                {
                    endContext.ReportDiagnostic(
                        Diagnostic.Create(
                            AnalyzerIds.Sash0009ConflictingNativeSignatures,
                            declaration.Method.Locations[0],
                            declaration.Method.ToDisplayString(),
                            declaration.Name));
                }
            }
        });
    }

    private sealed class Declaration(IMethodSymbol method, string library, string name, string signature)
    {
        public IMethodSymbol Method { get; } = method;
        public string Library { get; } = library;
        public string Name { get; } = name;
        public string Signature { get; } = signature;
    }
}
