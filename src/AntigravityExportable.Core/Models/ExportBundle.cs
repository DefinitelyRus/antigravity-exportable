namespace AntigravityExportable.Core.Models;

/// <summary>
/// Represents the scope of an environment variable.
/// </summary>
public enum EnvironmentVariableScope
{
    /// <summary>
    /// User-level environment variable.
    /// </summary>
    User,

    /// <summary>
    /// Machine or system-level environment variable.
    /// </summary>
    Machine
}

/// <summary>
/// Represents a single exported configuration file.
/// </summary>
public sealed class ExportedFile
{
    #region Properties

    /// <summary>
    /// Gets or sets the normalized forward-slash relative path.
    /// </summary>
    public string RelativePath { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the content encoding (e.g., "utf-8" or "base64").
    /// </summary>
    public string Encoding { get; set; } = "utf-8";

    /// <summary>
    /// Gets or sets the file content.
    /// </summary>
    public string Content { get; set; } = string.Empty;

    #endregion
}

/// <summary>
/// Represents a single exported environment variable.
/// </summary>
public sealed class ExportedEnvironmentVariable
{
    #region Properties

    /// <summary>
    /// Gets or sets the variable name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the variable value.
    /// </summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the variable scope.
    /// </summary>
    public EnvironmentVariableScope Scope { get; set; }

    #endregion
}

/// <summary>
/// Represents the top-level portable Antigravity export bundle.
/// </summary>
public sealed class ExportBundle
{
    #region Properties

    /// <summary>
    /// Gets or sets the schema version.
    /// </summary>
    public string SchemaVersion { get; set; } = "1.0";

    /// <summary>
    /// Gets or sets the UTC timestamp when the bundle was exported.
    /// </summary>
    public DateTimeOffset ExportedAt { get; set; } = DateTimeOffset.UtcNow;

    /// <summary>
    /// Gets or sets the source operating system description.
    /// </summary>
    public string SourceOs { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the source machine name.
    /// </summary>
    public string MachineName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the list of exported files.
    /// </summary>
    public List<ExportedFile> Files { get; set; } = new();

    /// <summary>
    /// Gets or sets the list of exported environment variables.
    /// </summary>
    public List<ExportedEnvironmentVariable> EnvironmentVariables
    {
        get;
        set;
    } = new();

    #endregion
}

/// <summary>
/// Represents an AES-GCM encrypted export envelope.
/// </summary>
public sealed class EncryptedEnvelope
{
    #region Properties

    /// <summary>
    /// Gets or sets the schema version.
    /// </summary>
    public string SchemaVersion { get; set; } = "1.0";

    /// <summary>
    /// Gets or sets a value indicating whether the payload is encrypted.
    /// </summary>
    public bool Encrypted { get; set; } = true;

    /// <summary>
    /// Gets or sets the base64-encoded PBKDF2 salt.
    /// </summary>
    public string Salt { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the base64-encoded AES-GCM nonce.
    /// </summary>
    public string Nonce { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the base64-encoded authentication tag.
    /// </summary>
    public string Tag { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the base64-encoded ciphertext.
    /// </summary>
    public string Ciphertext { get; set; } = string.Empty;

    #endregion
}

/// <summary>
/// Options controlling import behavior.
/// </summary>
public sealed class ImportOptions
{
    #region Properties

    /// <summary>
    /// Gets or sets a value indicating whether to preview without writing.
    /// </summary>
    public bool DryRun { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to deep-merge JSON files.
    /// </summary>
    public bool Merge { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether to save a pre-import backup.
    /// </summary>
    public bool Backup { get; set; } = true;

    /// <summary>
    /// Gets or sets whether to include machine/system-scope variables.
    /// </summary>
    public bool IncludeMachineScope { get; set; } = true;

    #endregion
}

/// <summary>
/// Result of an import or dry-run operation.
/// </summary>
public sealed class ImportResult
{
    #region Properties

    /// <summary>
    /// Gets or sets the list of file paths written or planned.
    /// </summary>
    public List<string> FilesProcessed { get; set; } = new();

    /// <summary>
    /// Gets or sets the list of environment variables updated or planned.
    /// </summary>
    public List<string> VariablesProcessed { get; set; } = new();

    /// <summary>
    /// Gets or sets the list of skipped items with reasons.
    /// </summary>
    public List<string> Skipped { get; set; } = new();

    /// <summary>
    /// Gets or sets the backup file path if a backup was created.
    /// </summary>
    public string? BackupPath { get; set; }

    #endregion
}
