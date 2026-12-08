#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

// Automatic store screenshots (A14-15 part C). Started only by the command line:
//   <dev build> -storeShots <folder>
// Shoots the Kazakh main menu and levels 1–3 (with a few rifle shots for tracers), then quits.
// Window 1280 × 720 × superSize 2 = 2560 × 1440 (16:9, above Google's 1920 × 1080 minimum).
public class StoreShotRunner : MonoBehaviour
{
    const string ARG = "-storeShots";
    const int SUPER_SIZE = 2;
    const float MENU_WAIT = 3f;
    const float LEVEL_WAIT = 4f;
    const int SHOTS_BEFORE_CAPTURE = 6;
    const float SHOT_GAP = 0.12f;
    const float FILE_WAIT = 1.5f;

    string folder;
    int index;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        string dir = ReadArg(ARG);
        if (dir == null) return;
        var go = new GameObject("[StoreShotRunner]");
        DontDestroyOnLoad(go);
        go.AddComponent<StoreShotRunner>().folder = dir;
    }

    IEnumerator Start()
    {
        Directory.CreateDirectory(folder);
        GameLanguage.Select("kk");
        yield return new WaitForSecondsRealtime(MENU_WAIT);
        yield return Capture("menu_kk");

        for (int level = 1; level <= GameConfig.Instance.LevelCount; level++)
        {
            LevelFlow.ForceLevel(level);
            yield return new WaitForSecondsRealtime(LEVEL_WAIT);
            CleanScreen();
            yield return Spray();
            yield return Capture("level_" + level);
        }
        Debug.Log("[Store] Screenshots done → " + folder);
        Application.Quit();
    }

    IEnumerator Spray()
    {
        Shooter shooter = FindAnyObjectByType<Shooter>();
        if (shooter == null) yield break;
        for (int i = 0; i < SHOTS_BEFORE_CAPTURE; i++)
        {
            shooter.TryShoot();
            yield return new WaitForSecondsRealtime(SHOT_GAP);
        }
    }

    // Store shots show the game, not the debug FPS label or a pause panel.
    static void CleanScreen()
    {
        PauseMenu pause = FindAnyObjectByType<PauseMenu>();
        if (pause != null && PauseMenu.IsPaused) pause.Resume();
        foreach (FpsCounter fps in FindObjectsByType<FpsCounter>(FindObjectsInactive.Include))
            fps.gameObject.SetActive(false);
    }

    IEnumerator Capture(string label)
    {
        CleanScreen();
        yield return null;   // let the UI redraw without them
        index++;
        string path = Path.Combine(folder, $"screen_{index}_{label}.png");
        ScreenCapture.CaptureScreenshot(path, SUPER_SIZE);
        Debug.Log("[Store] " + path + " (" + SceneManager.GetActiveScene().name + ")");
        yield return new WaitForSecondsRealtime(FILE_WAIT);
    }

    static string ReadArg(string name)
    {
        string[] args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, name);
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }
}
#endif
