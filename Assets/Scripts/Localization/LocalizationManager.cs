using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;

/// <summary>
/// The game's single language authority. Persistent (DontDestroyOnLoad), self-creating singleton
/// (in the HitStopManager/QuestManager pattern). Keeps the selected language in PlayerPrefs, sets the
/// LocaleCode of the Yarn dialogue LineProvider on every scene load, and provides the Get(key) translation
/// for dynamic UI texts in code.
/// </summary>
public class LocalizationManager : MonoBehaviour
{
    public const string PlayerPrefsKey = "Language";
    public const string Turkish = "tr";
    public const string English = "en";

    public static LocalizationManager Instance { get; private set; }

    /// <summary> Active language ("tr" / "en"). </summary>
    public string CurrentLanguage { get; private set; } = Turkish;

    /// <summary> Fired whenever the language changes (UILocalizer and settings UIs subscribe). </summary>
    public event Action OnLanguageChanged;

    // key -> (en, tr) : for dynamic texts in code.
    private readonly Dictionary<string, (string en, string tr)> keyTable = new();
    // English source text -> Turkish equivalent : for UILocalizer's automatic scan.
    private readonly Dictionary<string, string> englishToTurkish = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;

        var go = new GameObject("[Localization]");
        go.AddComponent<LocalizationManager>();
        go.AddComponent<UILocalizer>();
        DontDestroyOnLoad(go);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        LoadTable();
        CurrentLanguage = ResolveInitialLanguage();

        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

    private void Start()
    {
        // The opening scene may already be loaded after RuntimeInitialize.
        ApplyLocaleToScene();
    }

    private static string ResolveInitialLanguage()
    {
        string saved = PlayerPrefs.GetString(PlayerPrefsKey, string.Empty);
        if (saved == Turkish || saved == English) return saved;

        // No selection has been made: default based on system language (unknown non-EN -> TR).
        return Application.systemLanguage == SystemLanguage.English ? English : Turkish;
    }

    /// <summary> Called from the settings UI; changes the language, saves it and updates everything. </summary>
    public void SetLanguage(string language)
    {
        if (language != Turkish && language != English) return;
        if (language == CurrentLanguage) return;

        CurrentLanguage = language;
        PlayerPrefs.SetString(PlayerPrefsKey, language);
        PlayerPrefs.Save();

        ApplyLocaleToScene();
        OnLanguageChanged?.Invoke();
    }

    /// <summary> For dynamic texts in code: the active-language equivalent of the given key. </summary>
    public static string Get(string key)
    {
        if (Instance == null || string.IsNullOrEmpty(key)) return key;
        if (!Instance.keyTable.TryGetValue(key, out var pair)) return key;

        string value = Instance.CurrentLanguage == English ? pair.en : pair.tr;
        return string.IsNullOrEmpty(value) ? pair.en : value;
    }

    /// <summary> For UILocalizer: returns the Turkish equivalent of an English source text (null if none). </summary>
    public bool TryGetTurkish(string englishText, out string turkish)
    {
        return englishToTurkish.TryGetValue(englishText, out turkish);
    }

    /// <summary>
    /// Translates a UI text written in English in code (and re-assigned on every draw) to the active language.
    /// When English, returns the text as-is; when Turkish, returns its dictionary equivalent (or itself if none).
    /// Used for components that overwrite the text on every Refresh(), like StatRowView.
    /// </summary>
    public static string Localize(string englishSource)
    {
        if (Instance == null || string.IsNullOrEmpty(englishSource)) return englishSource;
        if (Instance.CurrentLanguage == English) return englishSource;

        return Instance.englishToTurkish.TryGetValue(englishSource, out string tr) && !string.IsNullOrEmpty(tr)
            ? tr
            : englishSource;
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode) => ApplyLocaleToScene();

    /// <summary> Sets the language of the active scene's Yarn LineProvider to the selected language. </summary>
    private void ApplyLocaleToScene()
    {
        // Because DialogueRunner adds the line provider to its own GameObject on first (lazy) access,
        // there may not be a ready BuiltinLocalisedLineProvider component in the scene; accessing the
        // .LineProvider property triggers its creation.
        var runner = FindFirstObjectByType<DialogueRunner>();
        if (runner != null && runner.LineProvider is BuiltinLocalisedLineProvider fromRunner)
        {
            fromRunner.LocaleCode = CurrentLanguage;
            fromRunner.AssetLocaleCode = CurrentLanguage;
            return;
        }

        var provider = FindFirstObjectByType<BuiltinLocalisedLineProvider>();
        if (provider == null) return;

        provider.LocaleCode = CurrentLanguage;
        provider.AssetLocaleCode = CurrentLanguage;
    }

    private void LoadTable()
    {
        var asset = Resources.Load<TextAsset>("Localization/ui_strings");
        if (asset == null)
        {
            Debug.LogWarning("[LocalizationManager] Resources/Localization/ui_strings.csv not found.");
            return;
        }

        var rows = CsvUtility.Parse(asset.text);
        for (int i = 0; i < rows.Count; i++)
        {
            var row = rows[i];
            if (row.Count < 3) continue;

            string key = row[0].Trim();
            string en = row[1];
            string tr = row[2];

            // Skip the header row.
            if (i == 0 && key.Equals("key", StringComparison.OrdinalIgnoreCase)) continue;
            if (string.IsNullOrEmpty(key)) continue;

            keyTable[key] = (en, tr);

            if (!string.IsNullOrEmpty(en) && !englishToTurkish.ContainsKey(en))
                englishToTurkish[en] = tr;
        }
    }
}
