using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StatRowView : MonoBehaviour
{
    [Header("Stat Bilgisi")]
    [SerializeField] private StatType statType;
    [SerializeField] private string displayName;

    [Header("UI Elemanlari")]
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text valueText;
    [SerializeField] private TMP_Text upgradeCountText;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private TMP_Text upgradeButtonText;

    public StatType StatType => statType;

    private StatsPanelViewModel viewModel;

    public void Bind(StatsPanelViewModel vm)
    {
        viewModel = vm;

        if (upgradeButton != null)
            upgradeButton.onClick.AddListener(OnUpgradeClicked);

        Refresh();
    }

    public void Refresh()
    {
        if (viewModel == null) return;

        if (nameText != null)
            nameText.text = LocalizationManager.Localize(displayName);

        if (valueText != null)
            valueText.text = viewModel.GetStatValue(statType).ToString("F0");

        int current = viewModel.GetUpgradeCount(statType);
        bool maxed = viewModel.IsMaxed(statType);

        if (upgradeCountText != null)
            upgradeCountText.text = maxed ? LocalizationManager.Get("stat.max") : string.Format(LocalizationManager.Get("stat.tier"), current);

        if (upgradeButton != null)
            upgradeButton.interactable = viewModel.CanUpgrade(statType);

        if (upgradeButtonText != null)
            upgradeButtonText.text = maxed ? LocalizationManager.Get("stat.max") : string.Format(LocalizationManager.Get("stat.upgrade"), viewModel.GetUpgradeCost(statType));
    }

    private void OnUpgradeClicked()
    {
        if (viewModel == null) return;
        viewModel.RequestUpgrade(statType);
    }

    private void OnDestroy()
    {
        if (upgradeButton != null)
            upgradeButton.onClick.RemoveListener(OnUpgradeClicked);
    }
}
