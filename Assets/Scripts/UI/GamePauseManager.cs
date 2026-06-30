using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary> Keeps a reference counter to prevent Time.timeScale from being reset too early in cases where
/// multiple panels (Settings, Skills, etc.) can open and close independently.
/// Because pauseCount is static it is not reset automatically on scene transitions; a panel/coroutine left
/// open in a scene (e.g. a StatsPanel whose scene changed before it closed, or a CinematicTransitionController
/// intro coroutine interrupted by a scene change) may never reach Resume() and leave the counter permanently
/// above zero - which would keep Time.timeScale locked at 0 in the next scene. Since the pause sources are
/// already destroyed along with their own scene, it is safe to reset the counter on every scene load. </summary>
public static class GamePauseManager
{
    private static int pauseCount;

    public static bool IsPaused => pauseCount > 0;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Initialize()
    {
        pauseCount = 0;
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        pauseCount = 0;
        Time.timeScale = 1f;
    }

    public static void Pause()
    {
        pauseCount++;
        Time.timeScale = 0f;
    }

    public static void Resume()
    {
        pauseCount = Mathf.Max(0, pauseCount - 1);
        if (pauseCount == 0)
            Time.timeScale = 1f;
    }
}
