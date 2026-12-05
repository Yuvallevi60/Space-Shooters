using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyOutOfBoundaries : MonoBehaviour
{
    private float leftX;
    private float topY;
    private float rightX;
    private float bottomY;

    [SerializeField] private float offset = 2f;


    private void Start()
    {
        Boundaries boundaries = Boundaries.Instance;

        leftX = boundaries.LeftX;
        topY = boundaries.TopY;
        rightX = boundaries.RightX;
        bottomY = boundaries.BottomY;
    }


    // Update is called once per frame
    void Update()
    {
        if ((transform.position.y > topY+offset) || (transform.position.y < bottomY-offset) || (transform.position.x > rightX+offset) || (transform.position.x < leftX-offset))
        {
            PooledObject.Despawn(gameObject); // Pooled objects go back to their pool, others are destroyed
        }
    }
}
