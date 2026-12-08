using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.Localization;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Puts the release pass into the scenes: Localize String Event on every known UI text,
// and in Settings: language buttons ҚАЗ / РУС / ENG, "Privacy policy", "Privacy options".
public static class ReleaseSceneBuilder
{
    const string MENU_SCENE = "Assets/Main menu.unity";
    static readonly string[] SCENES = { MENU_SCENE, "Assets/Scenes/DataLevel.unity", "Assets/Scenes/Win.unity" };
    const string HUD_PREFAB = "Assets/Prefabs/level/Canvas.prefab";

    // Settings panel, right column (local units of the panel's Content, like Btn_Back 160 × 30).
    const float COLUMN_X = 270f;
    const float LANG_LABEL_Y = 80f;
    const float LANG_ROW_Y = 45f;
    const float LANG_BUTTON_W = 62f;
    const float LANG_GAP = 6f;
    const float PRIVACY_POLICY_Y = 0f;
    const float PRIVACY_OPTIONS_Y = -40f;
    const float WIDE_BUTTON_W = 200f;
    const float ROW_H = 30f;
    const float MIN_AUTO_SIZE = 0.5f;   // auto-size may shrink a long ru / kk text to half its size

    public static void Build(StringTableCollection table)
    {
        LocalizePrefab(HUD_PREFAB, table);
        foreach (string path in SCENES)
        {
            Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            GameObject[] roots = scene.GetRootGameObjects();
            int count = LocalizeTexts(roots, table);
            if (path == MENU_SCENE) AddSettingsControls(scene, table);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[A14-15] {path}: {count} texts localized.");
        }
    }

    static void LocalizePrefab(string path, StringTableCollection table)
    {
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            int count = LocalizeTexts(new[] { root }, table);
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Debug.Log($"[A14-15] {path}: {count} texts localized.");
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    static int LocalizeTexts(GameObject[] roots, StringTableCollection table)
    {
        int count = 0;
        foreach (TMP_Text text in roots.SelectMany(r => r.GetComponentsInChildren<TMP_Text>(true)))
        {
            if (!ReleaseStrings.TryGetSceneKey(text.text, out string key)) continue;
            bool fromPrefab = PrefabUtility.IsPartOfPrefabInstance(text) && text.GetComponent<LocalizeStringEvent>() != null;
            if (fromPrefab) continue;   // already done in the prefab asset
            Localize(text, key, table);
            count++;
        }
        return count;
    }

    static void Localize(TMP_Text text, string key, StringTableCollection table)
    {
        LocalizeStringEvent evt = GetOrAdd<LocalizeStringEvent>(text.gameObject);
        evt.StringReference = new LocalizedString(table.TableCollectionNameReference, key);
        for (int i = evt.OnUpdateString.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(evt.OnUpdateString, i);
        var setText = (UnityAction<string>)Delegate.CreateDelegate(typeof(UnityAction<string>), text, "set_text");
        UnityEventTools.AddPersistentListener(evt.OnUpdateString, setText);

        if (!text.enableAutoSizing)
        {
            text.fontSizeMax = text.fontSize;
            text.fontSizeMin = text.fontSize * MIN_AUTO_SIZE;
            text.enableAutoSizing = true;   // "Продолжить" is longer than "Resume"
        }
        EditorUtility.SetDirty(evt);
        EditorUtility.SetDirty(text);
    }

    static void AddSettingsControls(Scene scene, StringTableCollection table)
    {
        ProfileSettings profile = scene.GetRootGameObjects()
            .SelectMany(g => g.GetComponentsInChildren<ProfileSettings>(true)).FirstOrDefault();
        Transform content = profile != null && profile.volumeSlider != null ? profile.volumeSlider.transform.parent : null;
        Button template = content != null ? content.Find("Btn_Back")?.GetComponent<Button>() : null;
        if (template == null) { Debug.LogError("[A14-15] Main menu: Settings panel or its Btn_Back not found."); return; }

        LanguageMenu language = GetOrAdd<LanguageMenu>(content.gameObject);
        PrivacyButtons privacy = GetOrAdd<PrivacyButtons>(content.gameObject);

        TMP_Text label = MakeButton(template, content, "Lbl_Language", "Language", new Vector2(COLUMN_X, LANG_LABEL_Y), WIDE_BUTTON_W).GetComponentInChildren<TMP_Text>();
        UnityEngine.Object.DestroyImmediate(label.transform.parent.GetComponent<Button>());
        UnityEngine.Object.DestroyImmediate(label.transform.parent.GetComponent<Image>());
        Localize(label, "lbl_language", table);

        string[] names = { "ҚАЗ", "РУС", "ENG" };
        Button[] langButtons = new Button[GameLanguage.CODES.Length];
        for (int i = 0; i < langButtons.Length; i++)
        {
            float x = COLUMN_X + (i - 1) * (LANG_BUTTON_W + LANG_GAP);
            langButtons[i] = MakeButton(template, content, "Btn_Lang_" + GameLanguage.CODES[i], names[i], new Vector2(x, LANG_ROW_Y), LANG_BUTTON_W);
            UnityEventTools.AddStringPersistentListener(langButtons[i].onClick, language.SelectLocale, GameLanguage.CODES[i]);
        }

        Button policy = MakeButton(template, content, "Btn_PrivacyPolicy", "Privacy policy", new Vector2(COLUMN_X, PRIVACY_POLICY_Y), WIDE_BUTTON_W);
        UnityEventTools.AddVoidPersistentListener(policy.onClick, privacy.OpenPrivacyPolicy);
        Localize(policy.GetComponentInChildren<TMP_Text>(true), "btn_privacy_policy", table);

        Button options = MakeButton(template, content, "Btn_PrivacyOptions", "Privacy options", new Vector2(COLUMN_X, PRIVACY_OPTIONS_Y), WIDE_BUTTON_W);
        UnityEventTools.AddVoidPersistentListener(options.onClick, privacy.OpenPrivacyOptions);
        Localize(options.GetComponentInChildren<TMP_Text>(true), "btn_privacy_options", table);

        SetRefs(language, ("kazakhButton", langButtons[0]), ("russianButton", langButtons[1]), ("englishButton", langButtons[2]));
        SetRefs(privacy, ("privacyOptionsButton", options.gameObject));
    }

    // Copy of Btn_Back with a new name, text and position. Re-running the builder replaces the old copy.
    static Button MakeButton(Button template, Transform parent, string name, string text, Vector2 pos, float width)
    {
        Transform old = parent.Find(name);
        if (old != null) UnityEngine.Object.DestroyImmediate(old.gameObject);

        Button button = UnityEngine.Object.Instantiate(template, parent);
        button.name = name;
        for (int i = button.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(button.onClick, i);
        foreach (LocalizeStringEvent e in button.GetComponentsInChildren<LocalizeStringEvent>(true))
            UnityEngine.Object.DestroyImmediate(e);

        RectTransform rt = (RectTransform)button.transform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(width, ROW_H);
        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
        if (label != null) label.text = text;
        return button;
    }

    // Not "??": a missing component can be Unity's fake null, which "??" does not see as null.
    static T GetOrAdd<T>(GameObject go) where T : Component
    {
        T existing = go.GetComponent<T>();
        return existing != null ? existing : go.AddComponent<T>();
    }

    static void SetRefs(UnityEngine.Object target, params (string field, UnityEngine.Object value)[] refs)
    {
        SerializedObject so = new SerializedObject(target);
        foreach (var (field, value) in refs) so.FindProperty(field).objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
