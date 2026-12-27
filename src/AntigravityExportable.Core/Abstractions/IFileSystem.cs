using AntigravityExportable.Core.Models;

namespace AntigravityExportable.Core.Abstractions;

/// <summary>
/// Abstracts file system operations for testability.
/// </summary>
public interface IFileSystem
{
    /// <summary>
    /// Determines whether the specified file exists.
    /// </summary>
    /// <param name="path">The file path.</param>
    /// <returns>True if the file exists; otherwise false.</returns>
    bool FileExists(string path);

    /// <summary>
    /// Determines whether the specified directory exists.
    /// </summary>
    /// <param name="path">The directory path.</param>
    /// <returns>True if the directory exists; otherwise false.</returns>
    bool DirectoryExists(string path);

    /// <summary>
    /// Creates all directories in the specified path.
    /// </summary>
    /// <param name="path">The directory path.</param>
    void CreateDirectory(string path);

    /// <summary>
    /// Enumerates all files recursively under the given directory.
    /// </summary>
    /// <param name="path">The root directory path.</param>
    /// <returns>A sequence of full file paths.</returns>
    IEnumerable<string> EnumerateFiles(string path);

    /// <summary>
    /// Reads all text from a file.
    /// </summary>
    /// <param name="path">The file path.</param>
    /// <returns>The file text content.</returns>
    string ReadAllText(string path);

    /// <summary>
    /// Writes all text to a file, creating parent directories if needed.
    /// </summary>
    /// <param name="path">The file path.</param>
    /// <param name="content">The text content.</param>
    void WriteAllText(string path, string content);

    /// <summary>
    /// Reads all bytes from a file.
    /// </summary>
    /// <param name="path">The file path.</param>
    /// <returns>The file byte content.</returns>
    byte[] ReadAllBytes(string path);

    /// <summary>
    /// Writes all bytes to a file, creating parent directories if needed.
    /// </summary>
    /// <param name="path">The file path.</param>
    /// <param name="bytes">The byte content.</param>
    void WriteAllBytes(string path, byte[] bytes);
}

/// <summary>
/// Abstracts reading and writing device-wide environment variables.
/// </summary>
public interface IEnvironmentStore
{
    /// <summary>
    /// Gets all environment variables for the specified scope.
    /// </summary>
    /// <param name="scope">The variable scope.</param>
    /// <returns>A dictionary of variable names to values.</returns>
    IDictionary<string, string> GetVariables(EnvironmentVariableScope scope);

    /// <summary>
    /// Sets an environment variable in the specified scope.
    /// </summary>
    /// <param name="name">The variable name.</param>
    /// <param name="value">The variable value.</param>
    /// <param name="scope">The variable scope.</param>
    void SetVariable(
        string name,
        string value,
        EnvironmentVariableScope scope);

    /// <summary>
    /// Determines whether the current process can write machine-scope vars.
    /// </summary>
    /// <returns>True if elevated/root; otherwise false.</returns>
    bool CanWriteMachineScope();
}

/// <summary>
/// Provides OS-specific paths and metadata for Antigravity configuration.
/// </summary>
public interface IPlatformProvider
{
    /// <summary>
    /// Gets the OS name string.
    /// </summary>
    string OsName { get; }

    /// <summary>
    /// Gets the root Antigravity directory (e.g., ~/.gemini/antigravity).
    /// </summary>
    string AntigravityDirectory { get; }

    /// <summary>
    /// Gets the root Gemini config directory (e.g., ~/.gemini/config).
    /// </summary>
    string ConfigDirectory { get; }

    /// <summary>
    /// Gets the directory where pre-import backup snapshots are stored.
    /// </summary>
    string BackupDirectory { get; }
}
