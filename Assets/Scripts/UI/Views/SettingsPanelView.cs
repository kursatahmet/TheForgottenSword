using UnityEngine;

public class SettingsPanelView : MonoBehaviour
{
    [Header("ViewModel")]
    [SerializeField] private SettingsPanelViewModel viewModel;

    [Header("Panel")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private MenuManager menuManager;

    private void Awake()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    private void OnEnable()
    {
        if (viewModel == null) return;
        viewModel.OnPanelToggled += HandlePanelToggled;
    }

    private void OnDisable()
    {
        if (viewModel == null) return;
        viewModel.OnPanelToggled -= HandlePanelToggled;
    }

    private void HandlePanelToggled(bool isOpen)
    {
        if (menuManager != null)
        {
            if (isOpen) menuManager.OpenPanel(panelRoot);
            else menuManager.ClosePanel();
        }
        else if (panelRoot != null)
        {
            panelRoot.SetActive(isOpen);

            if (isOpen)
            {
                GamePauseManager.Pause();
                CursorManager.Show();
            }
            else
            {
                GamePauseManager.Resume();
                CursorManager.RestoreDefault();
            }
        }
    }
}
