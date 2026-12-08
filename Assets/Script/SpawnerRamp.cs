using System.Collections;
using UnityEngine;

// Like Spawner, but the interval gets shorter every rampEvery seconds.
public class SpawnerRamp : MonoBehaviour
{
    public Hazard[] prefabs;

    IEnumerator Start()
    {
        HazardRainSettings rain = GameConfig.Instance.legacyRain;
        yield return new WaitForSeconds(rain.startDelay);
        float interval = rain.interval;
        float nextRamp = Time.time + rain.rampEvery;

        while (true)
        {
            Spawner.SpawnRandom(prefabs, transform.position, rain);
            if (Time.time >= nextRamp)
            {
                interval = Mathf.Max(rain.minInterval, interval * rain.rampFactor);
                nextRamp = Time.time + rain.rampEvery;
            }
            yield return new WaitForSeconds(interval);
        }
    }
}
