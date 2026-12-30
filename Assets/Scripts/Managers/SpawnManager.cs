using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] EnemyPrefab;
    [SerializeField] private float spawnInterval;
    [SerializeField] private float posXOffset = 2f;
    [SerializeField] private float posXRange;

    // Enemies appear between -SpawnRangeX and SpawnRangeX
    public float SpawnRangeX => posXRange;



    // Start is called before the first frame update
    void Start()
    {
        // set x range of spawning
        Boundaries boundaries = Boundaries.Instance;
        float rightX = boundaries.RightX;
        posXRange = rightX - posXOffset;

        float posY = boundaries.TopY;
        transform.position = new Vector2(transform.position.x, posY + 1f);   

        spawnInterval = GameManager.Instance.gameSettings.SpawnInterval;

        InvokeRepeating(nameof(EnemySpawn), 0, spawnInterval);
    }


    private void EnemySpawn()
    {
        float posX = Random.Range(-posXRange, posXRange);
        Vector2 spawnPos = new (posX, transform.position.y);
        int index = Random.Range(0, EnemyPrefab.Length);
        Instantiate(EnemyPrefab[index], spawnPos, EnemyPrefab[index].transform.rotation);
    }
}
