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

    private const string ProgressFile = "progress.json";
    private const string GameSettingsFile = "gameSettings.json";

    public void SaveProgress(Progress progress) => Save(progress, ProgressFile);
    public Progress LoadProgress() => Load<Progress>(ProgressFile);

    // Returns false only when the write failed
    public bool SaveGameSettings(GameSettings gameSettings) => Save(gameSettings, GameSettingsFile);
    public GameSettings LoadGameSettings() => Load<GameSettings>(GameSettingsFile);

    // For a reset the player asked for: call before saving the defaults, so they replace
    // the file even when it could not be read.
    public static void GiveUpUnreadProgress() => unreadPaths.Remove(PathOf(ProgressFile));
    public static void GiveUpUnreadSettings() => unreadPaths.Remove(PathOf(GameSettingsFile));

    private static string PathOf(string fileName) => Path.Combine(SaveFolder, fileName);

    // A skipped save is not a failed one: it protects the unread file, and trying again would not write it
    private bool Save<T>(T data, string fileName)
    {
        string path = PathOf(fileName);
        return unreadPaths.Contains(path) || SaveFile(data, path);
    }

    private T Load<T>(string fileName) where T : new() => LoadFile<T>(PathOf(fileName));

    // Static and path-based so EditMode tests can use a temp folder instead of the real saves.
    // A failed save never interrupts the game: it logs one error and returns false, the caller keeps
    // the data in memory, and the next successful save writes it.
    public static bool SaveFile<T>(T data, string path)
    {
        try
        {
            WriteFile(data, path);
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"SaveManager: could not save '{Path.GetFileName(path)}' ({e.Message}). The data is kept in memory until the next save.");
            return false;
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
            // json stays null: the save is looked for in the temp file, else the defaults are written below
        }
        catch (Exception e)
        {
            unreadPaths.Add(path);
            Debug.LogError($"SaveManager: could not read '{fileName}' ({e.Message}). The file is left as it is, and progress is not saved in this session.");
            return new T();
        }

        bool saveIsGood = true;
        if (!TryParse(json, out T data, out string reason))
        {
            string problem = json == null
                ? $"did not find '{fileName}'"
                : $"could not load '{fileName}' ({reason}). {CopyAside(path)}";

            // A save that was cut off can still be complete in its temp file
            if (!TryReadTempFile(path, out data))
            {
                if (json != null)
                {
                    Debug.LogWarning($"SaveManager: {problem} and reset to defaults.");
                }
                T defaults = new T();
                SaveFile(defaults, path);
                return defaults;
            }

            string putBack = PutBackTempFile(path, out saveIsGood);
            Debug.LogWarning($"SaveManager: {problem} and recovered the save from '{fileName}.tmp'.{putBack}");
        }

        // A file that parses can still miss fields or hold bad values (old or edited save).
        if (data is IRepairableSave save)
        {
            List<string> repaired = save.Repair();
            foreach (string field in repaired)
            {
                Debug.LogWarning($"SaveManager: '{fileName}' had a missing, invalid or out-of-range '{field}'. Set it to a valid value.");
            }
            // SaveFile empties the temp file first, so not while that is the only good copy
            if (repaired.Count > 0 && saveIsGood)
            {
                SaveFile(data, path);
            }
        }
        return data;
    }

    // False for a missing (null), empty or damaged file
    private static bool TryParse<T>(string json, out T data, out string reason)
    {
        data = default;
        reason = "file is empty";
        if (json == null)
        {
            return false;
        }
        try
        {
            data = JsonUtility.FromJson<T>(json);
        }
        catch (Exception e)
        {
            reason = e.Message;
        }
        return data != null;
    }

    private static bool TryReadTempFile<T>(string path, out T data)
    {
        try
        {
            return TryParse(readFile(path + ".tmp"), out data, out _);
        }
        // Missing or unreadable: there is nothing to recover from
        catch (Exception)
        {
            data = default;
            return false;
        }
    }

    // Copies instead of calling SaveFile, which would empty the only good copy before writing.
    // Returns what to add to the log message.
    private static string PutBackTempFile(string path, out bool done)
    {
        try
        {
            File.Copy(path + ".tmp", path, true);
            done = true;
            return "";
        }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
        {
            done = false;
            return $" Could not put it back ({e.Message}).";
        }
    }

    // Keeps a bad file for inspection. Returns what happened, for the log message.
    private static string CopyAside(string path)
    {
        try
        {
            File.Copy(path, path + ".corrupt", true);
            return $"Copied it to '{Path.GetFileName(path)}.corrupt'";
        }
        catch (Exception e) when (e is IOException || e is UnauthorizedAccessException)
        {
            return $"Could not back it up ({e.Message})";
        }
    }
}

// A save type that can fix its own missing or invalid values after loading.
public interface IRepairableSave
{
    // Fixes the data in place and returns the names of the fields it changed (empty when valid).
    List<string> Repair();
}
