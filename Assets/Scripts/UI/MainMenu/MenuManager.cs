using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject[] panels;

    public GameObject CurrentPanel { get; private set; }

    public bool IsAnyPanelOpen => CurrentPanel != null;

    public void OpenPanel(GameObject targetPanel)
    {
        bool wasOpen = CurrentPanel != null;
        bool willOpen = targetPanel != null;

        foreach (GameObject panel in panels)
        {
            if (panel == targetPanel)
            {
                if (!panel.activeSelf) panel.SetActive(true);
            }
            else
            {
                if (panel.activeSelf) panel.SetActive(false);
            }
        }

        CurrentPanel = targetPanel;

        if (willOpen && !wasOpen)
        {
            GamePauseManager.Pause();
            CursorManager.Show();
        }
        else if (!willOpen && wasOpen)
        {
            GamePauseManager.Resume();
            CursorManager.RestoreDefault();
        }
    }

    public void ClosePanel()
    {
        OpenPanel(null);
    }
}
