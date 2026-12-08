using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Shown when the player's HP reaches 0. The game is frozen behind it.
// "+1 life (ad)" appears only when a rewarded ad is loaded and the player has not used it on this level yet.
// The life is given ONLY in the reward callback: closing the ad early gives nothing, the screen stays.
public class DeathScreen : MonoBehaviour
{
    const int MAX_REVIVES_PER_LEVEL = 1;
    const int REVIVE_HP = 1;
    const int SORTING_ORDER = 200;
    const float BUTTON_WIDTH = 620f;
    const float BUTTON_HEIGHT = 130f;
    const float BUTTON_GAP = 30f;
    const float TITLE_SIZE = 96f;
    const float BUTTON_TEXT_SIZE = 48f;
    static readonly Vector2 REFERENCE = new Vector2(1920f, 1080f);
    static readonly Color DIM = new Color(0f, 0f, 0f, 0.75f);
    static readonly Color BUTTON_COLOR = new Color(0.15f, 0.15f, 0.18f, 0.95f);
    static readonly Color AD_BUTTON_COLOR = new Color(0.95f, 0.65f, 0.1f, 1f);

    static DeathScreen current;

    Health health;
    GameObject reviveButton;
    int revivesUsed;

    public static bool IsOpen => current != null && current.gameObject.activeSelf;

    public static void Open(Health player)
    {
        if (current == null) current = Build();
        if (IsOpen) return;
        current.health = player;
        current.gameObject.SetActive(true);
        PauseMenu.Freeze(true);
        AdService.LoadMissing();
        current.RefreshReviveButton();
    }

    void Update() => RefreshReviveButton();   // runs at timeScale 0; the ad may finish loading meanwhile

    void OnDestroy()
    {
        if (current == this) current = null;
    }

    void RefreshReviveButton()
    {
        bool canRevive = revivesUsed < MAX_REVIVES_PER_LEVEL && AdService.RewardReady && health != null;
        if (reviveButton.activeSelf != canRevive) reviveButton.SetActive(canRevive);
    }

    void OnReviveClicked()
    {
        Sfx.Play(SoundEvent.UiClick);
        AdService.ShowRewarded(GiveReward);
    }

    void GiveReward()
    {
        if (health == null || !IsOpen) return;
        revivesUsed++;
        Close();
        health.Revive(REVIVE_HP);
    }

    void OnRestartClicked()
    {
        Sfx.Play(SoundEvent.UiClick);
        Close();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnMenuClicked()
    {
        Sfx.Play(SoundEvent.UiClick);
        Close();
        LevelFlow.ToMenu();
    }

    void Close()
    {
        gameObject.SetActive(false);
        PauseMenu.Freeze(false);
    }

    // ---------- UI, built in code like CrosshairHud ----------

    static DeathScreen Build()
    {
        GameObject root = new GameObject("DeathScreen");
        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = SORTING_ORDER;
        CanvasScaler scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = REFERENCE;
        scaler.matchWidthOrHeight = 1f;
        root.AddComponent<GraphicRaycaster>();

        Image dim = Child<Image>(root.transform, "Dim");
        Stretch(dim.rectTransform);
        dim.color = DIM;   // also blocks taps on the HUD behind it

        DeathScreen screen = root.AddComponent<DeathScreen>();
        Text(root.transform, "Title", Loc.Get("msg_you_died", "You died"), TITLE_SIZE, new Vector2(0f, 300f), new Vector2(1400f, 160f));
        screen.reviveButton = MakeButton(root.transform, "Btn_ExtraLife", Loc.Get("btn_extra_life", "+1 life (ad)"), 0, AD_BUTTON_COLOR, screen.OnReviveClicked);
        MakeButton(root.transform, "Btn_Restart", Loc.Get("btn_restart", "Restart"), 1, BUTTON_COLOR, screen.OnRestartClicked);
        MakeButton(root.transform, "Btn_Menu", Loc.Get("btn_menu", "Menu"), 2, BUTTON_COLOR, screen.OnMenuClicked);
        root.SetActive(false);
        return screen;
    }

    static GameObject MakeButton(Transform parent, string name, string label, int row, Color color, UnityEngine.Events.UnityAction onClick)
    {
        Image bg = Child<Image>(parent, name);
        bg.color = color;
        RectTransform r = bg.rectTransform;
        r.sizeDelta = new Vector2(BUTTON_WIDTH, BUTTON_HEIGHT);
        r.anchoredPosition = new Vector2(0f, 100f - row * (BUTTON_HEIGHT + BUTTON_GAP));
        bg.gameObject.AddComponent<Button>().onClick.AddListener(onClick);
        TextMeshProUGUI text = Text(bg.transform, "Label", label, BUTTON_TEXT_SIZE, Vector2.zero, Vector2.zero);
        Stretch(text.rectTransform);
        return bg.gameObject;
    }

    static TextMeshProUGUI Text(Transform parent, string name, string value, float size, Vector2 pos, Vector2 box)
    {
        TextMeshProUGUI t = Child<TextMeshProUGUI>(parent, name);
        t.text = value;
        t.fontSize = size;
        t.alignment = TextAlignmentOptions.Center;
        t.raycastTarget = false;
        t.rectTransform.anchoredPosition = pos;
        t.rectTransform.sizeDelta = box;
        return t;
    }

    static T Child<T>(Transform parent, string name) where T : Component
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.AddComponent<T>();
    }

    static void Stretch(RectTransform r)
    {
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = r.offsetMax = Vector2.zero;
    }
}
