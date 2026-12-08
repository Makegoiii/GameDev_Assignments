using System;
using System.Collections;
using UnityEngine;

public class Health : MonoBehaviour
{
    const float BODY_CENTER = 1f;

    public static event Action Damaged;

    public int MaxHp => GameConfig.Instance.player.maxHp;
    public int Hp { get; private set; }

    bool invincible;
    Renderer[] renderers;

    Vector3 Center => transform.position + Vector3.up * BODY_CENTER;

    void Start()
    {
        Hp = MaxHp;
        renderers = GetComponentsInChildren<Renderer>();
    }

    public void TakeDamage(int dmg)
    {
        if (invincible) return;

        Hp -= dmg;
        if (Hp <= 0)
        {
            Hp = 0;
            Sfx.Play(SoundEvent.PlayerDeath);
            Sfx.Play(SoundEvent.Lose);
            DeathScreen.Open(this);   // Restart / Menu, or "+1 life (ad)" if a rewarded ad is ready
            return;
        }
        Sfx.Play(SoundEvent.PlayerHurt);
        Fx.PlayerHurt(Center);
        Damaged?.Invoke();
        StartCoroutine(Invincibility());
    }

    // Called only from the rewarded ad's reward callback (DeathScreen.GiveReward).
    public void Revive(int hp)
    {
        Hp = Mathf.Clamp(hp, 1, MaxHp);
        Fx.Burst(FxEvent.Heal, Center);
        StopAllCoroutines();
        StartCoroutine(Invincibility());   // a short safe moment after coming back
    }

    public void Heal(int amount)
    {
        Hp = Mathf.Min(Hp + amount, MaxHp);
        Sfx.Play(SoundEvent.Heal);
        Fx.Burst(FxEvent.Heal, Center);
    }

    IEnumerator Invincibility()
    {
        invincible = true;
        PlayerStats stats = GameConfig.Instance.player;
        float end = Time.time + stats.invincibleTime;
        bool visible = true;
        while (Time.time < end)
        {
            visible = !visible;
            SetVisible(visible);
            yield return new WaitForSeconds(stats.invincibleBlink);
        }
        SetVisible(true);
        invincible = false;
    }

    void SetVisible(bool visible)
    {
        foreach (Renderer r in renderers)
            if (r != null) r.enabled = visible;
    }
}
