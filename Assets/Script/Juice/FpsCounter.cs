using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FpsCounter : MonoBehaviour
{
    const int SORT_ORDER = 500;
    const int MIN_GOOD_FPS = 30;
    static readonly Vector2 REFERENCE = new Vector2(1920f, 1080f);
    static readonly Vector2 SIZE = new Vector2(300f, 50f);
    static readonly Vector2 TOP_GAP = new Vector2(0f, -6f);
    const float FONT_SIZE = 30f;
    static readonly Color BACKGROUND = new Color(0f, 0f, 0f, 0.45f);
    static readonly Color GOOD = new Color(0.55f, 1f, 0.55f);
    static readonly Color BAD = new Color(1f, 0.45f, 0.4f);
    const string FORMAT = "{0} FPS  |  FX {1}";

    FxSettings settings;
    FxManager manager;
    TextMeshProUGUI label;
    int frames;
    float windowStart;
    int lastFps;

    public void Init(FxSettings s, FxManager m)
    {
        settings = s;
        manager = m;
        BuildUi();
        windowStart = Time.unscaledTime;
        FxManager.Toggled += OnToggled;
    }

    void BuildUi()
    {
        GameObject canvasGo = new GameObject("FpsCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.transform.SetParent(transform, false);
        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = SORT_ORDER;
        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = REFERENCE;
        scaler.matchWidthOrHeight = 1f;

        GameObject box = new GameObject("FpsButton", typeof(RectTransform), typeof(Image), typeof(Button));
        box.transform.SetParent(canvasGo.transform, false);
        RectTransform rt = box.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 1f);
        rt.sizeDelta = SIZE;
        rt.anchoredPosition = TOP_GAP;
        box.GetComponent<Image>().color = BACKGROUND;
        box.GetComponent<Button>().onClick.AddListener(OnTap);

        GameObject textGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        textGo.transform.SetParent(box.transform, false);
        RectTransform trt = textGo.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = trt.offsetMax = Vector2.zero;
        label = textGo.GetComponent<TextMeshProUGUI>();
        label.fontSize = FONT_SIZE;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        Refresh();
    }

    void OnTap()
    {
        Sfx.Play(SoundEvent.UiClick);
        manager.Toggle();
    }

    void OnToggled(bool on) => Refresh();

    void Update()
    {
        frames++;
        float elapsed = Time.unscaledTime - windowStart;
        if (elapsed < settings.fpsRefreshInterval) return;
        lastFps = Mathf.RoundToInt(frames / elapsed);
        frames = 0;
        windowStart = Time.unscaledTime;
        Refresh();
    }

    void Refresh()
    {
        if (label == null) return;
        label.text = string.Format(FORMAT, lastFps, manager.IsOn ? "ON" : "OFF");
        label.color = lastFps >= MIN_GOOD_FPS ? GOOD : BAD;
    }

    void OnDestroy() => FxManager.Toggled -= OnToggled;
}
