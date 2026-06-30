/// <summary>
/// Stub interface used by quest rewards to unlock skills.
/// Any real skill system must provide a component implementing this interface.
/// </summary>
public interface ISkillSystem
{
    /// <summary>
    /// Unlocks the skill with the given identifier.
    /// </summary>
    void UnlockSkill(string skillId);

    /// <summary>
    /// Returns whether the skill with the given identifier has already been unlocked.
    /// </summary>
    bool IsSkillUnlocked(string skillId);
}
