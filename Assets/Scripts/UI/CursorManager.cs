using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary> Uses the same "static helper" pattern as GamePauseManager - ensures the cursor is visible
/// only in menus (StatsPanel/SettingsPanel/DeathPanel/MainMenu) and stays hidden during normal gameplay
/// (level scenes, cinematics, monologues). On every scene load it returns to the default state based on the
/// MenuSceneNames list; when a panel opens Show() is called, and when it closes RestoreDefault() returns to
/// that scene's default (in case others were left open). </summary>
public static class CursorManager
{
    private static readonly HashSet<string> MenuSceneNames = new HashSet<string> { "MainMenu", "Outro" };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Initialize()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        SceneManager.sceneLoaded += HandleSceneLoaded;
        ApplyDefaultForScene(SceneManager.GetActiveScene());
    }

    private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyDefaultForScene(scene);
    }

    private static void ApplyDefaultForScene(Scene scene)
    {
        if (MenuSceneNames.Contains(scene.name))
            Show();
        else
            Hide();
    }

    public static void Show()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public static void Hide()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public static void RestoreDefault()
    {
        ApplyDefaultForScene(SceneManager.GetActiveScene());
    }
}
