using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

/// <summary>
/// Save Security Manager — encrypts and integrity-checks the local save file.
/// Plugs into SaveManager: call Encrypt/Decrypt before/after JSON serialisation.
///
/// Implementation
/// ──────────────
/// • AES-128 encryption with a device-unique key derived from SystemInfo.deviceUniqueIdentifier
/// • HMAC-SHA256 integrity tag appended to the encrypted payload
/// • Tamper detection: if the tag doesn't match, the save is rejected
///
/// IMPORTANT: AES with a device-unique key means the save cannot be moved
/// between devices without cloud sync. That's intentional — it prevents
/// simple save file copying for exploit purposes.
/// </summary>
public static class SaveSecurityManager
{
    // ──────────────────────────────────────────────
    //  Key derivation
    // ──────────────────────────────────────────────
    private static byte[] DeriveKey()
    {
        // Combine device ID with a game-specific salt
        string raw = SystemInfo.deviceUniqueIdentifier + "JumpChain_v4_Salt_!@#$";
        using var sha = SHA256.Create();
        byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        // AES-128 needs 16 bytes
        var key = new byte[16];
        Array.Copy(hash, key, 16);
        return key;
    }

    private static byte[] DeriveIV()
    {
        string raw = SystemInfo.deviceUniqueIdentifier + "JumpChain_IV_Salt_%^&*";
        using var sha = SHA256.Create();
        byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        var iv = new byte[16];
        Array.Copy(hash, iv, 16);
        return iv;
    }

    // ──────────────────────────────────────────────
    //  Encrypt
    // ──────────────────────────────────────────────
    /// <summary>
    /// Encrypts a plain-text JSON string.
    /// Returns Base64(encryptedBytes) + "." + Base64(hmac).
    /// </summary>
    public static string Encrypt(string plainJson)
    {
        try
        {
            byte[] plain     = Encoding.UTF8.GetBytes(plainJson);
            byte[] key       = DeriveKey();
            byte[] iv        = DeriveIV();
            byte[] encrypted = AesEncrypt(plain, key, iv);

            string encB64 = Convert.ToBase64String(encrypted);
            string hmac   = ComputeHMAC(encrypted, key);

            return encB64 + "." + hmac;
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveSecurity] Encrypt failed: {e.Message}. Saving plain.");
            return plainJson; // Graceful fallback
        }
    }

    // ──────────────────────────────────────────────
    //  Decrypt
    // ──────────────────────────────────────────────
    /// <summary>
    /// Decrypts a payload created by Encrypt().
    /// Returns null if tampered or on error.
    /// </summary>
    public static string Decrypt(string payload)
    {
        try
        {
            // Legacy plain-text fallback (Phase 3 saves)
            if (!payload.Contains(".") || payload.TrimStart().StartsWith("{"))
                return payload;

            int dotIdx = payload.LastIndexOf('.');
            string encB64    = payload.Substring(0, dotIdx);
            string storedHmac = payload.Substring(dotIdx + 1);

            byte[] key       = DeriveKey();
            byte[] encrypted = Convert.FromBase64String(encB64);

            // Integrity check
            string computedHmac = ComputeHMAC(encrypted, key);
            if (computedHmac != storedHmac)
            {
                Debug.LogWarning("[SaveSecurity] HMAC mismatch — save may be tampered. Rejecting.");
                return null;
            }

            byte[] iv    = DeriveIV();
            byte[] plain = AesDecrypt(encrypted, key, iv);
            return Encoding.UTF8.GetString(plain);
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveSecurity] Decrypt failed: {e.Message}");
            return null;
        }
    }

    // ──────────────────────────────────────────────
    //  AES helpers
    // ──────────────────────────────────────────────
    private static byte[] AesEncrypt(byte[] data, byte[] key, byte[] iv)
    {
        using var aes = Aes.Create();
        aes.Key     = key;
        aes.IV      = iv;
        aes.Mode    = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var encryptor = aes.CreateEncryptor();
        return encryptor.TransformFinalBlock(data, 0, data.Length);
    }

    private static byte[] AesDecrypt(byte[] data, byte[] key, byte[] iv)
    {
        using var aes = Aes.Create();
        aes.Key     = key;
        aes.IV      = iv;
        aes.Mode    = CipherMode.CBC;
        aes.Padding = PaddingMode.PKCS7;

        using var decryptor = aes.CreateDecryptor();
        return decryptor.TransformFinalBlock(data, 0, data.Length);
    }

    // ──────────────────────────────────────────────
    //  HMAC-SHA256
    // ──────────────────────────────────────────────
    private static string ComputeHMAC(byte[] data, byte[] key)
    {
        using var hmac = new HMACSHA256(key);
        byte[] hash = hmac.ComputeHash(data);
        return Convert.ToBase64String(hash);
    }
}
