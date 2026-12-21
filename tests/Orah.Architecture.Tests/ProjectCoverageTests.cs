namespace Orah.Architecture.Tests;

/// <summary>
/// Rule 3: every project under src/ is covered by the architecture tests, so a new
/// project can't skip the rules because someone forgot to add it.
/// </summary>
public class ProjectCoverageTests
{
    [Fact]
    public void Every_source_project_is_referenced_by_the_architecture_tests()
    {
        var testFolder = Path.Combine(Repo.Root, "tests", "Orah.Architecture.Tests");
        var referenced = Repo.References(Path.Combine(testFolder, "Orah.Architecture.Tests.csproj"), "ProjectReference")
            // Project files use "\" in paths, which only Windows understands.
            .Select(path => Path.GetFullPath(Path.Combine(testFolder, path.Replace('\\', Path.DirectorySeparatorChar))))
            .ToHashSet(StringComparer.Ordinal);

        var sourceProjects = Repo.SourceProjects();
        var missing = sourceProjects
            .Where(project => !referenced.Contains(project))
            .Select(project => Path.GetRelativePath(Repo.Root, project))
            .ToList();

        // Without this, the test would pass if it looked in the wrong folder and found nothing.
        Assert.NotEmpty(sourceProjects);
        Assert.True(
            missing.Count == 0,
            $"Add a ProjectReference to tests/Orah.Architecture.Tests/Orah.Architecture.Tests.csproj for: {string.Join(", ", missing)}.");
    }
}
