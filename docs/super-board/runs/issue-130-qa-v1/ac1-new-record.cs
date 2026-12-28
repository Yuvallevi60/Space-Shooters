for (int i = 0; i < 2000; i++) EventManager.Instance.MoneyChanged(5);
EventManager.Instance.ScoreChanged(1000000);
GameManager.Instance.GameOver();
