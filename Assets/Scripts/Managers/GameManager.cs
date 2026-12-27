using System;
using System.Collections;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public PlayerStats playerStats;
    public GameSettings gameSettings;
    public GameStats gameStats;
    public CurrentPlayStats currentPlayStats;

    // Changed only through SetState, so the timeScale and the notification always match the state
    public GameState State { get; private set; } = GameState.Menu;

    // True while a game is running and not paused or over
    public bool CanPlayerAct => State == GameState.Playing;

    // Every scene load goes through here; EditMode tests replace it, since SceneManager.LoadScene cannot run there
    public Action<int> loadScene = SceneManager.LoadScene;

    // Every settings save goes through here; EditMode tests replace it to count saves without the file system.
    // Returns false when the write failed.
    public Func<GameSettings, bool> saveGameSettings = settings => SaveManager.Instance.SaveGameSettings(settings);

    // True while the settings in memory are not on the disk because their last write failed.
    // Kept here because SettingsMenu is created again with every MainMenu.
    public bool SettingsSaveFailed { get; private set; }

    // Every quit goes through here; tests replace it to count quits without leaving Play Mode
    public Action quitGame = Quit;

    private const int PlaySceneIndex = 1;
    private const int MenuSceneIndex = 0;

    // True from StartGame until PlayScene has loaded; the old scene stays frozen meanwhile
    private bool loadingPlayScene;

    // Awake is called when the script is being loaded.
    // ManagersBootstrap creates it before the first scene loads and keeps it across scenes;
    // SaveManager and EventManager run their Awake first (DefaultExecutionOrder).
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            // A duplicate must not re-read the saves
            Destroy(gameObject);
            return;
        }

        gameSettings = SaveManager.Instance.LoadGameSettings();
        Progress progress = SaveManager.Instance.LoadProgress();
        gameStats = progress.gameStats;
        playerStats = progress.playerStats;

        // Play pressed in the Editor with PlayScene open: this Awake runs before the scene's objects
        // wake up, so start the game in place and they see a running game, as after StartGame
        if (SceneManager.GetActiveScene().buildIndex == PlaySceneIndex && State == GameState.Menu)
        {
            SetState(GameState.Playing);
            currentPlayStats = new CurrentPlayStats();
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneLoaded(scene.buildIndex);
    }

    private void Update()
    {
        if (UnityEngine.Input.GetKeyUp(KeyCode.Escape))
            HandleEscape();
    }

    // Escape, which is also the Android Back button; public so tests can call it, since they cannot press a key
    public void HandleEscape()
    {
        switch (State)
        {
            case GameState.Playing:
                Pause();
                break;
            case GameState.Paused:
                Resume();
                break;
            case GameState.Menu:
                // Only the MainMenu scene has a MenuHandler, so look it up on the press
                MenuHandler menu = FindFirstObjectByType<MenuHandler>();
                if (menu == null || !menu.CloseInnerPage())
                    ExitGame();
                break;
            // GameOver: no pause menu over the Game Over screen
        }
    }

    // From the main menu (Play) or the Game Over screen (Restart)
    public void StartGame()
    {
        // A second press before PlayScene has loaded
        if (loadingPlayScene)
            return;

        // Paused -> Playing is a legal edge, but it means Resume, not a new game
        if (State == GameState.Paused || !IsLegalTransition(State, GameState.Playing))
        {
            LogIllegalTransition(State, GameState.Playing);
            return;
        }

        // The state stays Menu or GameOver until the load: the old scene, still running this frame,
        // stays frozen and cannot end, count or score a game (#38)
        loadingPlayScene = true;
        loadScene(PlaySceneIndex);
    }

    // Called when a scene has loaded; public so EditMode tests can stand in for the load.
    // Runs after the new scene's Awake and OnEnable and before its Start.
    public void SceneLoaded(int buildIndex)
    {
        if (!loadingPlayScene || buildIndex != PlaySceneIndex)
            return;

        loadingPlayScene = false;
        currentPlayStats = new CurrentPlayStats();
        SetState(GameState.Playing);
    }

    public void Pause()
    {
        SetState(GameState.Paused);
    }

    public void Resume()
    {
        // Menu/GameOver -> Playing are legal edges, but they need StartGame's fresh stats and scene load
        if (State != GameState.Paused)
        {
            LogIllegalTransition(State, GameState.Playing);
            return;
        }

        SetState(GameState.Playing);
    }

    // Called when the player dies or ends the game from the pause menu
    public void GameOver()
    {
        // Several hits in one physics step can kill the player twice: count the game only once, silently
        if (State == GameState.GameOver)
            return;

        // Check first, so the stats are not counted for a request that SetState would refuse
        if (!IsLegalTransition(State, GameState.GameOver))
        {
            LogIllegalTransition(State, GameState.GameOver);
            return;
        }

        // Stats (and the New Record text) are updated before the Game Over menu reacts to the state change
        UpdateGameStats();
        SetState(GameState.GameOver);
    }

    // From the Game Over screen back to the main menu
    public void ReturnToMenu()
    {
        // Restart was already pressed; PlayScene is on its way
        if (loadingPlayScene)
            return;

        if (!SetState(GameState.Menu))
            return;

        loadScene(MenuSceneIndex);
    }

    // The only place the state and Time.timeScale change; returns false (and changes nothing) if illegal
    private bool SetState(GameState to)
    {
        GameState from = State;
        if (!IsLegalTransition(from, to))
        {
            LogIllegalTransition(from, to);
            return false;
        }

        State = to;
        // Paused and Game Over freeze the game; Menu and Playing run normally
        Time.timeScale = (to == GameState.Paused || to == GameState.GameOver) ? 0 : 1;
        EventManager.Instance.GameStateChanged(from, to);
        return true;
    }

    private static bool IsLegalTransition(GameState from, GameState to)
    {
        switch (from)
        {
            case GameState.Menu:
                return to == GameState.Playing; // start
            case GameState.Playing:
                return to == GameState.Paused || to == GameState.GameOver; // pause, death
            case GameState.Paused:
                return to == GameState.Playing || to == GameState.GameOver; // resume, End Game from the pause menu
            case GameState.GameOver:
                return to == GameState.Playing || to == GameState.Menu; // restart, back to the main menu
            default:
                return false;
        }
    }

    private static void LogIllegalTransition(GameState from, GameState to)
    {
        Debug.LogWarning($"GameManager: ignored illegal state change {from} -> {to}");
    }

    public void ExitGame()
    {
        quitGame();
    }

    private static void Quit()
    {
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

    // after end of a game the method update the GameStats 
    private void UpdateGameStats()
    {
        gameStats.GamesPlayed++;

        if (currentPlayStats.Score > gameStats.RecordScore)
        {
            gameStats.RecordScore = currentPlayStats.Score;
            EventManager.Instance.RecordBreak(true);
        }
        else 
        {
            EventManager.Instance.RecordBreak(false);
        }

        gameStats.TotalCoins += currentPlayStats.Coins;
        gameStats.TotalEnemiesKilled += currentPlayStats.EnemiesKilled;

        SaveProgress();
    }

    public void UpdateGameSettings()
    {
        SettingsSaveFailed = !saveGameSettings(gameSettings);
    }

    // return the game settings to defualt
    public void ResetGameSettings()
    {
        SaveManager.GiveUpUnreadSettings();
        gameSettings = new GameSettings();
        UpdateGameSettings();
    }

    // Saves the stats and the upgrades with one write. Call it once, after both have changed.
    public void SaveProgress()
    {
        SaveManager.Instance.SaveProgress(new Progress { gameStats = gameStats, playerStats = playerStats });
    }
}
