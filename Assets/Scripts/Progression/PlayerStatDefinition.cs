using UnityEngine;

[CreateAssetMenu(fileName = "NewStat", menuName = "Progression/Stat Definition")]
public class PlayerStatDefinition : ScriptableObject
{
    [Header("Stat Bilgileri")]
    [SerializeField] private StatType statType;
    [SerializeField] private float baseValue = 100f;
    [SerializeField] private float upgradeAmount = 50f;
    [SerializeField] private int maxUpgrades = 2;

    [Header("XP Maliyeti")]
    [SerializeField] private int upgradeCost = 1;

    public StatType StatType => statType;
    public float BaseValue => baseValue;
    public float UpgradeAmount => upgradeAmount;
    public int MaxUpgrades => maxUpgrades;
    public int UpgradeCost => upgradeCost;
}
