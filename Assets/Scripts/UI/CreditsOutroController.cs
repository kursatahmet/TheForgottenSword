using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Sits on the CreditsText object in Outro.unity; called via an Animation Event
/// at the end of CreditsScroll.anim to return to the main menu once credits finish.
/// </summary>
public class CreditsOutroController : MonoBehaviour
{
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    public void OnCreditsFinished()
    {
        if (LoadingScreenManager.Instance != null)
            LoadingScreenManager.Instance.LoadScene(mainMenuSceneName);
        else
            SceneManager.LoadScene(mainMenuSceneName);
    }
}
