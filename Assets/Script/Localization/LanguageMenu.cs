using UnityEngine;
using UnityEngine.UI;

// Settings → three buttons ҚАЗ / РУС / ENG. The chosen one is not clickable, so you see which is on.
public class LanguageMenu : MonoBehaviour
{
    [SerializeField] Button kazakhButton;
    [SerializeField] Button russianButton;
    [SerializeField] Button englishButton;

    void OnEnable()
    {
        Loc.Changed += Refresh;
        Refresh();
    }

    void OnDisable() => Loc.Changed -= Refresh;

    // Buttons pass "kk", "ru" or "en".
    public void SelectLocale(string code)
    {
        Sfx.Play(SoundEvent.UiClick);
        GameLanguage.Select(code);
        Refresh();
    }

    void Refresh()
    {
        string current = GameLanguage.Current;
        SetState(kazakhButton, current != "kk");
        SetState(russianButton, current != "ru");
        SetState(englishButton, current != "en");
    }

    static void SetState(Button button, bool interactable)
    {
        if (button != null) button.interactable = interactable;
    }
}
