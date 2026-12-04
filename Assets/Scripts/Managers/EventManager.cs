using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    public static EventManager Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else 
            Destroy(gameObject);
    }


    // Notification only: raised by GameManager after a state change was accepted.
    // To request a change, call GameManager (StartGame, Pause, Resume, GameOver, ReturnToMenu).
    public event Action<GameState, GameState> OnGameStateChanged;
    public void GameStateChanged(GameState from, GameState to)
    {
        OnGameStateChanged?.Invoke(from, to);
    }


    // called when the player get score
    public event Action<int> OnScoreChanged;
    public void ScoreChanged(int score)
    {
        OnScoreChanged?.Invoke(score);
    }


    // called when the player collect money
    public event Action<int> OnMoneyChanged;
    public void MoneyChanged(int score)
    {
        OnMoneyChanged?.Invoke(score);
    }

    public event Action<bool> OnRecordBreak;
    public void RecordBreak(bool value)
    {
        OnRecordBreak?.Invoke(value);
    }
}
