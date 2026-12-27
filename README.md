# Antigravity Exportable

Cross-platform CLI tool to export, import, and roll back local Antigravity settings and device-wide network/environment variables between Windows and Linux.

## Projects

- `src/AntigravityExportable.Core/` — Models, abstractions, platform providers, encryption, JSON merging, and export/import/rollback services.
- `src/AntigravityExportable.Cli/` — CLI entry point and command handling.
- `tests/AntigravityExportable.Tests/` — Unit, integration, and repository compliance tests.

## Quick Start

```bash
dotnet build
dotnet test
```
