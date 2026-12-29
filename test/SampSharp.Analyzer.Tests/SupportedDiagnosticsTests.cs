using Microsoft.CodeAnalysis.Diagnostics;
using SampSharp.Analyzer;
using SampSharp.Analyzer.Analyzers;
using Shouldly;
using Xunit;

namespace SampSharp.Analyzer.Tests;

public class SupportedDiagnosticsTests
{
    public static TheoryData<DiagnosticAnalyzer, string> Cases() => new()
    {
        { new Sash0001ExtensionAttributeAnalyzer(), AnalyzerIds.Sash0001MissingExtensionAttribute.Id },
        { new Sash0002EventHandlerWithGenericParametersAnalyzer(), AnalyzerIds.Sash0002GenericEventHandlerUnsupported.Id },
        { new Sash0003ApiStructMustBeReadonlyPartialAnalyzer(), AnalyzerIds.Sash0003ApiStructMustBeReadonlyPartial.Id },
        { new Sash0004ApiStructMethodMarshalRefReturnNotSupportedAnalyzer(), AnalyzerIds.Sash0004ApiStructMarshalRefReturnUnsupported.Id },
        { new Sash0005ApiStructRequiresAllowUnsafeBlocks(), AnalyzerIds.Sash0005ApiStructRequiresAllowUnsafeBlocks.Id },
        { new Sash0006ApiStructBaseTypeMustBeApiStruct(), AnalyzerIds.Sash0006ApiStructBaseTypeMustBeApiStruct.Id },
        { new Sash0007ApiStructMustNotContainFields(), AnalyzerIds.Sash0007ApiStructMustNotContainFields.Id },
        { new Sash0008EventHandlerMarshalRefReturnUnsupported(), AnalyzerIds.Sash0008EventHandlerMarshalRefReturnUnsupported.Id },
        { new Sash0009ConflictingNativeSignaturesAnalyzer(), AnalyzerIds.Sash0009ConflictingNativeSignatures.Id },
        { new Sash0010ApiStructMethodMustBeUnsafeAnalyzer(), AnalyzerIds.Sash0010ApiStructMethodMustBeUnsafe.Id },
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public void SupportedDiagnostics_should_expose_exactly_one_descriptor_with_expected_id(DiagnosticAnalyzer analyzer, string expectedId)
    {
        analyzer.SupportedDiagnostics.Length.ShouldBe(1);
        analyzer.SupportedDiagnostics[0].Id.ShouldBe(expectedId);
    }
}

public class AnalyzerIdsTests
{
    [Fact]
    public void AnalyzerIds_should_all_use_Correctness_category_and_Error_severity()
    {
        var descriptors = new[]
        {
            AnalyzerIds.Sash0001MissingExtensionAttribute,
            AnalyzerIds.Sash0002GenericEventHandlerUnsupported,
            AnalyzerIds.Sash0003ApiStructMustBeReadonlyPartial,
            AnalyzerIds.Sash0004ApiStructMarshalRefReturnUnsupported,
            AnalyzerIds.Sash0005ApiStructRequiresAllowUnsafeBlocks,
            AnalyzerIds.Sash0006ApiStructBaseTypeMustBeApiStruct,
            AnalyzerIds.Sash0007ApiStructMustNotContainFields,
            AnalyzerIds.Sash0008EventHandlerMarshalRefReturnUnsupported,
            AnalyzerIds.Sash0009ConflictingNativeSignatures,
            AnalyzerIds.Sash0010ApiStructMethodMustBeUnsafe,
        };

        foreach (var d in descriptors)
        {
            d.Category.ShouldBe(DiagnosticCategories.Correctness);
            d.DefaultSeverity.ShouldBe(Microsoft.CodeAnalysis.DiagnosticSeverity.Error);
            d.IsEnabledByDefault.ShouldBeTrue();
            d.Id.ShouldStartWith("SASH");
        }
    }

    [Fact]
    public void AnalyzerIds_should_be_unique()
    {
        var ids = new[]
        {
            AnalyzerIds.Sash0001MissingExtensionAttribute.Id,
            AnalyzerIds.Sash0002GenericEventHandlerUnsupported.Id,
            AnalyzerIds.Sash0003ApiStructMustBeReadonlyPartial.Id,
            AnalyzerIds.Sash0004ApiStructMarshalRefReturnUnsupported.Id,
            AnalyzerIds.Sash0005ApiStructRequiresAllowUnsafeBlocks.Id,
            AnalyzerIds.Sash0006ApiStructBaseTypeMustBeApiStruct.Id,
            AnalyzerIds.Sash0007ApiStructMustNotContainFields.Id,
            AnalyzerIds.Sash0008EventHandlerMarshalRefReturnUnsupported.Id,
            AnalyzerIds.Sash0009ConflictingNativeSignatures.Id,
            AnalyzerIds.Sash0010ApiStructMethodMustBeUnsafe.Id,
        };

        ids.Distinct().Count().ShouldBe(ids.Length);
    }
}
