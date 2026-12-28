using Microsoft.CodeAnalysis;

namespace SampSharp.SourceGenerator.Diagnostics;

/// <summary>
/// Diagnostics reported by the source generator. This file is also compiled into SampSharp.Analyzer, which tracks the
/// releases of all SampSharp rules.
/// </summary>
internal static class GeneratorDiagnostics
{
#pragma warning disable RS2008 // release tracking is done by SampSharp.Analyzer
    public static readonly DiagnosticDescriptor Sash0009ConflictingNativeSignatures = new(
        "SASH0009",
        "Conflicting signatures for open.mp native export",
        "open.mp api function '{0}' resolves to native export '{1}' which is also declared with a different native signature",
        "Correctness",
        DiagnosticSeverity.Error,
        true,
        "Methods which resolve to the same native export must have the same native signature. Use 'OpenMpApiOverload' or 'OpenMpApiFunction' to select the export each method calls.");
#pragma warning restore RS2008
}
