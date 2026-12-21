using ArchUnitNET.Fluent.Syntax.Elements.Types;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnitV3;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace Orah.Architecture.Tests;

/// <summary>
/// Rule 2: dependencies point inward, toward Orah.Core (ADR 0007).
/// The rules match namespace patterns, so they also cover projects that don't exist yet.
/// </summary>
public class LayerRuleTests
{
    private const string Core = @"^Orah\.Core(\.|$)";
    private const string InfrastructureOrAdapters = @"^Orah\.(Infrastructure|Adapters)(\.|$)";
    private const string Hosts = @"^Orah\.(Api|Worker)(\.|$)";

    // Loading is slow, so it happens once for all the rules.
    private static readonly ArchUnitNET.Domain.Architecture _orah =
        new ArchLoader().LoadAssemblies(LoadOrahAssemblies()).Build();

    [Fact]
    public void Core_does_not_depend_on_infrastructure_or_adapters() =>
        Types().That().ResideInNamespaceMatching(Core)
            .Should().NotDependOnAny(TypesIn(InfrastructureOrAdapters))
            .Because("Core defines the ports, and never knows who implements them (ADR 0007)")
            .Check(_orah);

    [Fact]
    public void Core_does_not_depend_on_a_host() =>
        Types().That().ResideInNamespaceMatching(Core)
            .Should().NotDependOnAny(TypesIn(Hosts))
            .Because("the API and Worker are built on Core, not the other way around (ADR 0009)")
            .Check(_orah);

    [Fact]
    public void Infrastructure_and_adapters_do_not_depend_on_a_host() =>
        Types().That().ResideInNamespaceMatching(InfrastructureOrAdapters)
            .Should().NotDependOnAny(TypesIn(Hosts))
            .Because("both hosts must be able to use them (ADR 0009)")
            // ArchUnitNET fails a rule that matches no types. That's right for Core, but
            // Infrastructure and the adapters don't exist yet. Remove this line once one does.
            .WithoutRequiringPositiveResults()
            .Check(_orah);

    // "true" includes types that Orah's code uses but that weren't loaded themselves.
    private static GivenTypesConjunction TypesIn(string namespacePattern) =>
        Types(true).That().ResideInNamespaceMatching(namespacePattern);

    // Every project under src/ ends up next to this test, because the test project references
    // them all. ProjectCoverageTests fails if one is missing.
    private static System.Reflection.Assembly[] LoadOrahAssemblies() =>
        Directory.GetFiles(AppContext.BaseDirectory, "Orah.*.dll")
            .Select(Path.GetFileNameWithoutExtension)
            .OfType<string>()
            .Where(name => !name.EndsWith(".Tests", StringComparison.Ordinal))
            .Select(System.Reflection.Assembly.Load)
            .ToArray();
}
