using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Before GameManager, whose Awake loads the saves through Instance
[DefaultExecutionOrder(-100)]
public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    // Awake is called when the script instance is being loaded
    // (kept across scenes by ManagersBootstrap, which owns the root object)
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // File names are kept exactly as before so existing saves keep loading.
    public void SaveGameStats(GameStats gameStats) => Save(gameStats, "gameStats.json");
    public GameStats LoadGameStats() => Load<GameStats>("gameStats.json");

    public void SavePlayerStats(PlayerStats playerStats) => Save(playerStats, "playerStats.json");
    public PlayerStats LoadPlayerStats() => Load<PlayerStats>("playerStats.json");

    public void SaveGameSettings(GameSettings gameSettings) => Save(gameSettings, "gameSettings.json");
    public GameSettings LoadGameSettings() => Load<GameSettings>("gameSettings.json");

    private void Save<T>(T data, string fileName)
    {
        string json = JsonUtility.ToJson(data);
        string path = Path.Combine(Application.persistentDataPath, fileName);
        string tempPath = path + ".tmp";

        // Write to a temp file first so a crash mid-write never truncates the real save.
        File.WriteAllText(tempPath, json);

        // File.Replace swaps over an existing file and File.Move covers a first save
        // (File.Move with overwrite isn't in .NET Standard 2.1). Some file systems
        // (e.g. WebGL's virtual FS) may not support the swap, so fall back to a direct write.
        try
        {
            if (File.Exists(path))
            {
                File.Replace(tempPath, path, null);
            }
            else
            {
                File.Move(tempPath, path);
            }
        }
        catch (Exception e) when (e is PlatformNotSupportedException || e is IOException)
        {
            File.WriteAllText(path, json);
            File.Delete(tempPath);
        }
    }

    private T Load<T>(string fileName) where T : new()
    {
        string path = Path.Combine(Application.persistentDataPath, fileName);
        if (File.Exists(path))
        {
            string reason;
            try
            {
                T data = JsonUtility.FromJson<T>(File.ReadAllText(path));
                if (data != null)
                {
                    return data;
                }
                reason = "file is empty";
            }
            catch (Exception e)
            {
                reason = e.Message;
            }

            // Keep the bad file aside for inspection instead of crashing the game, then start fresh.
            try
            {
                File.Copy(path, path + ".corrupt", true);
            }
            catch (IOException e)
            {
                reason += $"; backup failed: {e.Message}";
            }
            Debug.LogWarning($"SaveManager: could not load '{fileName}' ({reason}). Copied it to '{fileName}.corrupt' and reset to defaults.");
        }

        T defaults = new T();
        Save(defaults, fileName);
        return defaults;
    }
}
