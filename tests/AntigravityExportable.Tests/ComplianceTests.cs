using System.Text.RegularExpressions;

namespace AntigravityExportable.Tests;

/// <summary>
/// Repository compliance tests enforcing code style and documentation rules.
/// </summary>
public sealed class ComplianceTests
{
    #region Tests

    /// <summary>
    /// Verifies all C# source files respect the 80-character line limit.
    /// </summary>
    [Fact]
    public void SourceFiles_Respect80CharacterLineLimit()
    {
        string root = FindRepoRoot();
        IEnumerable<string> files = EnumerateSourceFiles(root);
        List<string> violations = new();

        foreach (string file in files)
        {
            string[] lines = File.ReadAllLines(file);
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Length > 80)
                {
                    violations.Add($"{file}:{i + 1} ({lines[i].Length})");
                }
            }
        }

        Assert.Empty(violations);
    }

    /// <summary>
    /// Verifies all C# source files avoid implicit <c>var</c> declarations.
    /// </summary>
    [Fact]
    public void SourceFiles_DoNotUseVarKeyword()
    {
        string root = FindRepoRoot();
        IEnumerable<string> files = EnumerateSourceFiles(root);
        Regex varPattern = new(@"\bvar\s+[A-Za-z_]", RegexOptions.Compiled);
        List<string> violations = new();

        foreach (string file in files)
        {
            string[] lines = File.ReadAllLines(file);
            for (int i = 0; i < lines.Length; i++)
            {
                string trimmed = lines[i].TrimStart();
                if (trimmed.StartsWith("//", StringComparison.Ordinal))
                {
                    continue;
                }

                if (varPattern.IsMatch(lines[i]))
                {
                    violations.Add($"{file}:{i + 1}");
                }
            }
        }

        Assert.Empty(violations);
    }

    /// <summary>
    /// Verifies a README.md exists at the root and in every project folder.
    /// </summary>
    [Fact]
    public void Projects_ContainReadmeFiles()
    {
        string root = FindRepoRoot();
        Assert.True(File.Exists(Path.Combine(root, "README.md")));

        IEnumerable<string> csprojs = Directory.EnumerateFiles(
            root,
            "*.csproj",
            SearchOption.AllDirectories);

        foreach (string csproj in csprojs)
        {
            string? dir = Path.GetDirectoryName(csproj);
            Assert.NotNull(dir);
            Assert.True(
                File.Exists(Path.Combine(dir, "README.md")),
                $"Missing README.md in {dir}");
        }
    }

    #endregion

    #region Private Methods

    private static string FindRepoRoot()
    {
        string? current = AppContext.BaseDirectory;
        while (!string.IsNullOrEmpty(current))
        {
            if (File.Exists(
                Path.Combine(current, "AntigravityExportable.slnx")))
            {
                return current;
            }

            current = Directory.GetParent(current)?.FullName;
        }

        throw new InvalidOperationException("Repository root not found.");
    }

    private static IEnumerable<string> EnumerateSourceFiles(string root)
    {
        char sep = Path.DirectorySeparatorChar;
        return Directory
            .EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)
            .Where(f =>
                !f.Contains($"{sep}obj{sep}")
                && !f.Contains($"{sep}bin{sep}"));
    }

    #endregion
}
