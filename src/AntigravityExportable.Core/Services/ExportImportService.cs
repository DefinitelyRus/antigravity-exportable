using System.Text;
using System.Text.Json;
using AntigravityExportable.Core.Abstractions;
using AntigravityExportable.Core.Models;

namespace AntigravityExportable.Core.Services;

/// <summary>
/// Coordinates exporting, importing, and rolling back Antigravity settings.
/// </summary>
public sealed class ExportImportService
{
    #region Fields

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly IFileSystem _fileSystem;
    private readonly IEnvironmentStore _environmentStore;
    private readonly IPlatformProvider _platformProvider;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of <see cref="ExportImportService"/>.
    /// </summary>
    /// <param name="fileSystem">The file system abstraction.</param>
    /// <param name="environmentStore">The environment variable store.</param>
    /// <param name="platformProvider">The platform path provider.</param>
    public ExportImportService(
        IFileSystem fileSystem,
        IEnvironmentStore environmentStore,
        IPlatformProvider platformProvider)
    {
        _fileSystem = fileSystem;
        _environmentStore = environmentStore;
        _platformProvider = platformProvider;
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Creates an <see cref="ExportBundle"/> from local settings and env vars.
    /// </summary>
    /// <param name="redact">Whether to redact detected secrets.</param>
    /// <returns>The populated export bundle.</returns>
    public ExportBundle CreateExportBundle(bool redact = false)
    {
        ExportBundle bundle = new()
        {
            SourceOs = _platformProvider.OsName,
            MachineName = Environment.MachineName,
            ExportedAt = DateTimeOffset.UtcNow
        };

        string[]? ignorePatterns = LoadIgnorePatterns();

        CollectDirectory(
            _platformProvider.AntigravityDirectory,
            "antigravity",
            ignorePatterns,
            redact,
            bundle.Files);

        CollectDirectory(
            _platformProvider.ConfigDirectory,
            "config",
            ignorePatterns,
            redact,
            bundle.Files);

        CollectVariables(EnvironmentVariableScope.User, redact, bundle);
        CollectVariables(EnvironmentVariableScope.Machine, redact, bundle);

        return bundle;
    }

    /// <summary>
    /// Serializes an <see cref="ExportBundle"/> to JSON, optionally encrypted.
    /// </summary>
    /// <param name="bundle">The bundle to serialize.</param>
    /// <param name="passphrase">Optional passphrase for AES-GCM.</param>
    /// <returns>The serialized JSON string.</returns>
    public string SerializeBundle(
        ExportBundle bundle,
        string? passphrase = null)
    {
        string json = JsonSerializer.Serialize(bundle, JsonOptions);
        if (string.IsNullOrEmpty(passphrase))
        {
            return json;
        }

        EncryptedEnvelope envelope = CryptoService.Encrypt(json, passphrase);
        return JsonSerializer.Serialize(envelope, JsonOptions);
    }

    /// <summary>
    /// Deserializes a JSON string into an <see cref="ExportBundle"/>.
    /// </summary>
    /// <param name="json">The JSON string.</param>
    /// <param name="passphrase">Passphrase if the bundle is encrypted.</param>
    /// <returns>The deserialized <see cref="ExportBundle"/>.</returns>
    public ExportBundle DeserializeBundle(
        string json,
        string? passphrase = null)
    {
        string payload = json;
        if (CryptoService.IsEncryptedEnvelope(json))
        {
            if (string.IsNullOrEmpty(passphrase))
            {
                throw new InvalidOperationException(
                    "Bundle is encrypted. A passphrase is required.");
            }

            EncryptedEnvelope? envelope =
                JsonSerializer.Deserialize<EncryptedEnvelope>(
                    json,
                    JsonOptions);

            if (envelope is null)
            {
                throw new InvalidOperationException(
                    "Invalid encrypted envelope.");
            }

            payload = CryptoService.Decrypt(envelope, passphrase);
        }

        ExportBundle? bundle = JsonSerializer.Deserialize<ExportBundle>(
            payload,
            JsonOptions);

        if (bundle is null)
        {
            throw new InvalidOperationException("Invalid export bundle.");
        }

        return bundle;
    }

    /// <summary>
    /// Imports an <see cref="ExportBundle"/> onto the current machine.
    /// </summary>
    /// <param name="bundle">The bundle to import.</param>
    /// <param name="options">Import options.</param>
    /// <returns>The <see cref="ImportResult"/>.</returns>
    public ImportResult ImportBundle(
        ExportBundle bundle,
        ImportOptions options)
    {
        ImportResult result = new();

        if (!options.DryRun && options.Backup)
        {
            result.BackupPath = CreateBackupSnapshot();
        }

        foreach (ExportedFile file in bundle.Files)
        {
            string? targetPath = ResolveTargetPath(file.RelativePath);
            if (targetPath is null)
            {
                result.Skipped.Add($"Unknown root: {file.RelativePath}");
                continue;
            }

            result.FilesProcessed.Add(targetPath);

            if (options.DryRun)
            {
                continue;
            }

            WriteImportedFile(targetPath, file, options.Merge);
        }

        bool canWriteMachine = _environmentStore.CanWriteMachineScope();

        foreach (ExportedEnvironmentVariable variable in
            bundle.EnvironmentVariables)
        {
            if (variable.Scope == EnvironmentVariableScope.Machine
                && (!options.IncludeMachineScope || !canWriteMachine))
            {
                result.Skipped.Add(
                    $"Machine variable skipped: {variable.Name}");
                continue;
            }

            result.VariablesProcessed.Add(
                $"{variable.Scope}:{variable.Name}");

            if (!options.DryRun)
            {
                _environmentStore.SetVariable(
                    variable.Name,
                    variable.Value,
                    variable.Scope);
            }
        }

        return result;
    }

    /// <summary>
    /// Restores the latest pre-import backup snapshot.
    /// </summary>
    /// <returns>The <see cref="ImportResult"/> from restoring.</returns>
    public ImportResult RollbackLatest()
    {
        if (!_fileSystem.DirectoryExists(_platformProvider.BackupDirectory))
        {
            throw new InvalidOperationException("No backups found.");
        }

        string? latest = _fileSystem
            .EnumerateFiles(_platformProvider.BackupDirectory)
            .Where(f => f.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(f => f, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault();

        if (latest is null)
        {
            throw new InvalidOperationException("No backup snapshots found.");
        }

        string json = _fileSystem.ReadAllText(latest);
        ExportBundle bundle = DeserializeBundle(json);
        ImportOptions options = new()
        {
            DryRun = false,
            Merge = false,
            Backup = false,
            IncludeMachineScope = true
        };

        return ImportBundle(bundle, options);
    }

    #endregion

    #region Private Methods

    private string[]? LoadIgnorePatterns()
    {
        string ignorePath = Path.Combine(
            _platformProvider.AntigravityDirectory,
            ".portableignore");

        if (_fileSystem.FileExists(ignorePath))
        {
            return _fileSystem.ReadAllText(ignorePath).Split('\n');
        }

        return null;
    }

    private void CollectDirectory(
        string rootDir,
        string prefix,
        string[]? ignorePatterns,
        bool redact,
        List<ExportedFile> target)
    {
        if (!_fileSystem.DirectoryExists(rootDir))
        {
            return;
        }

        foreach (string fullPath in _fileSystem.EnumerateFiles(rootDir))
        {
            string rel = Path.GetRelativePath(rootDir, fullPath);
            string portable = PathNormalizer.ToPortablePath(
                $"{prefix}/{rel}");

            if (PathNormalizer.IsExcluded(portable, ignorePatterns))
            {
                continue;
            }

            string content;
            try
            {
                content = _fileSystem.ReadAllText(fullPath);
            }
            catch (IOException)
            {
                continue;
            }
            catch (UnauthorizedAccessException)
            {
                continue;
            }
            if (redact)
            {
                content = SecretRedactor.RedactText(content);
            }

            target.Add(new()
            {
                RelativePath = portable,
                Encoding = "utf-8",
                Content = content
            });
        }
    }

    private void CollectVariables(
        EnvironmentVariableScope scope,
        bool redact,
        ExportBundle bundle)
    {
        IDictionary<string, string> vars =
            _environmentStore.GetVariables(scope);

        foreach (KeyValuePair<string, string> kvp in vars)
        {
            if (!EnvironmentVariableFilter.IsIncluded(kvp.Key))
            {
                continue;
            }

            string value = redact
                ? SecretRedactor.RedactText(kvp.Value)
                : kvp.Value;

            bundle.EnvironmentVariables.Add(new()
            {
                Name = kvp.Key,
                Value = value,
                Scope = scope
            });
        }
    }

    private string CreateBackupSnapshot()
    {
        _fileSystem.CreateDirectory(_platformProvider.BackupDirectory);
        ExportBundle snapshot = CreateExportBundle(redact: false);
        string json = SerializeBundle(snapshot);
        string stamp = DateTimeOffset.UtcNow.ToString("yyyyMMdd-HHmmss");
        string path = Path.Combine(
            _platformProvider.BackupDirectory,
            $"backup-{stamp}.json");

        _fileSystem.WriteAllText(path, json);
        return path;
    }

    private string? ResolveTargetPath(string portablePath)
    {
        string normalized = PathNormalizer.ToPortablePath(portablePath);

        if (normalized.StartsWith(
            "antigravity/",
            StringComparison.OrdinalIgnoreCase))
        {
            string sub = normalized.Substring("antigravity/".Length);
            return Path.Combine(
                _platformProvider.AntigravityDirectory,
                PathNormalizer.ToNativePath(sub));
        }

        if (normalized.StartsWith(
            "config/",
            StringComparison.OrdinalIgnoreCase))
        {
            string sub = normalized.Substring("config/".Length);
            return Path.Combine(
                _platformProvider.ConfigDirectory,
                PathNormalizer.ToNativePath(sub));
        }

        return null;
    }

    private void WriteImportedFile(
        string targetPath,
        ExportedFile file,
        bool merge)
    {
        string content = file.Content;

        if (merge
            && targetPath.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
            && _fileSystem.FileExists(targetPath))
        {
            string existing = _fileSystem.ReadAllText(targetPath);
            content = JsonMergeService.DeepMerge(existing, content);
        }

        if (string.Equals(
            file.Encoding,
            "base64",
            StringComparison.OrdinalIgnoreCase))
        {
            byte[] bytes = Convert.FromBase64String(content);
            _fileSystem.WriteAllBytes(targetPath, bytes);
            return;
        }

        _fileSystem.WriteAllText(targetPath, content);
    }

    #endregion
}
