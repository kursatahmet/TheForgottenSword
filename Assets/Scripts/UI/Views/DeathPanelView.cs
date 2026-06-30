using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathPanelView : MonoBehaviour
{
    [Header("ViewModel")]
    [SerializeField] private DeathPanelViewModel viewModel;

    [Header("Panel")]
    [SerializeField] private GameObject panelRoot;

    [Header("Sahne Ayarlari")]
    [Tooltip("Ana menu sahnesinin Build Settings'teki adi.")]
    [SerializeField] private string mainMenuSceneName;

    private void OnEnable()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);

        if (viewModel != null)
            viewModel.OnShowDeathPanel += Show;
    }

    private void OnDisable()
    {
        if (viewModel != null)
            viewModel.OnShowDeathPanel -= Show;
    }

    private void Show()
    {
        if (panelRoot != null)
            panelRoot.SetActive(true);

        Time.timeScale = 0f;
        CursorManager.Show();
    }

    public void OnRestartButton()
    {
        Time.timeScale = 1f;
        LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnMainMenuButton()
    {
        Time.timeScale = 1f;

        if (string.IsNullOrEmpty(mainMenuSceneName))
        {
            Debug.LogError($"[{name}] DeathPanelView: mainMenuSceneName atanmamis.");
            return;
        }

        LoadScene(mainMenuSceneName);
    }

    private void LoadScene(string sceneName)
    {
        if (LoadingScreenManager.Instance != null)
            LoadingScreenManager.Instance.LoadScene(sceneName);
        else
            SceneManager.LoadScene(sceneName);
    }
}
