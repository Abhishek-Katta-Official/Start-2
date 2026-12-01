namespace Matrimony.Integrations.Storage;

public static class LocalFileKeys
{
    public static string Create(string container, string fileName) =>
        $"{container}/{Guid.CreateVersion7():N}{Path.GetExtension(fileName)}";

    public static string ResolvePath(string root, string key)
    {
        var path = Path.GetFullPath(Path.Combine(root, key));
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        return path.StartsWith(Path.GetFullPath(root), StringComparison.OrdinalIgnoreCase)
            ? path
            : throw new InvalidOperationException("The file key points outside the storage root.");
    }
}
