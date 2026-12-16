// Back on Game Over; the saves are in a temporary folder (unity.capture_start).
GameManager.Instance.GameOver();
GameManager.Instance.HandleEscape();
return GameManager.Instance.State.ToString();
