using UnityEngine;

/// <summary>
/// Quest reward that triggers a scene transition by raising a GameEventSO.
/// The actual scene loading is handled by a separate SceneLoader / GameEventListenerMono,
/// keeping QuestManager decoupled from SceneManagement.
/// </summary>
[CreateAssetMenu(fileName = "SceneRewardSO", menuName = "Question/Rewards/Scene Reward")]
public class SceneRewardSO : QuestRewardSO
{
    [Header("Scene Transition Event")]
    [Tooltip("GameEventSO raised to trigger the scene transition.")]
    [SerializeField] private GameEventSO sceneTransitionEvent;

    [Tooltip("Scene identifier passed as event data.")]
    [SerializeField] private string sceneId;

    public override void Grant(GameObject player)
    {
        if (sceneTransitionEvent == null)
        {
            Debug.LogError($"[{name}] Cannot grant SceneReward: sceneTransitionEvent is not assigned.");
            return;
        }
        sceneTransitionEvent.Raise(sceneId);
    }
}
