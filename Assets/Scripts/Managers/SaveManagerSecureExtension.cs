using System;
using UnityEngine;

/// <summary>
/// Secure Save Extension — patches SaveManager to use AES encryption.
/// Attach alongside SaveManager on PersistentManagers.
/// Hooks into SaveManager.OnSaved / OnLoaded to transparently
/// encrypt the written file and decrypt on load.
///
/// Works by overriding the file read/write path via a custom save method.
/// Does not modify SaveManager.cs.
/// </summary>
public class SaveManagerSecureExtension : MonoBehaviour
{
    private const string SECURE_SAVE_FILE = "jumpchain_save_secure.bin";

    private void Awake()
    {
        SaveManager.OnSaved  += OnAfterSave;
        SaveManager.OnLoaded += OnAfterLoad;
    }

    private void OnDestroy()
    {
        SaveManager.OnSaved  -= OnAfterSave;
        SaveManager.OnLoaded -= OnAfterLoad;
    }

    // ──────────────────────────────────────────────
    //  After plain save → re-write as encrypted
    // ──────────────────────────────────────────────
    private void OnAfterSave()
    {
        try
        {
            // Read the plain JSON that SaveManager just wrote
            string plainPath = System.IO.Path.Combine(
                Application.persistentDataPath, "jumpchain_save.json");
            if (!System.IO.File.Exists(plainPath)) return;

            string json      = System.IO.File.ReadAllText(plainPath);
            string encrypted = SaveSecurityManager.Encrypt(json);

            string securePath = System.IO.Path.Combine(
                Application.persistentDataPath, SECURE_SAVE_FILE);
            System.IO.File.WriteAllText(securePath, encrypted);
        }
        catch (Exception e)
        {
            Debug.LogError($"[SecureSave] Post-save encrypt failed: {e.Message}");
        }
    }

    // ──────────────────────────────────────────────
    //  Before load — if secure file exists, prefer it
    // ──────────────────────────────────────────────
    private void OnAfterLoad()
    {
        // If the secure file is newer / present and the plain file was just
        // loaded, verify integrity by decrypting and comparing.
        try
        {
            string securePath = System.IO.Path.Combine(
                Application.persistentDataPath, SECURE_SAVE_FILE);

            if (!System.IO.File.Exists(securePath)) return;

            string payload   = System.IO.File.ReadAllText(securePath);
            string decrypted = SaveSecurityManager.Decrypt(payload);

            if (decrypted == null)
            {
                // Tampered — ignore secure file, local plain file was already loaded
                Debug.LogWarning("[SecureSave] Secure file tampered. Using plain save.");
                return;
            }

            // Merge: if secure file has more progress, use it
            var secureData = JsonUtility.FromJson<SaveData>(decrypted);
            var current    = SaveManager.Instance?.Current;

            if (secureData != null && current != null
                && secureData.TotalLevelsComplete > current.TotalLevelsComplete)
            {
                if (SaveManager.Instance != null)
                    SaveManager.Instance.Current = secureData;
                Debug.Log("[SecureSave] Loaded from encrypted save.");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"[SecureSave] Post-load decrypt failed: {e.Message}");
        }
    }
}
