using System.Text.RegularExpressions;

namespace AntigravityExportable.Core.Services;

/// <summary>
/// Redacts detected API keys, tokens, and secrets from exported content.
/// </summary>
public static partial class SecretRedactor
{
    #region Constants

    /// <summary>
    /// Placeholder string used for redacted secrets.
    /// </summary>
    public const string RedactedPlaceholder = "<REDACTED>";

    #endregion

    #region Public Methods

    /// <summary>
    /// Redacts known secret patterns from the provided text.
    /// </summary>
    /// <param name="input">The input text.</param>
    /// <returns>The text with secrets replaced by placeholders.</returns>
    public static string RedactText(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        string result = ApiKeyPattern().Replace(input, RedactedPlaceholder);
        result = BearerPattern().Replace(
            result,
            $"Bearer {RedactedPlaceholder}");
        result = JsonSecretPattern().Replace(
            result,
            $"$1\"{RedactedPlaceholder}\"");
        return result;
    }

    #endregion

    #region Regex Patterns

    [GeneratedRegex(
        @"\b(AIza[0-9A-Za-z\-_]{20,}|sk-[0-9A-Za-z]{20,}"
        + @"|ghp_[0-9A-Za-z]{20,})\b",
        RegexOptions.Compiled)]
    private static partial Regex ApiKeyPattern();

    [GeneratedRegex(
        @"Bearer\s+[0-9A-Za-z\-_\.]{16,}",
        RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex BearerPattern();

    [GeneratedRegex(
        @"(""(?:apiKey|api_key|token|secret|password)""\s*:\s*)""[^""]+""",
        RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex JsonSecretPattern();

    #endregion
}
