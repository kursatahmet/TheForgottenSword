using UnityEngine;
using TMPro;

public class HealItemView : MonoBehaviour
{
    [Header("ViewModel")]
    [SerializeField] private HealItemViewModel viewModel;

    [Header("UI")]
    [SerializeField] private TMP_Text chargesText;

    private void OnEnable()
    {
        if (viewModel == null) return;
        viewModel.OnChargesChanged += UpdateCharges;
    }

    private void OnDisable()
    {
        if (viewModel == null) return;
        viewModel.OnChargesChanged -= UpdateCharges;
    }

    private void UpdateCharges(int charges)
    {
        if (chargesText != null)
            chargesText.text = $"x{charges}";
    }
}
