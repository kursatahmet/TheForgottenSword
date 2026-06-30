using UnityEngine;
using UnityEngine.SceneManagement;

public class GameControl : MonoBehaviour
{
    [Header("Intro Monolog")]
    [SerializeField] private string introMonologNode = "baslangic1";
    [SerializeField] private string firstSceneName = "TutorialScene";

    public void GameStart(string SceneName)
    {
        if (LoadingScreenManager.Instance != null)
            LoadingScreenManager.Instance.LoadScene(SceneName);
        else
            SceneManager.LoadScene(SceneName);
    }

    public void GameStartWithIntroMonolog()
    {
        MonologTransitionRequest.Begin(introMonologNode, firstSceneName);
    }

    public void GameClose()
    {
        Application.Quit(); 

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
