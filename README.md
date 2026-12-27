# Antigravity Exportable

Cross-platform CLI tool to export, import, and roll back local Antigravity settings and device-wide network/environment variables between Windows and Linux.

## Prerequisites

- **Runtime / Build**: [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (required to build or run from source; self-contained single-file binaries require no runtime).
- **OS**: Windows (`win-x64`) or Linux (`linux-x64`).
- **Permissions**: Standard user permissions for user-scope settings and variables. Administrator (Windows) or `root` (Linux) privileges are required only when importing machine/system-scope environment variables.

## What Gets Exported

- **Local Antigravity & Gemini Config**:
  - Windows: `%USERPROFILE%\.gemini\antigravity\` and `%USERPROFILE%\.gemini\config\`
  - Linux: `~/.gemini/antigravity/` and `~/.gemini/config/`
  - Excludes transient data (`brain/`, `logs/`, `cache/`, `conversations/`, `.system_generated/`) and any patterns listed in `.portableignore`.
- **Environment Variables**:
  - Variables matching `ANTIGRAVITY_*`, `GEMINI_*`, `AGY_*`, `HTTP_PROXY`, `HTTPS_PROXY`, `NO_PROXY`, `ALL_PROXY`, `SSL_CERT_FILE`, and `NODE_EXTRA_CA_CERTS`.

## How to Use

Run via `dotnet run --project src/AntigravityExportable.Cli -- <command>` or using the published `antigravity-exportable` executable.

### Export

```bash
# One-click export to antigravity-export-YYYYMMDD-HHmmss.json
antigravity-exportable
antigravity-exportable export

# Redact detected API keys/tokens before exporting
antigravity-exportable export --redact

# Encrypt the bundle with AES-256-GCM
antigravity-exportable export --encrypt --passphrase "your-passphrase"

# Specify a custom output file
antigravity-exportable export --output my-bundle.json
```

### Import

```bash
# Import a bundle (creates a pre-import backup by default)
antigravity-exportable import my-bundle.json

# Preview changes without modifying files or environment variables
antigravity-exportable import my-bundle.json --dry-run

# Deep-merge JSON configs (settings.json, mcp_config.json) instead of overwriting
antigravity-exportable import my-bundle.json --merge

# Skip machine-scope variables (useful when running without admin/root)
antigravity-exportable import my-bundle.json --scope user

# Import an encrypted bundle
antigravity-exportable import my-bundle.json --passphrase "your-passphrase"

# Skip creating a pre-import backup
antigravity-exportable import my-bundle.json --no-backup
```

### Rollback

```bash
# Restore the latest pre-import backup snapshot
antigravity-exportable rollback
```

## Disclaimers & Notices

- **Secrets & Encryption**: Exported bundles may contain sensitive API keys, tokens, or proxy credentials. Always use `--redact` or `--encrypt --passphrase` before storing or sharing bundles.
- **Machine-Scope Variables**: Importing machine/system-scope variables without elevated privileges will skip those variables and report them in the output. Use `--scope user` to suppress this intentionally.
- **Backups**: Pre-import backups are enabled by default and stored in `~/.gemini/antigravity-backups/` (or `%USERPROFILE%\.gemini\antigravity-backups\`). Rolling back restores the most recent snapshot.
- **Cross-OS Compatibility**: File paths are normalized to forward slashes on export and mapped to the target OS on import.

## Build, Test & Publish

```bash
dotnet build
dotnet test

# Publish self-contained single-file binaries
dotnet publish src/AntigravityExportable.Cli -p:PublishProfile=win-x64
dotnet publish src/AntigravityExportable.Cli -p:PublishProfile=linux-x64
```

## Projects

- `src/AntigravityExportable.Core/` — Models, abstractions, platform providers, encryption, JSON merging, and export/import/rollback services.
- `src/AntigravityExportable.Cli/` — CLI entry point and command handling.
- `tests/AntigravityExportable.Tests/` — Unit, integration, and repository compliance tests.
