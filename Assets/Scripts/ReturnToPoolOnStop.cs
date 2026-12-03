using UnityEngine;

// Pooled particle effects: with Stop Action = Callback, Unity calls this when the effect has finished,
// so it goes back to the pool (or is destroyed if it wasn't pooled) instead of Stop Action = Destroy
[RequireComponent(typeof(ParticleSystem))]
public class ReturnToPoolOnStop : MonoBehaviour
{
    private void OnParticleSystemStopped()
    {
        PooledObject.Despawn(gameObject);
    }
}
