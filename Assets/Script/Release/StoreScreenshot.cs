#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

// Store screenshots (A14-15 part C): press F12 while playing. Saves a PNG at least 1920 × 1080
// (Game view in 16:9). Editor → Docs/Release/store/, phone dev build → Application.persistentDataPath.
// Never compiled into the release build.
public class StoreScreenshot : MonoBehaviour
{
    const int MIN_HEIGHT = 1080;
    const string FILE_PREFIX = "screen_";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        GameObject go = new GameObject("[StoreScreenshot]");
        DontDestroyOnLoad(go);
        go.AddComponent<StoreScreenshot>();
    }

    void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.f12Key.wasPressedThisFrame) return;
        string folder = OutputFolder();
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, NextName(folder));
        int superSize = Mathf.Max(1, Mathf.CeilToInt(MIN_HEIGHT / (float)Screen.height));
        ScreenCapture.CaptureScreenshot(path, superSize);
        Debug.Log($"[Store] Screenshot → {path} (×{superSize}). Use a 16:9 Game view, e.g. 1920 × 1080.");
    }

    static string OutputFolder() =>
        Application.isEditor
            ? Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Docs", "Release", "store")
            : Application.persistentDataPath;

    static string NextName(string folder)
    {
        int n = 1;
        while (File.Exists(Path.Combine(folder, FILE_PREFIX + n + ".png"))) n++;
        return FILE_PREFIX + n + ".png";
    }
}
#endif
