using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    // All coins currently in the scene, so the magnet doesn't need FindGameObjectsWithTag
    public static readonly List<Coin> ActiveCoins = new List<Coin>();

    [SerializeField] private AudioClip pickupSound;
    [SerializeField] private float destroyDelay = 1.0f;
    [SerializeField] private float pullingSpeed = 10f; // How fast the coin are pulled towards the player

    private Transform playerTransform;
    private bool isPulled = false;

    private void OnEnable() => ActiveCoins.Add(this);
    private void OnDisable() => ActiveCoins.Remove(this);

    private void Update()
    {
        if (isPulled)
        {
            Vector2 direction = (playerTransform.position - transform.position).normalized;
            transform.Translate(pullingSpeed * Time.deltaTime * direction);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {   
            //get value of the coin
            int value = Random.Range(GameManager.Instance.playerStats.CoinMinValue, GameManager.Instance.playerStats.CoinMaxValue + 1);
            EventManager.Instance.MoneyChanged(value);

            GetComponent<AudioSource>().Play();

            // collected: leave the magnet list now so the hidden coin isn't pulled while its sound plays
            ActiveCoins.Remove(this);
            isPulled = false;

            // delied destory of the coin for the sound to be played
            GetComponent<Collider2D>().enabled = false;
            GetComponent<SpriteRenderer>().enabled = false;
            Destroy(gameObject, destroyDelay);
        }
    }

    public void PullToPlayer(Transform player)
    {
        playerTransform = player;
        isPulled = true;
    }
}
