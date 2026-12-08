using UnityEngine;
using UnityEngine.SceneManagement;

// Where the banner may be: main menu and win screen only. Every level scene hides it,
// so it never covers the joystick, the FIRE / JUMP buttons or the HUD.
public static class AdPlacements
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        Apply(SceneManager.GetActiveScene());
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Single) Apply(scene);
    }

    static void Apply(Scene scene)
    {
        if (IsBannerScene(scene.name)) AdService.ShowBanner();
        else AdService.HideBanner();
    }

    public static bool IsBannerScene(string sceneName)
    {
        GameConfig cfg = GameConfig.Instance;
        if (cfg == null) return false;
        return sceneName == cfg.menuScene || sceneName == cfg.winScene;
    }
}
