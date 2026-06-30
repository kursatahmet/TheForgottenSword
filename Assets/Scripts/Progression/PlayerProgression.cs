using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerProgression : MonoBehaviour
{
    [Header("Stat Definitions")]
    [SerializeField] private PlayerStatDefinition[] statDefinitions;

    [Header("XP Settings")]
    [SerializeField] private int startingXP = 0;

    [Header("Sound")]
    [Tooltip("Sound effect played when a stat is successfully upgraded.")]
    [SerializeField] private EffectData statUpgradeEffect;

    private const string XPPrefKey = "PlayerProgression_XP";
    private const string UpgradePrefKeyPrefix = "PlayerProgression_Upgrade_";
    private const string ResetSceneName = "TutorialScene";

    private int currentXP;
    private Dictionary<StatType, int> upgradeCount = new();

    /// <summary>
    /// Fired when a stat is upgraded. (StatType, new total value)
    /// </summary>
    public event Action<StatType, float> OnStatUpgraded;

    /// <summary>
    /// Fired when a stat reaches its maximum. (StatType)
    /// </summary>
    public event Action<StatType> OnStatMaxed;

    /// <summary>
    /// Fired when XP changes. (new XP amount)
    /// </summary>
    public event Action<int> OnXPChanged;

    public int CurrentXP => currentXP;

    private void Awake()
    {
        if (SceneManager.GetActiveScene().name == ResetSceneName)
            ClearSavedState();

        currentXP = PlayerPrefs.HasKey(XPPrefKey) ? PlayerPrefs.GetInt(XPPrefKey) : startingXP;

        foreach (var def in statDefinitions)
        {
            string key = UpgradePrefKeyPrefix + def.StatType;
            upgradeCount[def.StatType] = PlayerPrefs.HasKey(key) ? PlayerPrefs.GetInt(key) : 0;
        }
    }

    /// <summary>
    /// Deletes the XP and stat upgrade data from PlayerPrefs.
    /// Used to reset progress when the game starts from the TutorialScene (even if OnApplicationQuit did not
    /// run in the previous session, e.g. the process was killed instead of Stop in the Editor, or on a crash).
    /// </summary>
    private void ClearSavedState()
    {
        PlayerPrefs.DeleteKey(XPPrefKey);
        foreach (var def in statDefinitions)
            PlayerPrefs.DeleteKey(UpgradePrefKeyPrefix + def.StatType);
        PlayerPrefs.Save();
    }

    private void OnApplicationQuit()
    {
        ClearSavedState();
    }

    /// <summary>
    /// Writes the current XP and stat upgrades to PlayerPrefs so they carry across scene transitions.
    /// </summary>
    private void SaveState()
    {
        PlayerPrefs.SetInt(XPPrefKey, currentXP);
        foreach (var kvp in upgradeCount)
            PlayerPrefs.SetInt(UpgradePrefKeyPrefix + kvp.Key, kvp.Value);
        PlayerPrefs.Save();
    }

    /// <summary>
    /// Gives XP to the player.
    /// </summary>
    public void AddXP(int amount)
    {
        currentXP += amount;
        OnXPChanged?.Invoke(currentXP);
        SaveState();
    }

    /// <summary>
    /// Upgrades the given stat by one tier. Returns true on success.
    /// </summary>
    public bool UpgradeStat(StatType type)
    {
        var def = GetDefinition(type);
        if (def == null) return false;

        upgradeCount.TryGetValue(type, out int current);
        if (current >= def.MaxUpgrades) return false;
        if (currentXP < def.UpgradeCost) return false;

        currentXP -= def.UpgradeCost;
        upgradeCount[type] = current + 1;

        float newValue = GetStatValue(type);
        OnXPChanged?.Invoke(currentXP);
        OnStatUpgraded?.Invoke(type, newValue);

        if (statUpgradeEffect != null && EffectManager.Instance != null)
            EffectManager.Instance.PlayEffect(statUpgradeEffect, transform.position);

        SaveState();

        if (current + 1 >= def.MaxUpgrades)
            OnStatMaxed?.Invoke(type);

        return true;
    }

    /// <summary>
    /// Returns the current total value of the given stat (base + upgrades).
    /// </summary>
    public float GetStatValue(StatType type)
    {
        var def = GetDefinition(type);
        if (def == null) return 0f;

        upgradeCount.TryGetValue(type, out int count);
        return def.BaseValue + (count * def.UpgradeAmount);
    }

    /// <summary>
    /// Returns the current upgrade count of the given stat.
    /// </summary>
    public int GetUpgradeCount(StatType type)
    {
        return upgradeCount.TryGetValue(type, out int count) ? count : 0;
    }

    /// <summary>
    /// Has the given stat reached its maximum?
    /// </summary>
    public bool IsStatMaxed(StatType type)
    {
        var def = GetDefinition(type);
        if (def == null) return false;
        upgradeCount.TryGetValue(type, out int count);
        return count >= def.MaxUpgrades;
    }

    /// <summary>
    /// Is there enough XP to upgrade the stat?
    /// </summary>
    public bool CanUpgrade(StatType type)
    {
        var def = GetDefinition(type);
        if (def == null) return false;
        upgradeCount.TryGetValue(type, out int count);
        return currentXP >= def.UpgradeCost && count < def.MaxUpgrades;
    }

    /// <summary>
    /// Returns the XP amount required to upgrade the given stat by one tier.
    /// </summary>
    public int GetUpgradeCost(StatType type)
    {
        var def = GetDefinition(type);
        return def != null ? def.UpgradeCost : 0;
    }

    /// <summary>
    /// Returns the bonus value for the given stat (coming only from upgrades).
    /// </summary>
    public float GetStatBonus(StatType type)
    {
        var def = GetDefinition(type);
        if (def == null) return 0f;
        upgradeCount.TryGetValue(type, out int count);
        return count * def.UpgradeAmount;
    }

    private PlayerStatDefinition GetDefinition(StatType type)
    {
        foreach (var def in statDefinitions)
        {
            if (def.StatType == type)
                return def;
        }
        return null;
    }
}
