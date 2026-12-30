using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable, IDamageDealer
{
    [SerializeField] private int scorePoints;
    [SerializeField] private float health;

    [SerializeField] private float defense;
    public float Defense => defense;

    [SerializeField] private float strength;
    public float Strength => strength;

    [SerializeField] private GameObject damagePopup;

    // Relate to attacking the chicken
    [SerializeField] private ParticleSystem BloodDropEffect;
    [SerializeField] private ParticleSystem ExplosionEffect;
    private float pushBackDistance = 0.2f;

    // Relate to the drops after thew enemy killed
    [SerializeField] private float DropRate;
    [SerializeField] private LootTable lootTable;

    // Destroy is deferred to the end of the frame, so more hits can arrive in the same physics step
    private bool isDead;


    void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead)
            return;

        if (other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("PlayerShield"))
        {
            // Die first: if this hit kills the player, GameOver saves the stats right away,
            // so this enemy's kill and score must already be counted. Destroy is deferred, so Attack still works.
            Death(false);
            IDamageable damageable = other.GetComponent<IDamageable>();
            if (damageable != null)
                DamageManager.Instance.Attack(this, damageable);
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        if (damage > 0)
        {
            transform.position += new Vector3(0, pushBackDistance, 0); // Push back
            PoolManager.Spawn(BloodDropEffect, transform.position, Quaternion.identity); //blood effect
            GameObject dPopup = PoolManager.Spawn(damagePopup, transform.position, Quaternion.identity); //Damage Popup
            dPopup.GetComponent<DamagePopup>().SetDamageText(damage.ToString());

            health -= damage;
            if (health <= 0)
                Death(true);
        }
    }

    protected void Death(bool isDrop)
    {
        if (isDead)
            return;
        isDead = true;

        // The totals are saved and final once the game is over
        if (GameManager.Instance.State != GameState.GameOver)
            GameManager.Instance.currentPlayStats.EnemiesKilled++;
        EventManager.Instance.ScoreChanged(scorePoints); // Add score when chicken is killed              
        if (isDrop)
            HandleDrops();
        PoolManager.Spawn(ExplosionEffect, transform.position, Quaternion.identity); // ExplosionEffect
        Destroy(gameObject);
    }

    // handle the drops from the enemy when he is defeted
    private void HandleDrops()
    {
        if (Random.value > DropRate)
            return;

        float totalWeight = 0f;
        foreach (DropItem dropItem in lootTable.DropItems)
            totalWeight += dropItem.DropRate;

        float randomValue = Random.value * totalWeight;
        foreach (DropItem dropItem in lootTable.DropItems)
        {
            if (randomValue < dropItem.DropRate)
            {
                GameObject drop = Instantiate(dropItem.Prefab, transform.position, Quaternion.identity);
                return; // Ensure only one item is dropped
            }
            randomValue -= dropItem.DropRate;
        }
    }
}
