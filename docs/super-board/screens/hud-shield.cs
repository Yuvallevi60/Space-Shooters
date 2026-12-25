// area: player
// scene: PlayScene
// start: GameManager.Instance.StartGame();
// active: Shield Health Bar
EventManager.Instance.ScoreChanged(12850);
EventManager.Instance.MoneyChanged(640);
// Collected again in every frame: a hit can end the shield just before the image
Player.Instance.InvokeRepeating(nameof(Player.ActivateShield), 0, 0.01f);
