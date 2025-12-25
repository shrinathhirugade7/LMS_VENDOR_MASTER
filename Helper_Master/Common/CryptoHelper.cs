using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Helper_Master.Masters;
using Microsoft.Extensions.Configuration;

public class CryptoHelper
{
    private readonly byte[] _key;

    public CryptoHelper(IConfiguration configuration)
    {
        // Read Base64 AES key from configuration
        string base64Key = configuration["EncryptionSettings:AesKey"] ?? "";
        if (string.IsNullOrEmpty(base64Key))
            throw new InvalidOperationException(Messages.AESKeyNotConfigured);

        _key = Convert.FromBase64String(base64Key);

        if (_key.Length != 32) // AES-256 requires 32 bytes
            throw new InvalidOperationException(Messages.AESKeyLimit);
    }

    #region Single Value Encrypt/Decrypt

    public string EncryptSingle(string plainText)
    {
        if (string.IsNullOrEmpty(plainText)) return plainText;

        using var aes = Aes.Create();
        aes.Key = _key;
        aes.GenerateIV();
        var iv = aes.IV;

        var plainBytes = Encoding.UTF8.GetBytes(plainText);
        var encryptor = aes.CreateEncryptor(aes.Key, iv);
        var cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

        // Combine IV + CipherBytes
        var result = new byte[iv.Length + cipherBytes.Length];
        Buffer.BlockCopy(iv, 0, result, 0, iv.Length);
        Buffer.BlockCopy(cipherBytes, 0, result, iv.Length, cipherBytes.Length);

        return Convert.ToBase64String(result);
    }

    public string DecryptSingle(string cipherText)
    {
        if (string.IsNullOrEmpty(cipherText)) return cipherText;

        var fullCipher = Convert.FromBase64String(cipherText);

        using var aes = Aes.Create();
        aes.Key = _key;

        var iv = new byte[16];
        Buffer.BlockCopy(fullCipher, 0, iv, 0, iv.Length);

        var cipherBytes = new byte[fullCipher.Length - iv.Length];
        Buffer.BlockCopy(fullCipher, iv.Length, cipherBytes, 0, cipherBytes.Length);

        var decryptor = aes.CreateDecryptor(aes.Key, iv);
        var plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);

        return Encoding.UTF8.GetString(plainBytes);
    }

    #endregion

    #region Multiple Values Encrypt/Decrypt

    /// <summary>
    /// Encrypt multiple values at once.
    /// </summary>
    public Dictionary<string, string> EncryptMultiple(Dictionary<string, string> values)
    {
        if (values == null || values.Count == 0)
            return new Dictionary<string, string>();

        var encryptedValues = new Dictionary<string, string>(values.Count);
        foreach (var kvp in values)
        {
            encryptedValues[kvp.Key] = EncryptSingle(kvp.Value);
        }
        return encryptedValues;
    }

    /// <summary>
    /// Decrypt multiple values at once.
    /// </summary>
    public Dictionary<string, string> DecryptMultiple(Dictionary<string, string> values)
    {
        if (values == null || values.Count == 0)
            return new Dictionary<string, string>();

        var decryptedValues = new Dictionary<string, string>(values.Count);
        foreach (var kvp in values)
        {
            decryptedValues[kvp.Key] = DecryptSingle(kvp.Value);
        }
        return decryptedValues;
    }
    #endregion
}
public class CryptoRequest
{
    public string? EmailId { get; set; }
    public string? Password { get; set; }
}
