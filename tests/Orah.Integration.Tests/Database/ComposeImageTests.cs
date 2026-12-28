namespace Orah.Integration.Tests.Database;

/// <summary>
/// The tests and local development must use the same database image. Otherwise the tests
/// could pass on one version while everyone runs another.
/// </summary>
public class ComposeImageTests
{
    [Fact]
    public void Compose_uses_the_same_database_image_as_the_tests()
    {
        var composeFile = Path.Combine(FindRepoRoot(), "compose.yaml");
        Assert.True(File.Exists(composeFile), $"{composeFile} doesn't exist.");

        Assert.Equal(PostgresFixture.Image, FindDbImage(File.ReadAllLines(composeFile)));
    }

    // Finds the "image:" line inside the "db:" service. Reading these two lines doesn't need
    // a YAML package. If the file's layout changes, this returns null and the test fails.
    private static string? FindDbImage(string[] lines) =>
        lines
            .SkipWhile(line => line.TrimEnd() != "  db:")
            .Skip(1)
            // The service ends at the next line that isn't indented deeper than "db:" itself.
            .TakeWhile(line => string.IsNullOrWhiteSpace(line) || line.StartsWith("   ", StringComparison.Ordinal))
            .Select(line => line.Trim())
            .Where(line => line.StartsWith("image:", StringComparison.Ordinal))
            .Select(line => line["image:".Length..].Trim().Trim('"', '\''))
            .FirstOrDefault();

    private static string FindRepoRoot()
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            if (File.Exists(Path.Combine(folder.FullName, "Orah.slnx")))
            {
                return folder.FullName;
            }
        }

        throw new InvalidOperationException($"Orah.slnx wasn't found in any folder above {AppContext.BaseDirectory}.");
    }
}
