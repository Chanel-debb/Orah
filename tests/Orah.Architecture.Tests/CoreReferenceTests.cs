using System.Reflection;
using System.Runtime.InteropServices;

namespace Orah.Architecture.Tests;

/// <summary>
/// Rule 1: Orah.Core depends on .NET itself and nothing else (ADR 0007).
/// These tests don't need to know what future adapters are called.
/// </summary>
public class CoreReferenceTests
{
    [Fact]
    public void Core_uses_only_assemblies_that_are_part_of_dotnet()
    {
        // The allow-list is what ships in the .NET runtime's own folder. A "System.*" name check
        // would be too loose: some packages on NuGet use that prefix too. ASP.NET Core lives in
        // a different folder, so it isn't allowed either.
        var allowed = Directory.GetFiles(RuntimeEnvironment.GetRuntimeDirectory(), "*.dll")
            .Select(Path.GetFileNameWithoutExtension)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var notAllowed = Assembly.Load("Orah.Core")
            .GetReferencedAssemblies()
            .Select(assembly => assembly.Name)
            .Where(name => !allowed.Contains(name))
            .ToList();

        Assert.True(
            notAllowed.Count == 0,
            $"Orah.Core may only use .NET's own assemblies (ADR 0007), but it uses: {string.Join(", ", notAllowed)}.");
    }

    // The compiler leaves a reference out of the built assembly until some code uses it,
    // so the test above can't see an unused one. This test reads the project file instead.
    [Theory]
    [InlineData("ProjectReference")]
    [InlineData("PackageReference")]
    [InlineData("FrameworkReference")]
    [InlineData("Reference")]
    public void Core_project_file_declares_no_references(string kind)
    {
        var coreProject = Path.Combine(Repo.Root, "src", "Orah.Core", "Orah.Core.csproj");

        var declared = Repo.References(coreProject, kind);

        Assert.True(
            declared.Count == 0,
            $"Orah.Core.csproj must not have any {kind} (ADR 0007), but it has: {string.Join(", ", declared)}.");
    }
}
