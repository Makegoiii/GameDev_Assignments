using UnityEngine;

public class Spawner : MonoBehaviour
{
    public Hazard[] prefabs;

    void Start()
    {
        HazardRainSettings rain = GameConfig.Instance.legacyRain;
        InvokeRepeating(nameof(Spawn), rain.startDelay, rain.interval);
    }

    void Spawn() => SpawnRandom(prefabs, transform.position, GameConfig.Instance.legacyRain);

    // Shared with SpawnerRamp: one random hazard above a random point around the center.
    public static void SpawnRandom(Hazard[] prefabs, Vector3 center, HazardRainSettings rain)
    {
        Hazard pick = prefabs[Random.Range(0, prefabs.Length)];
        Vector3 pos = new Vector3(
            center.x + Random.Range(-rain.rangeX, rain.rangeX),
            rain.height,
            center.z + Random.Range(-rain.rangeZ, rain.rangeZ));
        Instantiate(pick, pos, Quaternion.identity);
    }
}
