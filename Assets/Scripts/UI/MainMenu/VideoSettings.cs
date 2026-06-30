using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class VideoSettings : MonoBehaviour
{
    private const string ResolutionWidthKey = "ResolutionWidth";
    private const string ResolutionHeightKey = "ResolutionHeight";
    private const string ScreenModeKey = "ScreenMode";

    [Header("UI Elements")]
    public TMP_Dropdown resolutionDropdown;
    public TMP_Dropdown screenModeDropdown; // Our new Screen Mode Dropdown

    // Resolution list deduplicated by width x height (indexed one-to-one with the dropdown).
    private List<Resolution> resolutions;

    void Start()
    {
        // --- RESOLUTION SETTINGS ---
        // Screen.resolutions returns the same resolution as a separate element for each refresh rate (Hz)
        // (e.g. 640x480@60, 640x480@75). Because the dropdown only shows width x height, these would
        // repeat; we deduplicate by width x height and keep the one with the highest Hz for each resolution.
        resolutions = BuildUniqueResolutions(Screen.resolutions);
        resolutionDropdown.ClearOptions();

        int savedWidth = PlayerPrefs.GetInt(ResolutionWidthKey, Screen.currentResolution.width);
        int savedHeight = PlayerPrefs.GetInt(ResolutionHeightKey, Screen.currentResolution.height);

        List<string> options = new List<string>();
        int currentResolutionIndex = 0;

        for (int i = 0; i < resolutions.Count; i++)
        {
            string option = resolutions[i].width + " x " + resolutions[i].height;
            options.Add(option);

            if (resolutions[i].width == savedWidth && resolutions[i].height == savedHeight)
            {
                currentResolutionIndex = i;
            }
        }

        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentResolutionIndex;
        resolutionDropdown.RefreshShownValue();

        // --- SCREEN MODE SETTINGS ---
        int savedScreenMode = PlayerPrefs.GetInt(ScreenModeKey, GetScreenModeIndex(Screen.fullScreenMode));
        screenModeDropdown.value = savedScreenMode;
        screenModeDropdown.RefreshShownValue();

        // Actually apply the saved (or current) settings
        SetScreenMode(savedScreenMode);
        SetResolution(currentResolutionIndex);
    }

    public void SetResolution(int resolutionIndex)
    {
        Resolution resolution = resolutions[resolutionIndex];
        // Only change the resolution, keep the screen mode (fullscreen/windowed) fixed.
        // Also apply the highest refresh rate (Hz) from the deduplicated record.
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreenMode, resolution.refreshRateRatio);
    }

    // Our new Screen Mode method
    public void SetScreenMode(int modeIndex)
    {
        switch (modeIndex)
        {
            case 0: // Fullscreen
                Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
                break;
            case 1: // Windowed Fullscreen (Borderless)
                Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
                break;
            case 2: // Windowed
                Screen.fullScreenMode = FullScreenMode.Windowed;
                break;
        }
    }

    /// <summary> Writes the current (unconfirmed) settings to PlayerPrefs. Bound to the Confirm button. </summary>
    public void SaveSettings()
    {
        if (resolutions == null || resolutions.Count == 0) return;

        Resolution current = resolutions[resolutionDropdown.value];
        PlayerPrefs.SetInt(ResolutionWidthKey, current.width);
        PlayerPrefs.SetInt(ResolutionHeightKey, current.height);
        PlayerPrefs.SetInt(ScreenModeKey, screenModeDropdown.value);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Deduplicates Screen.resolutions by width x height. From the different refresh rate (Hz)
    /// variations of the same resolution, the highest Hz one is kept. Order is preserved.
    /// </summary>
    private static List<Resolution> BuildUniqueResolutions(Resolution[] all)
    {
        var unique = new List<Resolution>();
        var indexByKey = new Dictionary<(int, int), int>();

        foreach (var res in all)
        {
            var key = (res.width, res.height);
            if (indexByKey.TryGetValue(key, out int existing))
            {
                // The same resolution was added before: if a higher Hz one came, replace it.
                if (res.refreshRateRatio.value > unique[existing].refreshRateRatio.value)
                    unique[existing] = res;
            }
            else
            {
                indexByKey[key] = unique.Count;
                unique.Add(res);
            }
        }

        return unique;
    }

    private static int GetScreenModeIndex(FullScreenMode mode)
    {
        switch (mode)
        {
            case FullScreenMode.ExclusiveFullScreen: return 0;
            case FullScreenMode.FullScreenWindow: return 1;
            default: return 2;
        }
    }
}