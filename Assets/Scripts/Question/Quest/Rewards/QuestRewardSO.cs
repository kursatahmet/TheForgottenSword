using UnityEngine;

/// <summary>
/// Abstract base ScriptableObject for all quest rewards
/// (e.g. skill unlock, scene transition, item grant).
/// Concrete types implement Grant with their own delivery logic.
/// </summary>
public abstract class QuestRewardSO : ScriptableObject
{
    /// <summary>
    /// Called by QuestManager when the quest is completed; delivers the reward to the player.
    /// </summary>
    /// <param name="player">The player GameObject to receive the reward. May be null; subclasses must guard.</param>
    public abstract void Grant(GameObject player);
}
