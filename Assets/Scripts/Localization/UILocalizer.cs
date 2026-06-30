using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// Automatically translates static UI texts (TMP_Text). Since the game UI is written in English, when the
/// language is Turkish the known English phrases are translated to Turkish from the dictionary; when switching
/// back to English the FIRST seen (English) value of each text is restored. Texts not in the dictionary
/// (health/stat numbers, player name, etc.) are never touched, so dynamic values are not broken.
///
/// There is no need to assign a component/key to each TMP individually: when a scene loads and when the
/// language changes, all TMP_Texts in the scene (including inactive ones) are scanned. Created automatically
/// by LocalizationManager.
/// </summary>
public class UILocalizer : MonoBehaviour
{
    // The first seen (English) original text for each component.
    private readonly Dictionary<TMP_Text, string> originals = new();

    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.OnLanguageChanged += Apply;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.OnLanguageChanged -= Apply;
    }

    private void Start() => Apply();

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Clean up the old scene's destroyed component references.
        Prune();
        Apply();
    }

    /// <summary> Updates all TMP_Texts in the scene according to the active language. </summary>
    public void Apply()
    {
        var manager = LocalizationManager.Instance;
        if (manager == null) return;

        bool toTurkish = manager.CurrentLanguage == LocalizationManager.Turkish;

        // FindObjectsInactive.Include is used to also catch inactive objects.
        var texts = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        foreach (var text in texts)
        {
            if (text == null) continue;

            // Components like TMP_Dropdown / TMP_InputField manage their own texts (selected value,
            // entered text) dynamically. If we touch their caption/item-label TMPs, on a language change
            // we would overwrite them with the cached old/placeholder text and break the selection
            // (e.g. the resolution/language dropdown in settings). So skip them.
            if (IsDynamicFieldText(text)) continue;

            // If we are seeing this component for the first time, store its current (English) value as the original.
            if (!originals.TryGetValue(text, out string original))
            {
                original = text.text;
                originals[text] = original;
            }

            if (toTurkish)
            {
                if (manager.TryGetTurkish(original, out string turkish) && !string.IsNullOrEmpty(turkish))
                    SetIfChanged(text, turkish);
            }
            else
            {
                SetIfChanged(text, original);
            }
        }
    }

    private static void SetIfChanged(TMP_Text text, string value)
    {
        if (text.text != value) text.text = value;
    }

    /// <summary>
    /// Is a TMP_Text part of a field that manages its own text dynamically (TMP_Dropdown caption/item-label
    /// or TMP_InputField)? These texts should not be translated by UILocalizer.
    /// The title labels NEXT TO the dropdown/inputfield (sibling objects) are not affected and continue to
    /// be translated; only texts within the component's own child hierarchy are skipped.
    /// </summary>
    private static bool IsDynamicFieldText(TMP_Text text)
    {
        return text.GetComponentInParent<TMP_Dropdown>(true) != null
            || text.GetComponentInParent<TMP_InputField>(true) != null;
    }

    private void Prune()
    {
        var dead = new List<TMP_Text>();
        foreach (var kvp in originals)
            if (kvp.Key == null) dead.Add(kvp.Key);

        foreach (var key in dead) originals.Remove(key);
    }
}
