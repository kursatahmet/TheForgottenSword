using UnityEngine;
using UnityEngine.SceneManagement;
using Yarn.Unity;

/// <summary>
/// Lives in the shared "MonologTransition" scene. Plays the Yarn node and
/// loads the next scene set by MonologTransitionRequest, both supplied by
/// whichever MonologSceneTrigger handed off control.
/// </summary>
public class MonologSceneController : MonoBehaviour
{
    [SerializeField] private DialogueRunner dialogueRunner;

    private void Start()
    {
        if (dialogueRunner == null) dialogueRunner = FindFirstObjectByType<DialogueRunner>();

        dialogueRunner.onDialogueComplete.AddListener(OnMonologEnded);
        dialogueRunner.StartDialogue(MonologTransitionRequest.NodeName);
    }

    private void OnMonologEnded()
    {
        dialogueRunner.onDialogueComplete.RemoveListener(OnMonologEnded);

        string nextScene = MonologTransitionRequest.NextSceneName;
        if (LoadingScreenManager.Instance != null)
            LoadingScreenManager.Instance.LoadScene(nextScene);
        else
            SceneManager.LoadScene(nextScene);
    }
}
