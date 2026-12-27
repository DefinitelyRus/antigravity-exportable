using AntigravityExportable.Core.Abstractions;

namespace AntigravityExportable.Core.Platform;

/// <summary>
/// Default <see cref="IFileSystem"/> implementation backed by System.IO.
/// </summary>
public sealed class PhysicalFileSystem : IFileSystem
{
    #region Public Methods

    /// <inheritdoc />
    public bool FileExists(string path)
    {
        return File.Exists(path);
    }

    /// <inheritdoc />
    public bool DirectoryExists(string path)
    {
        return Directory.Exists(path);
    }

    /// <inheritdoc />
    public void CreateDirectory(string path)
    {
        Directory.CreateDirectory(path);
    }

    /// <inheritdoc />
    public IEnumerable<string> EnumerateFiles(string path)
    {
        return Directory.EnumerateFiles(
            path,
            "*",
            SearchOption.AllDirectories);
    }

    /// <inheritdoc />
    public string ReadAllText(string path)
    {
        using FileStream stream = new(
            path,
            FileMode.Open,
            FileAccess.Read,
            FileShare.ReadWrite);
        using StreamReader reader = new(stream);
        return reader.ReadToEnd();
    }

    /// <inheritdoc />
    public void WriteAllText(string path, string content)
    {
        string? dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir))
        {
            Directory.CreateDirectory(dir);
        }

        File.WriteAllText(path, content);
    }

    /// <inheritdoc />
    public byte[] ReadAllBytes(string path)
    {
        return File.ReadAllBytes(path);
    }

    /// <inheritdoc />
    public void WriteAllBytes(string path, byte[] bytes)
    {
        string? dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir))
        {
            Directory.CreateDirectory(dir);
        }

        File.WriteAllBytes(path, bytes);
    }

    #endregion
}
