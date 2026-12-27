using AntigravityExportable.Core.Models;
using AntigravityExportable.Core.Platform;
using AntigravityExportable.Core.Services;

namespace AntigravityExportable.Cli;

/// <summary>
/// Entry point for the Antigravity Exportable CLI.
/// </summary>
public static class Program
{
    #region Public Methods

    /// <summary>
    /// Application entry point.
    /// </summary>
    /// <param name="args">Command-line arguments.</param>
    /// <returns>Exit code (0 for success, non-zero for failure).</returns>
    public static int Main(string[] args)
    {
        PhysicalFileSystem fileSystem = new();
        DefaultEnvironmentStore envStore = new();
        DefaultPlatformProvider platform = new();
        ExportImportService service = new(fileSystem, envStore, platform);

        if (args.Length == 0)
        {
            return RunExport(service, fileSystem, Array.Empty<string>());
        }

        string command = args[0].ToLowerInvariant();
        string[] rest = args.Skip(1).ToArray();

        if (command is "--help" or "-h" or "help")
        {
            PrintUsage();
            return 0;
        }

        if (command == "export")
        {
            return RunExport(service, fileSystem, rest);
        }

        if (command == "import")
        {
            return RunImport(service, fileSystem, rest);
        }

        if (command == "rollback")
        {
            return RunRollback(service);
        }

        if (command.StartsWith('-'))
        {
            return RunExport(service, fileSystem, args);
        }

        Console.Error.WriteLine($"Unknown command: {args[0]}");
        PrintUsage();
        return 1;
    }

    #endregion

    #region Private Methods

    private static int RunExport(
        ExportImportService service,
        PhysicalFileSystem fileSystem,
        string[] args)
    {
        bool redact = args.Contains("--redact");
        bool encrypt = args.Contains("--encrypt");
        string? passphrase = GetArgValue(args, "--passphrase");
        string? outputPath = GetArgValue(args, "--output");

        if (encrypt && string.IsNullOrEmpty(passphrase))
        {
            Console.Error.WriteLine(
                "--passphrase is required when --encrypt is specified.");
            return 1;
        }

        ExportBundle bundle = service.CreateExportBundle(redact);
        string json = service.SerializeBundle(
            bundle,
            encrypt ? passphrase : null);

        string stamp = DateTimeOffset.UtcNow.ToString("yyyyMMdd-HHmmss");
        string target = outputPath ?? $"antigravity-export-{stamp}.json";
        fileSystem.WriteAllText(target, json);

        Console.WriteLine($"Exported {bundle.Files.Count} files and "
            + $"{bundle.EnvironmentVariables.Count} variables to {target}");
        return 0;
    }

    private static int RunImport(
        ExportImportService service,
        PhysicalFileSystem fileSystem,
        string[] args)
    {
        if (args.Length == 0 || args[0].StartsWith('-'))
        {
            Console.Error.WriteLine("Import requires a bundle file path.");
            return 1;
        }

        string filePath = args[0];
        if (!fileSystem.FileExists(filePath))
        {
            Console.Error.WriteLine($"File not found: {filePath}");
            return 1;
        }

        string? passphrase = GetArgValue(args, "--passphrase");
        string scope = GetArgValue(args, "--scope") ?? "all";

        ImportOptions options = new()
        {
            DryRun = args.Contains("--dry-run"),
            Merge = args.Contains("--merge"),
            Backup = !args.Contains("--no-backup"),
            IncludeMachineScope = !string.Equals(
                scope,
                "user",
                StringComparison.OrdinalIgnoreCase)
        };

        string json = fileSystem.ReadAllText(filePath);
        ExportBundle bundle = service.DeserializeBundle(json, passphrase);
        ImportResult result = service.ImportBundle(bundle, options);

        Console.WriteLine(
            $"Processed {result.FilesProcessed.Count} files and "
            + $"{result.VariablesProcessed.Count} variables.");
        return 0;
    }

    private static int RunRollback(ExportImportService service)
    {
        ImportResult result = service.RollbackLatest();
        Console.WriteLine(
            $"Rolled back {result.FilesProcessed.Count} files and "
            + $"{result.VariablesProcessed.Count} variables.");
        return 0;
    }

    private static string? GetArgValue(string[] args, string flag)
    {
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (string.Equals(args[i], flag, StringComparison.Ordinal))
            {
                return args[i + 1];
            }
        }

        return null;
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Usage: antigravity-exportable [command] [options]");
        Console.WriteLine("Commands:");
        Console.WriteLine("  export    Export settings and variables");
        Console.WriteLine("  import    Import a bundle file");
        Console.WriteLine("  rollback  Restore the latest backup");
    }

    #endregion
}
