using AntigravityExportable.Core.Models;
using AntigravityExportable.Core.Services;

namespace AntigravityExportable.Tests;

/// <summary>
/// Unit tests for core helper services.
/// </summary>
public sealed class CoreServiceTests
{
    #region PathNormalizer Tests

    /// <summary>
    /// Verifies Windows backslashes normalize to forward slashes.
    /// </summary>
    [Fact]
    public void ToPortablePath_NormalizesBackslashes()
    {
        string result = PathNormalizer.ToPortablePath(
            @"antigravity\skills\test\SKILL.md");

        Assert.Equal("antigravity/skills/test/SKILL.md", result);
    }

    /// <summary>
    /// Verifies default excluded paths and .portableignore patterns.
    /// </summary>
    [Fact]
    public void IsExcluded_RespectsDefaultsAndIgnorePatterns()
    {
        string[] patterns = { "*.tmp", "antigravity/custom/" };

        Assert.True(PathNormalizer.IsExcluded("antigravity/logs/app.log"));
        Assert.True(PathNormalizer.IsExcluded("antigravity/a.tmp", patterns));
        Assert.True(PathNormalizer.IsExcluded(
            "antigravity/custom/file.txt",
            patterns));
        Assert.False(PathNormalizer.IsExcluded(
            "antigravity/settings.json",
            patterns));
    }

    #endregion

    #region CryptoService Tests

    /// <summary>
    /// Verifies AES-GCM encryption and decryption round-trip.
    /// </summary>
    [Fact]
    public void EncryptDecrypt_RoundTripsPlaintext()
    {
        string original = "{\"hello\":\"world\"}";
        EncryptedEnvelope envelope = CryptoService.Encrypt(
            original,
            "secret-pass");
        string decrypted = CryptoService.Decrypt(envelope, "secret-pass");

        Assert.Equal(original, decrypted);
    }

    #endregion

    #region SecretRedactor Tests

    /// <summary>
    /// Verifies API keys and JSON secrets are redacted.
    /// </summary>
    [Fact]
    public void RedactText_ReplacesApiKeysAndJsonSecrets()
    {
        string input = "{\"apiKey\": \"sk-123456789012345678901234\"}";
        string redacted = SecretRedactor.RedactText(input);

        Assert.DoesNotContain("sk-123456789012345678901234", redacted);
        Assert.Contains(SecretRedactor.RedactedPlaceholder, redacted);
    }

    #endregion

    #region JsonMergeService Tests

    /// <summary>
    /// Verifies deep-merge preserves existing keys not in incoming JSON.
    /// </summary>
    [Fact]
    public void DeepMerge_PreservesTargetKeys()
    {
        string existing = "{\"a\": 1, \"nested\": {\"keep\": true}}";
        string incoming = "{\"b\": 2, \"nested\": {\"added\": \"yes\"}}";

        string merged = JsonMergeService.DeepMerge(existing, incoming);

        Assert.Contains("\"a\": 1", merged);
        Assert.Contains("\"b\": 2", merged);
        Assert.Contains("\"keep\": true", merged);
        Assert.Contains("\"added\": \"yes\"", merged);
    }

    #endregion

    #region EnvironmentVariableFilter Tests

    /// <summary>
    /// Verifies variable filtering allows Antigravity and proxy prefixes.
    /// </summary>
    [Fact]
    public void IsIncluded_FiltersExpectedVariables()
    {
        Assert.True(EnvironmentVariableFilter.IsIncluded("ANTIGRAVITY_HOME"));
        Assert.True(EnvironmentVariableFilter.IsIncluded("HTTPS_PROXY"));
        Assert.False(EnvironmentVariableFilter.IsIncluded("PATH"));
    }

    #endregion
}
