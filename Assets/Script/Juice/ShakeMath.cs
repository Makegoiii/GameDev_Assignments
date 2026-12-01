using UnityEngine;

public static class ShakeMath
{
    public static float AddTrauma(float trauma, float amount) => Mathf.Clamp01(trauma + Mathf.Max(0f, amount));

    public static float Decay(float trauma, float decayPerSecond, float dt) =>
        Mathf.Max(0f, trauma - decayPerSecond * dt);

    public static float Strength(float trauma) => trauma * trauma;

    public static float Noise(float seed, float time, float frequency) =>
        Mathf.PerlinNoise(seed, time * frequency) * 2f - 1f;
}
