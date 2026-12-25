namespace Aria2;

/// <summary>Deletes downloads from disk, including ones that no <see cref="Aria2Lib" /> knows about anymore.</summary>
public static class DownloadFiles
{
    // aria2 keeps the state of an unfinished download next to it, in a file with this suffix.
    private const string ControlFileSuffix = ".aria2";

    /// <summary>
    ///     Deletes a download's files and control file, then the directories that leaves empty.
    ///     Never touches <paramref name="downloadDirectory" /> itself or anything outside it.
    /// </summary>
    public static void Delete(string downloadDirectory, IReadOnlyCollection<string> files)
    {
        if (files.Count == 0)
            return;

        var root = Path.TrimEndingDirectorySeparator(Path.GetFullPath(downloadDirectory));
        var parents = new HashSet<string>();

        foreach (var file in files)
        {
            var path = Path.GetFullPath(file);
            var relative = Path.GetRelativePath(root, path);
            if (relative is "." or ".." || relative.StartsWith(".." + Path.DirectorySeparatorChar) || Path.IsPathRooted(relative))
                continue;

            DeleteFile(path);

            // The control file of a multi-file torrent is named after its top directory instead.
            DeleteFile(path + ControlFileSuffix);
            DeleteFile(Path.Combine(root, relative.Split(Path.DirectorySeparatorChar)[0]) + ControlFileSuffix);

            for (var parent = Path.GetDirectoryName(path); parent is not null && parent.Length > root.Length; parent = Path.GetDirectoryName(parent))
                parents.Add(parent);
        }

        // Longest first, so that children go before their parents.
        foreach (var parent in parents.OrderByDescending(p => p.Length))
            if (Directory.Exists(parent) && !Directory.EnumerateFileSystemEntries(parent).Any())
                Directory.Delete(parent);
    }

    private static void DeleteFile(string path)
    {
        // File.Delete ignores a missing file, but not a missing directory.
        if (File.Exists(path))
            File.Delete(path);
    }
}
