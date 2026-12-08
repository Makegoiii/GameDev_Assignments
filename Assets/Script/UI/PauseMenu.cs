using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public GameObject pauseButton;
    public GameObject[] hideWhilePaused;

    public static bool IsPaused { get; private set; }

    // Frozen by another screen (DeathScreen): same as paused, but without the pause panel,
    // and Esc / the II button cannot unpause it.
    static bool isFrozen;

    public static void Freeze(bool frozen)
    {
        isFrozen = frozen;
        IsPaused = frozen;
        Time.timeScale = frozen ? 0f : 1f;
        if (AudioManager.Instance != null) AudioManager.Instance.SetPaused(frozen);
    }

    void Start()
    {
        SetPaused(false);
    }

    void Update()
    {
        if (isFrozen) return;
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            SetPaused(!IsPaused);
    }

    public void Pause()
    {
        if (!isFrozen) SetPaused(true);
    }
    public void Resume()  => SetPaused(false);

    public void Restart()
    {
        SetPaused(false);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ToMenu()
    {
        SetPaused(false);
        LevelFlow.ToMenu();
    }

    void SetPaused(bool shouldPause)
    {
        if (shouldPause) SaveSystem.Save();
        IsPaused = shouldPause;
        Time.timeScale = shouldPause ? 0f : 1f;
        if (AudioManager.Instance != null) AudioManager.Instance.SetPaused(shouldPause);

        if (pausePanel != null) pausePanel.SetActive(shouldPause);
        if (pauseButton != null) pauseButton.SetActive(!shouldPause);
        if (hideWhilePaused == null) return;
        foreach (GameObject go in hideWhilePaused)
            if (go != null) go.SetActive(!shouldPause);
    }

    void OnDestroy()
    {
        isFrozen = false;
        IsPaused = false;
        Time.timeScale = 1f;
    }
}
