using UnityEngine;
using TMPro;

public class StatsPanelView : MonoBehaviour
{
    [Header("ViewModel")]
    [SerializeField] private StatsPanelViewModel viewModel;

    [Header("Panel")]
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private MenuManager menuManager;

    [Header("XP Gosterge")]
    [SerializeField] private TMP_Text xpText;

    [Header("Stat Satirlari")]
    [SerializeField] private StatRowView[] statRows;

    private void Awake()
    {
        if (panelRoot != null)
            panelRoot.SetActive(false);
    }

    private void OnEnable()
    {
        if (viewModel == null) return;

        viewModel.OnPanelToggled += HandlePanelToggled;
        viewModel.OnDataChanged += RefreshAll;

        foreach (var row in statRows)
            row.Bind(viewModel);
    }

    private void OnDisable()
    {
        if (viewModel == null) return;

        viewModel.OnPanelToggled -= HandlePanelToggled;
        viewModel.OnDataChanged -= RefreshAll;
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

        if (isOpen)
            RefreshAll();
    }

    private void RefreshAll()
    {
        if (xpText != null)
            xpText.text = $"XP: {viewModel.CurrentXP}";

        foreach (var row in statRows)
            row.Refresh();
    }
}
