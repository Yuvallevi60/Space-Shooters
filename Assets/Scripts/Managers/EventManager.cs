using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Before GameManager, whose Awake may already raise a state change
[DefaultExecutionOrder(-100)]
public class EventManager : MonoBehaviour
{
    public static EventManager Instance;

    // Kept across scenes by ManagersBootstrap, which owns the root object
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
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
