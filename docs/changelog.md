# Changelog

A chronological record of all changes, updates, and additions made to this project.

## Guidelines

- The logs must be sorted reverse-chronologically (nearest-first).
- Descriptions and changes must be written in plain English (minimize techno-jargon).
- Don't be too concise but don't be too verbose either.
- Changelogs are not always 1:1 with Git changes.
- Use the format template.

## Format Template

```markdown
### 12/31/2099

An optional short description of the changes made on this day should be written in place of this text. It should be no more than 1-3 sentences long. The description may be skipped if the changes are minimal and self-explanatory.

Changes:

- <Change 1>
- <Change 2>
- [...]
```

## Logs

### 12/27/2026

Initial setup and implementation of the `antigravity-exportable` CLI tool for exporting, importing, and rolling back Antigravity settings and environment variables.

Changes:

- Created the .NET 10 solution, `Directory.Build.props`, publish profiles, and project READMEs.
- Implemented core models, abstractions, platform providers, AES-GCM encryption, secret redaction, JSON deep-merging, and export/import/rollback services.
- Added the CLI entry point supporting `export`, `import`, and `rollback` commands.
- Added unit, integration, and repository compliance tests.
- Expanded `README.md` with prerequisites, usage examples, and disclaimers.
- Excluded `antigravity/crashes/` by default and handled locked files during export.
