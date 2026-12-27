namespace AntigravityExportable.Core.Services;

/// <summary>
/// Filters environment variables to those relevant to Antigravity and
/// device-wide network/proxy configuration.
/// </summary>
public static class EnvironmentVariableFilter
{
    #region Fields

    private static readonly string[] AllowedPrefixes =
    {
        "ANTIGRAVITY_",
        "GEMINI_",
        "AGY_"
    };

    private static readonly HashSet<string> AllowedExactNames = new(
        StringComparer.OrdinalIgnoreCase)
    {
        "HTTP_PROXY",
        "HTTPS_PROXY",
        "NO_PROXY",
        "ALL_PROXY",
        "SSL_CERT_FILE",
        "NODE_EXTRA_CA_CERTS"
    };

    #endregion

    #region Public Methods

    /// <summary>
    /// Determines whether an environment variable name should be captured.
    /// </summary>
    /// <param name="name">The environment variable name.</param>
    /// <returns>
    /// True if the variable matches the allowlist; else false.
    /// </returns>
    public static bool IsIncluded(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        if (AllowedExactNames.Contains(name))
        {
            return true;
        }

        foreach (string prefix in AllowedPrefixes)
        {
            if (name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    #endregion
}
