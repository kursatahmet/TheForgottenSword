using UnityEngine;

public class SettingsConfirm : MonoBehaviour
{
    [SerializeField] private AudioSettings audioSettings;
    [SerializeField] private VideoSettings videoSettings;
    [SerializeField] private LanguageSettings languageSettings;

    /// <summary> Bound to the Confirm button's OnClick; saves the current audio/video/language settings to PlayerPrefs. </summary>
    public void OnConfirm()
    {
        if (audioSettings != null)
            audioSettings.SaveSettings();

        if (videoSettings != null)
            videoSettings.SaveSettings();

        if (languageSettings != null)
            languageSettings.SaveSettings();
    }
}
