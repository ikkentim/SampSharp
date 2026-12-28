using SampSharp.CodeGeneration.Shared.Helpers;

namespace SampSharp.SourceGenerator.Models;

/// <summary>
/// A struct from which numbered variants are generated.
/// </summary>
/// <param name="Name">The name of the struct.</param>
/// <param name="Namespace">The namespace of the struct.</param>
/// <param name="Declaration">The declaration of the struct with fully qualified type names.</param>
/// <param name="LeadingTrivia">The trivia before the declaration.</param>
/// <param name="NullableEnabled">Whether nullable reference types are enabled for the compilation.</param>
/// <param name="PreprocessorSymbols">The preprocessor symbols with which the declaration was parsed.</param>
/// <param name="Variants">The variants to generate.</param>
public sealed record NumberedTypeModel(
    string Name,
    string Namespace,
    string Declaration,
    string LeadingTrivia,
    bool NullableEnabled,
    EquatableArray<string> PreprocessorSymbols,
    EquatableArray<NumberedVariantModel> Variants);

/// <summary>
/// A variant of a numbered struct.
/// </summary>
/// <param name="Field">The name of the constant field to replace.</param>
/// <param name="Value">The value of the constant in the variant.</param>
public sealed record NumberedVariantModel(string Field, int Value);
