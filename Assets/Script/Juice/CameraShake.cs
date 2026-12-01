using UnityEngine;

public class CameraShake : MonoBehaviour
{
    const float SEED_X = 11.3f;
    const float SEED_Y = 47.9f;
    const float SEED_ROLL = 83.1f;

    public static Vector3 Offset { get; private set; }
    public static Quaternion Roll { get; private set; } = Quaternion.identity;

    FxSettings settings;
    float trauma;

    public void Init(FxSettings s) => settings = s;

    public void Add(float amount) => trauma = ShakeMath.AddTrauma(trauma, amount);

    public void Clear()
    {
        trauma = 0f;
        Offset = Vector3.zero;
        Roll = Quaternion.identity;
    }

    void LateUpdate()
    {
        if (settings == null || PauseMenu.IsPaused) { Offset = Vector3.zero; Roll = Quaternion.identity; return; }

        trauma = ShakeMath.Decay(trauma, settings.shakeDecayPerSecond, Time.unscaledDeltaTime);
        float k = ShakeMath.Strength(trauma);
        if (k <= 0f) { Offset = Vector3.zero; Roll = Quaternion.identity; return; }

        float t = Time.unscaledTime;
        float f = settings.shakeFrequency;
        Offset = new Vector3(ShakeMath.Noise(SEED_X, t, f), ShakeMath.Noise(SEED_Y, t, f), 0f) * (k * settings.shakeMaxOffset);
        Roll = Quaternion.Euler(0f, 0f, ShakeMath.Noise(SEED_ROLL, t, f) * k * settings.shakeMaxRoll);
    }

    void OnDisable() => Clear();
}
