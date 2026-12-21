using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShotController : MonoBehaviour, IDamageDealer
{
    [SerializeField] private float speed;
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private float strength = 2f;
    public float Strength => strength;

    private Vector2 direction;

    public ParticleSystem HitExploasionEffect;

    // Block a second hit in the same physics step (both would despawn and spawn a hit effect)
    private bool hasHit;
    private TrailRenderer trail;

    private void Awake()
    {
        trail = GetComponent<TrailRenderer>();
    }

    // Runs on every reuse from the pool: reset the previous life and start a fresh lifetime
    private void OnEnable()
    {
        hasHit = false;
        trail.Clear(); // Otherwise the trail streaks from the previous position
        StartCoroutine(DespawnAfter(lifeTime));
    }

    // Game time, so it pauses with the game
    private IEnumerator DespawnAfter(float delay)
    {
        yield return new WaitForSeconds(delay);
        PooledObject.Despawn(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(speed * Time.deltaTime * direction, Space.World);
    }

    public void Initialize(Vector2 targetPos, float speed)
    {
        this.speed = speed;
        Vector2 currentPos = transform.position;
        direction = (targetPos - currentPos).normalized;

        // Calculate the angle in degrees
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Rotate the shot to face the target position
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle - 90));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Shot") || collision.gameObject.CompareTag("PlayerShield"))
        {
            if (hasHit)
                return;
            hasHit = true;

            IDamageable damageable = collision.GetComponent<IDamageable>();
            if (damageable != null)
                DamageManager.Instance.Attack(this, damageable);

            PoolManager.Spawn(HitExploasionEffect, transform.position, Quaternion.identity);
            PooledObject.Despawn(gameObject);
        }
    }
}
