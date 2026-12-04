using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseMenuHandler : MonoBehaviour
{
    // return to the game - exit 'pause mode'
    public void Continue()
    {
        GameManager.Instance.Resume();
    }

    // end the game - same has 'game over' (the pause menu hides itself on leaving Paused)
    public void EndGame()
    {
        GameManager.Instance.GameOver();
    }
}
