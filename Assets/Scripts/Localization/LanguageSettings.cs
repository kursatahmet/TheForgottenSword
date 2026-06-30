using System.Collections.Generic;
using UnityEngine;
using TMPro;

/// <summary>
/// Manages the language dropdown in the settings panel (AudioSettings/VideoSettings pattern).
/// Dropdown index 0 = Turkish, 1 = English. SaveSettings(), bound to the Confirm button, applies the
/// selection to LocalizationManager and writes it to PlayerPrefs.
/// </summary>
public class LanguageSettings : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Dropdown languageDropdown;

    private static readonly string[] LanguageCodes = { LocalizationManager.Turkish, LocalizationManager.English };

    private void Start()
    {
        if (languageDropdown == null) return;

        languageDropdown.ClearOptions();
        languageDropdown.AddOptions(new List<string> { "Türkçe", "English" });

        languageDropdown.value = GetCurrentIndex();
        languageDropdown.RefreshShownValue();
    }

    private static int GetCurrentIndex()
    {
        string current = LocalizationManager.Instance != null
            ? LocalizationManager.Instance.CurrentLanguage
            : PlayerPrefs.GetString(LocalizationManager.PlayerPrefsKey, LocalizationManager.Turkish);

        return current == LocalizationManager.English ? 1 : 0;
    }

    /// <summary> Applies and saves the current (unconfirmed) selection. Bound to the Confirm button. </summary>
    public void SaveSettings()
    {
        if (languageDropdown == null) return;

        int index = Mathf.Clamp(languageDropdown.value, 0, LanguageCodes.Length - 1);
        string code = LanguageCodes[index];

        if (LocalizationManager.Instance != null)
        {
            LocalizationManager.Instance.SetLanguage(code);
        }
        else
        {
            PlayerPrefs.SetString(LocalizationManager.PlayerPrefsKey, code);
            PlayerPrefs.Save();
        }
    }
}
