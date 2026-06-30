using UnityEngine;
using Yarn.Unity;

public class DialogStarter : MonoBehaviour
{
    [SerializeField] private string dialogName;
    [SerializeField] private bool isFinish;
    [SerializeField] private DialogueRunner dialogue;

    private IControllable controllable;
    private StatsPanelViewModel statsPanelViewModel;
    private SettingsPanelViewModel settingsPanelViewModel;

    private void Start()
    {
        if (dialogue == null) dialogue = FindFirstObjectByType<DialogueRunner>();

        var playerControl = FindFirstObjectByType<PlayerControl>();
        if (playerControl != null) controllable = playerControl;

        statsPanelViewModel = FindFirstObjectByType<StatsPanelViewModel>();
        settingsPanelViewModel = FindFirstObjectByType<SettingsPanelViewModel>();
    }

    public void TriggerDialogue()
    {
        if (isFinish) return;
        if (dialogue == null) dialogue = FindFirstObjectByType<DialogueRunner>();
        isFinish = true;

        BeginDialogue();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isFinish) return;

        if (collision.gameObject.TryGetComponent<IControllable>(out var component))
        {
            isFinish = true;
            controllable = component;

            BeginDialogue();
        }
    }

    private void BeginDialogue()
    {
        statsPanelViewModel?.ForceClose();
        settingsPanelViewModel?.ForceClose();

        controllable?.ControlChange(false);
        dialogue.onDialogueComplete.AddListener(OnDialogueEnded);

        dialogue.StartDialogue(dialogName);
    }

    private void OnDialogueEnded()
    {
        controllable?.ControlChange(true);
        dialogue.onDialogueComplete.RemoveListener(OnDialogueEnded);
    }
}
