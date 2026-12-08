using UnityEngine;

// Base class for things that fall from the sky: Rock, Heart, BombHazard, Fireball.
// Pooled by HazardRain (PrefabPool): reset state in OnEnable, give back with PrefabPool.Despawn.
public class Hazard : MonoBehaviour
{
    protected static ItemValues Items => GameConfig.Instance.items;

    protected virtual void OnEnable() => PrefabPool.DespawnAfter(gameObject, Items.hazardLifetime);

    protected virtual void OnCollisionEnter(Collision c)
    {
        if (!c.gameObject.CompareTag("Player")) return;

        Health h = c.gameObject.GetComponentInParent<Health>();
        if (h != null) OnHitPlayer(h);
        PrefabPool.Despawn(gameObject);
    }

    protected virtual void OnHitPlayer(Health player) => player.TakeDamage(Items.rockDamage);
}
