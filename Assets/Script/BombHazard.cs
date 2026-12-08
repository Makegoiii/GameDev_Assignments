using UnityEngine;

public class BombHazard : Hazard
{
    public GameObject explosionPrefab;
    public float explosionFxTime = 3f;

    bool armed;

    protected override void OnEnable()
    {
        base.OnEnable();
        armed = false;   // a reused bomb starts unarmed
    }

    void OnDisable() => CancelInvoke(nameof(Explode));

    protected override void OnCollisionEnter(Collision c)
    {
        if (c.gameObject.CompareTag("Player"))
        {
            base.OnCollisionEnter(c);
            PlayFx();
            return;
        }
        if (armed) return;
        armed = true;
        Invoke(nameof(Explode), Items.bombFuse);
    }

    protected override void OnHitPlayer(Health player) => player.TakeDamage(Items.bombHitDamage);

    void Explode()
    {
        Collider[] hits = Items.bombBlastRadius > 0f
            ? Physics.OverlapSphere(transform.position, Items.bombBlastRadius)
            : new Collider[0];
        foreach (Collider col in hits)
        {
            Health h = col.CompareTag("Player") ? col.GetComponentInParent<Health>() : null;
            if (h != null) { h.TakeDamage(Items.bombBlastDamage); break; }
        }
        PlayFx();
        PrefabPool.Despawn(gameObject);
    }

    void PlayFx()
    {
        if (explosionPrefab != null)
            PrefabPool.DespawnAfter(PrefabPool.Spawn(explosionPrefab, transform.position, Quaternion.identity), explosionFxTime);
        Sfx.PlayAt(SoundEvent.Explosion, transform.position);
        Fx.Explosion(transform.position);
    }
}
