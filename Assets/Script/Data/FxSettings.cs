using System;
using UnityEngine;

[Serializable]
public class BurstStyle
{
    public FxEvent id;
    public Color colorA = Color.white;
    public Color colorB = Color.white;
    [Min(1)] public int count = 10;
    public Vector2 speed = new Vector2(1f, 3f);
    public Vector2 size = new Vector2(0.05f, 0.12f);
    public Vector2 lifetime = new Vector2(0.2f, 0.4f);
    public float gravity;
    [Tooltip("0 = sphere, otherwise an upward cone with this half angle")]
    [Range(0f, 90f)] public float coneAngle;
    [Min(0f)] public float shapeRadius = 0.1f;
}

[CreateAssetMenu(fileName = "FxSettings", menuName = "Coin Quest/Fx Settings")]
public class FxSettings : ScriptableObject
{
    [Header("Particles")]
    public Material particleMaterial;
    public BurstStyle[] bursts = new BurstStyle[0];

    [Header("Screen shake (trauma 0..1, shake = trauma^2)")]
    [Min(0f)] public float shakeMaxOffset = 0.25f;
    [Min(0f)] public float shakeMaxRoll = 2.5f;
    [Min(0f)] public float shakeFrequency = 22f;
    [Min(0f)] public float shakeDecayPerSecond = 1.8f;
    [Range(0f, 1f)] public float shakeOnHit = 0.2f;
    [Range(0f, 1f)] public float shakeOnKill = 0.5f;
    [Range(0f, 1f)] public float shakeOnHurt = 0.6f;
    [Range(0f, 1f)] public float shakeOnHardLanding = 0.3f;
    [Range(0f, 1f)] public float shakeOnExplosion = 0.7f;

    [Header("Hit stop (real seconds; time scale never stays changed)")]
    [Range(0.01f, 1f)] public float hitStopTimeScale = 0.05f;
    [Min(0f)] public float hitStopOnHit = 0.05f;
    [Min(0f)] public float hitStopOnKill = 0.09f;
    [Min(0f)] public float hitStopOnHurt = 0.06f;
    [Min(0f)] public float hitStopCooldown = 0.25f;
    [Min(0f)] public float hitStopMaxLength = 0.15f;

    [Header("Hit flash (Shader Graph HitFlashLit, _FlashAmount)")]
    [Min(0.01f)] public float flashTime = 0.12f;

    [Header("Landing dust")]
    [Min(0f)] public float landMinFallSpeed = 3f;
    [Min(0f)] public float hardLandingFallSpeed = 9f;

    [Header("Performance proof")]
    [Min(30)] public int targetFrameRate = 60;
    public bool showFpsCounter = true;
    [Min(0.1f)] public float fpsRefreshInterval = 0.5f;

    public BurstStyle GetBurst(FxEvent id)
    {
        foreach (BurstStyle b in bursts)
            if (b != null && b.id == id) return b;
        return null;
    }
}
