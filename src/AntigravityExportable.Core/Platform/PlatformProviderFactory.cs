using System.Collections;
using System.Runtime.InteropServices;
using System.Security.Principal;
using AntigravityExportable.Core.Abstractions;
using AntigravityExportable.Core.Models;

namespace AntigravityExportable.Core.Platform;

/// <summary>
/// Default <see cref="IPlatformProvider"/> for Windows and Linux.
/// </summary>
public sealed class DefaultPlatformProvider : IPlatformProvider
{
    #region Properties

    /// <inheritdoc />
    public string OsName => RuntimeInformation.OSDescription;

    /// <inheritdoc />
    public string AntigravityDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        ".gemini",
        "antigravity");

    /// <inheritdoc />
    public string ConfigDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        ".gemini",
        "config");

    /// <inheritdoc />
    public string BackupDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        ".gemini",
        "antigravity-backups");

    #endregion
}

/// <summary>
/// Default <see cref="IEnvironmentStore"/> for Windows and Linux.
/// </summary>
public sealed class DefaultEnvironmentStore : IEnvironmentStore
{
    #region Public Methods

    /// <inheritdoc />
    public IDictionary<string, string> GetVariables(
        EnvironmentVariableScope scope)
    {
        EnvironmentVariableTarget target =
            scope == EnvironmentVariableScope.Machine
                ? EnvironmentVariableTarget.Machine
                : EnvironmentVariableTarget.User;

        Dictionary<string, string> result = new(
            StringComparer.OrdinalIgnoreCase);

        IDictionary raw = Environment.GetEnvironmentVariables(target);
        foreach (DictionaryEntry entry in raw)
        {
            if (entry.Key is string key && entry.Value is string value)
            {
                result[key] = value;
            }
        }

        return result;
    }

    /// <inheritdoc />
    public void SetVariable(
        string name,
        string value,
        EnvironmentVariableScope scope)
    {
        EnvironmentVariableTarget target =
            scope == EnvironmentVariableScope.Machine
                ? EnvironmentVariableTarget.Machine
                : EnvironmentVariableTarget.User;

        Environment.SetEnvironmentVariable(name, value, target);
    }

    /// <inheritdoc />
    public bool CanWriteMachineScope()
    {
        if (OperatingSystem.IsWindows())
        {
            using WindowsIdentity identity = WindowsIdentity.GetCurrent();
            WindowsPrincipal principal = new(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }

        return string.Equals(
            Environment.UserName,
            "root",
            StringComparison.Ordinal);
    }

    #endregion
}
