using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using AntigravityExportable.Core.Models;

namespace AntigravityExportable.Core.Services;

/// <summary>
/// Provides passphrase-based AES-GCM encryption and decryption for bundles.
/// </summary>
public static class CryptoService
{
    #region Constants

    private const int SaltSize = 16;
    private const int NonceSize = 12;
    private const int TagSize = 16;
    private const int KeySize = 32;
    private const int Iterations = 100_000;

    #endregion

    #region Public Methods

    /// <summary>
    /// Encrypts a JSON payload using AES-256-GCM and PBKDF2-SHA256.
    /// </summary>
    /// <param name="plaintextJson">The plaintext JSON string.</param>
    /// <param name="passphrase">The encryption passphrase.</param>
    /// <returns>An <see cref="EncryptedEnvelope"/>.</returns>
    public static EncryptedEnvelope Encrypt(
        string plaintextJson,
        string passphrase)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] nonce = RandomNumberGenerator.GetBytes(NonceSize);
        byte[] key = DeriveKey(passphrase, salt);
        byte[] plaintext = Encoding.UTF8.GetBytes(plaintextJson);
        byte[] ciphertext = new byte[plaintext.Length];
        byte[] tag = new byte[TagSize];

        using (AesGcm aes = new(key, TagSize))
        {
            aes.Encrypt(nonce, plaintext, ciphertext, tag);
        }

        return new()
        {
            Salt = Convert.ToBase64String(salt),
            Nonce = Convert.ToBase64String(nonce),
            Tag = Convert.ToBase64String(tag),
            Ciphertext = Convert.ToBase64String(ciphertext)
        };
    }

    /// <summary>
    /// Decrypts an <see cref="EncryptedEnvelope"/> back to plaintext JSON.
    /// </summary>
    /// <param name="envelope">The encrypted envelope.</param>
    /// <param name="passphrase">The decryption passphrase.</param>
    /// <returns>The decrypted JSON string.</returns>
    public static string Decrypt(
        EncryptedEnvelope envelope,
        string passphrase)
    {
        byte[] salt = Convert.FromBase64String(envelope.Salt);
        byte[] nonce = Convert.FromBase64String(envelope.Nonce);
        byte[] tag = Convert.FromBase64String(envelope.Tag);
        byte[] ciphertext = Convert.FromBase64String(envelope.Ciphertext);
        byte[] key = DeriveKey(passphrase, salt);
        byte[] plaintext = new byte[ciphertext.Length];

        using (AesGcm aes = new(key, TagSize))
        {
            aes.Decrypt(nonce, ciphertext, tag, plaintext);
        }

        return Encoding.UTF8.GetString(plaintext);
    }

    /// <summary>
    /// Checks whether a JSON string represents an encrypted envelope.
    /// </summary>
    /// <param name="json">The JSON string.</param>
    /// <returns>True if encrypted; otherwise false.</returns>
    public static bool IsEncryptedEnvelope(string json)
    {
        using JsonDocument doc = JsonDocument.Parse(json);
        if (doc.RootElement.TryGetProperty(
            "encrypted",
            out JsonElement prop)
            && prop.ValueKind == JsonValueKind.True)
        {
            return true;
        }

        return doc.RootElement.TryGetProperty(
            "Encrypted",
            out JsonElement pascalProp)
            && pascalProp.ValueKind == JsonValueKind.True;
    }

    #endregion

    #region Private Methods

    private static byte[] DeriveKey(string passphrase, byte[] salt)
    {
        return Rfc2898DeriveBytes.Pbkdf2(
            passphrase,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            KeySize);
    }

    #endregion
}
