using UnityEngine;

/// <summary>
/// Quest reward that unlocks a skill by locating an ISkillSystem component on the player.
/// Has no dependency on QuestManager; the player reference is provided externally via Grant.
/// </summary>
[CreateAssetMenu(fileName = "SkillRewardSO", menuName = "Question/Rewards/Skill Reward")]
public class SkillRewardSO : QuestRewardSO
{
    [Header("Skill Reward")]
    [Tooltip("Skill identifier forwarded to ISkillSystem.UnlockSkill.")]
    [SerializeField] private string skillId;

    public override void Grant(GameObject player)
    {
        if (player == null)
        {
            Debug.LogError($"[{name}] Cannot grant SkillReward: player reference is null.");
            return;
        }
        if (string.IsNullOrEmpty(skillId))
        {
            Debug.LogWarning($"[{name}] SkillRewardSO has no skillId assigned.");
            return;
        }

        // Resolved through the interface; no dependency on the concrete SkillSystem type.
        var skillSystem = player.GetComponent<ISkillSystem>();
        if (skillSystem == null)
        {
            Debug.LogWarning($"[{name}] Player has no ISkillSystem component; could not unlock '{skillId}'.");
            return;
        }
        skillSystem.UnlockSkill(skillId);
    }
}
