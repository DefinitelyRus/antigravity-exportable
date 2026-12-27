using AntigravityExportable.Core.Abstractions;
using AntigravityExportable.Core.Models;
using AntigravityExportable.Core.Services;

namespace AntigravityExportable.Tests;

/// <summary>
/// Integration tests for export, import, and rollback round-trips.
/// </summary>
public sealed class IntegrationTests
{
    #region Tests

    /// <summary>
    /// Verifies full export, import with merge/backup, and rollback.
    /// </summary>
    [Fact]
    public void ExportImportRollback_RoundTripsSuccessfully()
    {
        InMemoryFileSystem fs = new();
        InMemoryEnvironmentStore env = new();
        TestPlatformProvider platform = new();

        string settingsPath = Path.Combine(
            platform.AntigravityDirectory,
            "settings.json");

        fs.WriteAllText(settingsPath, "{\"theme\":\"dark\"}");
        env.SetVariable(
            "ANTIGRAVITY_MODE",
            "portable",
            EnvironmentVariableScope.User);

        ExportImportService service = new(fs, env, platform);
        ExportBundle bundle = service.CreateExportBundle();

        Assert.Single(bundle.Files);
        Assert.Single(bundle.EnvironmentVariables);

        fs.WriteAllText(settingsPath, "{\"theme\":\"light\",\"local\":1}");

        ImportOptions mergeOptions = new()
        {
            DryRun = false,
            Merge = true,
            Backup = true,
            IncludeMachineScope = false
        };

        ImportResult importResult = service.ImportBundle(bundle, mergeOptions);
        Assert.NotNull(importResult.BackupPath);
        Assert.Contains("\"local\": 1", fs.ReadAllText(settingsPath));

        service.RollbackLatest();
        Assert.Contains("\"theme\":\"light\"", fs.ReadAllText(settingsPath));
    }

    #endregion

    #region Test Doubles

    private sealed class TestPlatformProvider : IPlatformProvider
    {
        public string OsName => "TestOS";
        public string AntigravityDirectory => "/test/antigravity";
        public string ConfigDirectory => "/test/config";
        public string BackupDirectory => "/test/backups";
    }

    private sealed class InMemoryFileSystem : IFileSystem
    {
        private readonly Dictionary<string, string> _files = new(
            StringComparer.OrdinalIgnoreCase);

        public bool FileExists(string path) => _files.ContainsKey(path);

        public bool DirectoryExists(string path) => true;

        public void CreateDirectory(string path)
        {
        }

        public IEnumerable<string> EnumerateFiles(string path)
        {
            string norm = path.Replace('\\', '/').TrimEnd('/');
            return _files.Keys.Where(k =>
                k.Replace('\\', '/').StartsWith(
                    norm + "/",
                    StringComparison.OrdinalIgnoreCase));
        }

        public string ReadAllText(string path) => _files[path];

        public void WriteAllText(string path, string content)
        {
            _files[path] = content;
        }

        public byte[] ReadAllBytes(string path) =>
            System.Text.Encoding.UTF8.GetBytes(_files[path]);

        public void WriteAllBytes(string path, byte[] bytes)
        {
            _files[path] = System.Text.Encoding.UTF8.GetString(bytes);
        }
    }

    private sealed class InMemoryEnvironmentStore : IEnvironmentStore
    {
        private readonly Dictionary<string, string> _user = new();
        private readonly Dictionary<string, string> _machine = new();

        public IDictionary<string, string> GetVariables(
            EnvironmentVariableScope scope)
        {
            return scope == EnvironmentVariableScope.Machine
                ? _machine
                : _user;
        }

        public void SetVariable(
            string name,
            string value,
            EnvironmentVariableScope scope)
        {
            Dictionary<string, string> target =
                scope == EnvironmentVariableScope.Machine
                    ? _machine
                    : _user;
            target[name] = value;
        }

        public bool CanWriteMachineScope() => false;
    }

    #endregion
}
