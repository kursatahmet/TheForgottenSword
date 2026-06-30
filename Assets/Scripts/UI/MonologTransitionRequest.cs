using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Static carrier that passes the Yarn node to play and the destination scene
/// across the scene-load boundary into the shared "MonologTransition" scene.
/// </summary>
public static class MonologTransitionRequest
{
    private const string MonologSceneName = "MonologTransition";

    public static string NodeName { get; private set; }
    public static string NextSceneName { get; private set; }

    public static void Begin(string nodeName, string nextSceneName)
    {
        NodeName = nodeName;
        NextSceneName = nextSceneName;

        if (LoadingScreenManager.Instance != null)
            LoadingScreenManager.Instance.LoadScene(MonologSceneName);
        else
            SceneManager.LoadScene(MonologSceneName);
    }
}
