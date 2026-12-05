using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShotController : MonoBehaviour, IDamageDealer
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private float strngth = 5f;
    public float Strength => strngth;

    [SerializeField] private float destroyDelay = 1.0f;

    // One shot hits one target, even if it overlaps several in the same physics step
    private bool hasHit;

    void Start()
    {
        // Stays in Start: runs once per object, not on every reuse from the pool
        strngth *= GameManager.Instance.playerStats.GetStatValue("Strength");
    }

    // Runs on every reuse: undo what a previous hit turned off, start a fresh lifetime
    private void OnEnable()
    {
        hasHit = false;
        GetComponent<Collider2D>().enabled = true;
        GetComponent<SpriteRenderer>().enabled = true;
        TrailRenderer trail = GetComponent<TrailRenderer>();
        trail.enabled = true;
        trail.Clear(); // Otherwise the trail streaks from the previous position
        StartCoroutine(DespawnAfter(lifeTime));
    }

    void Update()
    {
        transform.Translate(speed * Time.deltaTime * Vector2.up);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") || collision.gameObject.CompareTag("Enemy Shot"))
        {
            if (hasHit)
                return;
            hasHit = true;

            IDamageable damageable = collision.GetComponent<IDamageable>();
            if (damageable != null)
                DamageManager.Instance.Attack(this, damageable);

            // delied destory of the coin for the sound to be played
            GetComponent<Collider2D>().enabled = false;
            GetComponent<SpriteRenderer>().enabled = false;
            GetComponent<TrailRenderer>().enabled = false;
            StopAllCoroutines(); // Cancel the lifetime timer
            StartCoroutine(DespawnAfter(destroyDelay));
        }
    }

    // Game time, so it pauses with the game
    private IEnumerator DespawnAfter(float delay)
    {
        yield return new WaitForSeconds(delay);
        PooledObject.Despawn(gameObject);
    }
}
