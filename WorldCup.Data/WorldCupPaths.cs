namespace WorldCup.Data;

public static class WorldCupPaths
{
    private static string? _rootDirectory;

    public static string RootDirectory
    {
        get => _rootDirectory ?? AppContext.BaseDirectory;
        set => _rootDirectory = Path.GetFullPath(value);
    }
    public static void InitializeFromBaseDirectory(string startDirectory)
    {
        var directory = new DirectoryInfo(startDirectory);
        while (directory is not null)
        {
            if (Directory.Exists(Path.Combine(directory.FullName, "config")))
            {
                RootDirectory = directory.FullName;
                return;
            }

            directory = directory.Parent;
        }

        RootDirectory = startDirectory;
    }
    public static string Resolve(string relativePath) =>
        Path.GetFullPath(Path.Combine(RootDirectory, relativePath));
}
