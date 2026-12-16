using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarsBackground : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        float scale = GameManager.Instance.gameSettings.WorldScale;

        transform.position = new Vector3 (transform.position.x, transform.position.y * scale, 0);

        ParticleSystem pS = GetComponent<ParticleSystem>();

        // The stars come out of a circle: stretch it from edge to edge of the play area
        transform.localScale = new Vector3(Boundaries.Instance.RightX / pS.shape.radius, transform.localScale.y, transform.localScale.z);

        var main = pS.main;
        main.startLifetimeMultiplier *= scale;

        pS.Play();
    }
}
