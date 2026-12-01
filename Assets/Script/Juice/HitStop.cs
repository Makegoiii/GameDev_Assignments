using UnityEngine;

public class HitStop : MonoBehaviour
{
    const float NORMAL_TIME = 1f;

    FxSettings settings;
    HitStopTimer timer;
    bool frozen;

    public bool IsFrozen => frozen;

    public void Init(FxSettings s)
    {
        settings = s;
        timer = new HitStopTimer(s.hitStopCooldown, s.hitStopMaxLength);
    }

    public void Request(float seconds)
    {
        if (timer == null || PauseMenu.IsPaused) return;
        bool someoneElseChangedTime = !frozen && !Mathf.Approximately(Time.timeScale, NORMAL_TIME);
        if (someoneElseChangedTime) return;
        if (!timer.Request(Time.unscaledTime, seconds)) return;
        frozen = true;
        Time.timeScale = settings.hitStopTimeScale;
    }

    void Update()
    {
        if (!frozen) return;
        if (PauseMenu.IsPaused)
        {
            frozen = false;
            timer.Cancel();
            return;
        }
        if (!timer.IsFrozen(Time.unscaledTime)) Restore();
    }

    public void Cancel()
    {
        timer?.Cancel();
        Restore();
    }

    void Restore()
    {
        if (!frozen) return;
        frozen = false;
        if (!PauseMenu.IsPaused) Time.timeScale = NORMAL_TIME;
    }

    void OnDisable() => Restore();
}
