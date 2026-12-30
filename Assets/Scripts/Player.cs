using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour, IDamageable
{
    // The single player in the scene, so enemies don't need FindGameObjectWithTag
    public static Player Instance { get; private set; }

    private float maxHealth;
    [SerializeField] private float health;
    [SerializeField] private HealthBar healthBar;

    [SerializeField] private float defense;
    public float Defense => defense;

    [SerializeField] private float AutoHealPerSec;

    [SerializeField] private GameObject Shield;

    private Coroutine magnetCoroutine; // Running magnet effect, null when inactive
    private float magnetDuration; // Duration of the magnet effect

    private void Awake()
    {
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void Start()
    {
        defense = GameManager.Instance.playerStats.GetStatValue(StatNames.Defense);
        health = maxHealth = GameManager.Instance.playerStats.GetStatValue(StatNames.MaxHealth);
        healthBar.SetMaxHealth(maxHealth);
        magnetDuration = GameManager.Instance.playerStats.MagnetDuration;

        // HealRate is a multiplier on the base auto-heal rate (1 = base rate).
        AutoHealPerSec = maxHealth / 100 * GameManager.Instance.playerStats.AutoHealPercent
            * GameManager.Instance.playerStats.GetStatValue(StatNames.HealRate);
        InvokeRepeating(nameof(AutoHeal), 1, 1);
    }

    public void TakeDamage(float damage)
    {
        if (damage > 0 && !Shield.activeInHierarchy)
        {   
            UpdateHealth(-damage);
            if (health <= 0 && GameManager.Instance.State != GameState.GameOver)
                GameManager.Instance.GameOver();
        }
    }

    public void UpdateHealth(float value)
    {
        health = Mathf.Min(health + value, maxHealth);
        healthBar.SetHealth(health);
    }

    private void AutoHeal()
    {
        UpdateHealth(AutoHealPerSec);
    }

    public void ActivateShield()
    {
        Shield.GetComponent<PlayerShield>().Activate();
    }

    public void ActivateMagnet()
    {
        // Restart the timer: stop the running magnet (if any) before starting a new one
        if (magnetCoroutine != null)
            StopCoroutine(magnetCoroutine);
        magnetCoroutine = StartCoroutine(MagnetCoroutine());
    }

    private IEnumerator MagnetCoroutine()
    {
        float magnetTimer = 0;

        while (magnetTimer < magnetDuration)
        {
            magnetTimer += Time.deltaTime;
            foreach (Coin coin in Coin.ActiveCoins)
                coin.PullToPlayer(transform);
            
            yield return null;
        }

        magnetCoroutine = null;
    }
}
