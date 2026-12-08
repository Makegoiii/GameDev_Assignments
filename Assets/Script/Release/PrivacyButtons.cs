using UnityEngine;

// Settings → "Privacy policy" (opens the web page) and "Privacy options" (Google's consent form).
// The options button is shown only when UMP says it is required (players in the EEA / UK / Switzerland).
public class PrivacyButtons : MonoBehaviour
{
    [SerializeField] GameObject privacyOptionsButton;

    void OnEnable() => Refresh();

    public void OpenPrivacyPolicy()
    {
        Sfx.Play(SoundEvent.UiClick);
        Application.OpenURL(ReleaseLinks.PRIVACY_POLICY_URL);
    }

    public void OpenPrivacyOptions()
    {
        Sfx.Play(SoundEvent.UiClick);
        ConsentFlow.ShowPrivacyOptions(Refresh);
    }

    void Refresh()
    {
        if (privacyOptionsButton != null) privacyOptionsButton.SetActive(ConsentFlow.PrivacyOptionsRequired);
    }
}
