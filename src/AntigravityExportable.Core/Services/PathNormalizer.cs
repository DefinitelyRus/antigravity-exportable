namespace AntigravityExportable.Core.Services;

/// <summary>
/// Normalizes file paths between Windows and Linux and evaluates
/// <c>.portableignore</c> rules.
/// </summary>
public static class PathNormalizer
{
    #region Fields

    private static readonly string[] DefaultExcludedPrefixes =
    {
        "antigravity/brain/",
        "antigravity/logs/",
        "antigravity/crashes/",
        "antigravity/cache/",
        "antigravity/conversations/",
        "antigravity/.system_generated/"
    };

    #endregion

    #region Public Methods

    /// <summary>
    /// Converts a platform-specific relative path to forward-slash format.
    /// </summary>
    /// <param name="relativePath">The relative path.</param>
    /// <returns>The normalized forward-slash path.</returns>
    public static string ToPortablePath(string relativePath)
    {
        string normalized = relativePath.Replace('\\', '/').TrimStart('/');
        return normalized;
    }

    /// <summary>
    /// Converts a portable forward-slash path to a local OS path.
    /// </summary>
    /// <param name="portablePath">The portable forward-slash path.</param>
    /// <returns>The OS-native relative path.</returns>
    public static string ToNativePath(string portablePath)
    {
        string cleaned = portablePath.TrimStart('/');
        return cleaned.Replace('/', Path.DirectorySeparatorChar);
    }

    /// <summary>
    /// Determines whether a portable path should be excluded from export.
    /// </summary>
    /// <param name="portablePath">The normalized forward-slash path.</param>
    /// <param name="ignorePatterns">
    /// Optional <c>.portableignore</c> lines.
    /// </param>
    /// <returns>True if excluded; otherwise false.</returns>
    public static bool IsExcluded(
        string portablePath,
        IEnumerable<string>? ignorePatterns = null)
    {
        string normalized = ToPortablePath(portablePath);

        foreach (string prefix in DefaultExcludedPrefixes)
        {
            if (normalized.StartsWith(
                prefix,
                StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        if (ignorePatterns is null)
        {
            return false;
        }

        foreach (string rawPattern in ignorePatterns)
        {
            string pattern = rawPattern.Trim();

            if (string.IsNullOrEmpty(pattern) || pattern.StartsWith('#'))
            {
                continue;
            }

            string cleanPattern = ToPortablePath(pattern);

            if (cleanPattern.EndsWith('/')
                && normalized.StartsWith(
                    cleanPattern,
                    StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (cleanPattern.StartsWith("*.", StringComparison.Ordinal))
            {
                string ext = cleanPattern.Substring(1);
                if (normalized.EndsWith(
                    ext,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            if (string.Equals(
                normalized,
                cleanPattern,
                StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    #endregion
}
