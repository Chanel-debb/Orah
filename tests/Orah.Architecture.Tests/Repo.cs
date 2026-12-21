using System.Xml.Linq;

namespace Orah.Architecture.Tests;

/// <summary>Finds the repo's project files, so the rules can check what they declare.</summary>
internal static class Repo
{
    public static string Root { get; } = FindRoot();

    /// <summary>Every project under src/, as full paths.</summary>
    public static IReadOnlyList<string> SourceProjects() =>
        Directory.GetDirectories(Path.Combine(Root, "src"))
            .SelectMany(folder => Directory.GetFiles(folder, "*.csproj"))
            .Order(StringComparer.Ordinal)
            .ToList();

    /// <summary>
    /// The values of one kind of reference in a project file,
    /// for example <c>ProjectReference</c> or <c>PackageReference</c>.
    /// </summary>
    public static IReadOnlyList<string> References(string projectFile, string kind) =>
        XDocument.Load(projectFile)
            .Descendants(kind)
            .Select(element => (string?)element.Attribute("Include"))
            .OfType<string>()
            .ToList();

    private static string FindRoot()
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
