using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DamagePopup : MonoBehaviour
{
    [SerializeField] private float destroyTime = 0.5f;
    [SerializeField] private Vector3 Offset = new Vector3(0, 1f,0);
    [SerializeField] private float XPosRange = 0.5f;



    // Runs on every reuse from the pool. The spawner sets the position before activating,
    // so the offset is added to this spawn's position and doesn't pile up across reuses.
    private void OnEnable()
    {
        transform.localPosition += Offset;
        transform.localPosition += new Vector3(UnityEngine.Random.Range(-XPosRange, XPosRange), 0, 0);
        StartCoroutine(DespawnAfter(destroyTime));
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
        
    }

    public void SetDamageText(string text)
    {
        gameObject.GetComponent<TextMeshPro>().text = text;
    }
}
