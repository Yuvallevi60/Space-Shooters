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

    // Where the save files live. Tests point it at a temp folder so they never touch the
    // real saves; null (the default) means Application.persistentDataPath.
    private static string saveFolder;
    public static string SaveFolder
    {
        get => saveFolder ?? Application.persistentDataPath;
        set => saveFolder = value;
    }

    // Every read of a save file goes through here; tests replace it to make a read fail
    public static Func<string, string> readFile = File.ReadAllText;

    // Files whose last load could not read them. They may hold good progress, so the saves below
    // skip them until a load succeeds or the player asks for a reset.
    private static readonly HashSet<string> unreadPaths = new HashSet<string>();

    // File names are kept exactly as before so existing saves keep loading.
    private const string GameStatsFile = "gameStats.json";
    private const string PlayerStatsFile = "playerStats.json";
    private const string GameSettingsFile = "gameSettings.json";

    public void SaveGameStats(GameStats gameStats) => Save(gameStats, GameStatsFile, AreStatsUnread);
    public GameStats LoadGameStats() => Load<GameStats>(GameStatsFile);

    public void SavePlayerStats(PlayerStats playerStats) => Save(playerStats, PlayerStatsFile, AreStatsUnread);
    public PlayerStats LoadPlayerStats() => Load<PlayerStats>(PlayerStatsFile);

    public void SaveGameSettings(GameSettings gameSettings) => Save(gameSettings, GameSettingsFile, IsUnread(GameSettingsFile));
    public GameSettings LoadGameSettings() => Load<GameSettings>(GameSettingsFile);

    // For a reset the player asked for: call before saving the defaults, so they replace
    // the files even when these could not be read.
    public static void GiveUpUnreadStats() => unreadPaths.ExceptWith(new[] { PathOf(GameStatsFile), PathOf(PlayerStatsFile) });
    public static void GiveUpUnreadSettings() => unreadPaths.Remove(PathOf(GameSettingsFile));

    // Coins and upgrades are held back together: writing only one of them after a purchase
    // would lose the upgrade or give it for free.
    private static bool AreStatsUnread => IsUnread(GameStatsFile) || IsUnread(PlayerStatsFile);

    private static bool IsUnread(string fileName) => unreadPaths.Contains(PathOf(fileName));

    private static string PathOf(string fileName) => Path.Combine(SaveFolder, fileName);

    private void Save<T>(T data, string fileName, bool heldBack)
    {
        if (!heldBack)
            SaveFile(data, PathOf(fileName));
    }

    private T Load<T>(string fileName) where T : new() => LoadFile<T>(PathOf(fileName));

    // Static and path-based so EditMode tests can use a temp folder instead of the real saves.
    // A failed save never interrupts the game: it logs one error, the caller keeps the data in
    // memory, and the next successful save writes it.
    public static void SaveFile<T>(T data, string path)
    {
        try
        {
            WriteFile(data, path);
        }
        catch (Exception e)
        {
            Debug.LogError($"SaveManager: could not save '{Path.GetFileName(path)}' ({e.Message}). The data is kept in memory until the next save.");
        }
    }

    private static void WriteFile<T>(T data, string path)
    {
        string json = JsonUtility.ToJson(data);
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

    public static T LoadFile<T>(string path) where T : new()
    {
        string fileName = Path.GetFileName(path);
        string json = null;
        unreadPaths.Remove(path);
        try
        {
            json = readFile(path);
        }
        // Not File.Exists: it also says false for a file that is there but cannot be reached
        catch (Exception e) when (e is FileNotFoundException || e is DirectoryNotFoundException)
        {
            // No save yet: json stays null and the defaults are written below
        }
        catch (Exception e)
        {
            unreadPaths.Add(path);
            Debug.LogError($"SaveManager: could not read '{fileName}' ({e.Message}). The file is left as it is, and progress is not saved in this session.");
            return new T();
        }

        if (json != null)
        {
            string reason;
            T data = default;
            try
            {
                data = JsonUtility.FromJson<T>(json);
                reason = "file is empty";
            }
            catch (Exception e)
            {
                reason = e.Message;
            }

            if (data != null)
            {
                // A file that parses can still miss fields or hold bad values (old or edited save).
                if (data is IRepairableSave save)
                {
                    List<string> repaired = save.Repair();
                    foreach (string field in repaired)
                    {
                        Debug.LogWarning($"SaveManager: '{fileName}' had a missing, invalid or out-of-range '{field}'. Set it to a valid value.");
                    }
                    if (repaired.Count > 0)
                    {
                        SaveFile(data, path);
                    }
                }
                return data;
            }

            // Keep the bad file aside for inspection instead of crashing the game, then start fresh.
            string backup;
            try
            {
                File.Copy(path, path + ".corrupt", true);
                backup = $"Copied it to '{fileName}.corrupt'";
            }
            catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
            {
                backup = $"Could not back it up ({e.Message})";
            }
            Debug.LogWarning($"SaveManager: could not load '{fileName}' ({reason}). {backup} and reset to defaults.");
        }

        T defaults = new T();
        SaveFile(defaults, path);
        return defaults;
    }
}

// A save type that can fix its own missing or invalid values after loading.
public interface IRepairableSave
{
    // Fixes the data in place and returns the names of the fields it changed (empty when valid).
    List<string> Repair();
}
