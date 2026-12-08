using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    const float BODY_CENTER = 1f;

    [SerializeField] EnemyStats stats;

    public static event Action<EnemyHealth> Died;

    int hp;
    HitFlash flash;

    public bool IsDead { get; private set; }

    Vector3 Center => transform.position + Vector3.up * BODY_CENTER;

    void Awake()
    {
        if (stats == null) Debug.LogError(name + ": no EnemyStats");
        hp = stats != null ? stats.maxHp : 1;
        flash = GetComponent<HitFlash>();
        if (flash == null) flash = gameObject.AddComponent<HitFlash>();
    }

    void OnTriggerEnter(Collider c) => CheckBullet(c.gameObject);
    void OnCollisionEnter(Collision c) => CheckBullet(c.gameObject);

    void CheckBullet(GameObject obj)
    {
        Bullet bullet = obj.GetComponent<Bullet>();
        if (IsDead || bullet == null) return;
        Vector3 point = obj.transform.position;
        Destroy(obj);
        TakeDamage(bullet.Damage, point);
    }

    public void TakeDamage(int dmg) => TakeDamage(dmg, Center);

    public void TakeDamage(int dmg, Vector3 hitPoint)
    {
        if (IsDead) return;
        hp -= dmg;
        if (hp <= 0) { Die(); return; }
        Sfx.PlayAt(SoundEvent.Hit, transform.position);
        flash.Flash();
        Fx.EnemyHit(hitPoint);
    }

    void Die()
    {
        IsDead = true;
        Sfx.PlayAt(SoundEvent.EnemyDeath, transform.position);
        Fx.EnemyKilled(Center);
        Died?.Invoke(this);
        Destroy(gameObject);
    }
}
