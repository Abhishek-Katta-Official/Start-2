namespace Matrimony.Notification.Tests.Architecture;

public static class SourceTree
{
    private const string SolutionFileName = "Matrimony.sln";

    private static readonly string[] GeneratedFolders = ["/bin/", "/obj/"];

    public static string Root { get; } = FindRoot(new DirectoryInfo(AppContext.BaseDirectory));

    public static IReadOnlyList<string> ListFilesMentioning(params string[] names) =>
        Directory.EnumerateFiles(Path.Combine(Root, "src"), "*.cs", SearchOption.AllDirectories)
            .Select(path => Path.GetRelativePath(Root, path).Replace('\\', '/'))
            .Where(path => !GeneratedFolders.Any(folder => path.Contains(folder, StringComparison.Ordinal)))
            .Where(path => Mentions(File.ReadAllText(Path.Combine(Root, path)), names))
            .Order(StringComparer.Ordinal)
            .ToList();

    private static bool Mentions(string source, string[] names) => names.Any(name => source.Contains(name, StringComparison.Ordinal));

    private static string FindRoot(DirectoryInfo? directory) =>
        directory is null ? throw new InvalidOperationException($"{SolutionFileName} was not found above the test output folder.")
        : File.Exists(Path.Combine(directory.FullName, SolutionFileName)) ? directory.FullName
        : FindRoot(directory.Parent);
}
