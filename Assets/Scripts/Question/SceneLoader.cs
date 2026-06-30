using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;

/// <summary>
/// Loads a scene when called from a GameEventListenerMono UnityEvent response.
/// The scene name is assigned in the Inspector; the GameEventListenerMono on the same
/// GameObject should call LoadScene as its response.
/// </summary>
public class SceneLoader : MonoBehaviour
{
    [Header("Scene Settings")]
    [Tooltip("Name of the scene to load, as it appears in Build Settings.")]
    [SerializeField] private string sceneName;

    [Tooltip("When true, a short delay is added before loading (useful for transition animations).")]
    [SerializeField] private bool withDelay;

    [SerializeField] private float delaySeconds = 0.5f;

    /// <summary>
    /// Entry point to be bound to a GameEventListenerMono.response UnityEvent.
    /// </summary>
    [YarnCommand("loadScene")]
    public void LoadScene()
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError($"[{name}] SceneLoader: sceneName is not assigned.");
            return;
        }

        if (withDelay)
            StartCoroutine(LoadWithDelay());
        else
            LoadSceneNow();
    }

    private void LoadSceneNow()
    {
        if (LoadingScreenManager.Instance != null)
            LoadingScreenManager.Instance.LoadScene(sceneName);
        else
            SceneManager.LoadScene(sceneName);
    }

    private System.Collections.IEnumerator LoadWithDelay()
    {
        yield return new WaitForSeconds(delaySeconds);
        LoadSceneNow();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        LoadScene();
    }
}
