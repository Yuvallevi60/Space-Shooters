using UnityEngine;
using UnityEngine.Pool;

// Marks an object that came from a pool, so despawn sites return it instead of destroying it
public class PooledObject : MonoBehaviour
{
    private IObjectPool<PooledObject> pool;
    private bool isReleased;

    public void SetPool(IObjectPool<PooledObject> pool) => this.pool = pool;
    public void MarkTaken() => isReleased = false;

    // Use instead of Destroy(gameObject): pooled objects go back to their pool, others are destroyed
    public static void Despawn(GameObject obj)
    {
        if (obj == null)
            return; // Already destroyed, e.g. while PlayScene unloads

        if (obj.TryGetComponent(out PooledObject pooled) && pooled.pool != null)
        {
            if (pooled.isReleased)
                return; // Releasing twice throws (e.g. hit + out of bounds in the same frame)
            pooled.isReleased = true;
            pooled.pool.Release(pooled);
        }
        else
            Object.Destroy(obj);
    }
}
