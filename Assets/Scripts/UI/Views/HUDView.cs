using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUDView : MonoBehaviour
{
    [Header("ViewModel")]
    [SerializeField] private HUDViewModel viewModel;

    [Header("Health Bar")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TMP_Text healthText;

    [Header("Stamina Bar")]
    [SerializeField] private Slider staminaSlider;
    [SerializeField] private TMP_Text staminaText;

    [Header("XP")]
    [SerializeField] private TMP_Text xpText;

    private void OnEnable()
    {
        if (viewModel == null) return;

        viewModel.OnHealthChanged += UpdateHealth;
        viewModel.OnStaminaChanged += UpdateStamina;
        viewModel.OnXPChanged += UpdateXP;
    }

    private void OnDisable()
    {
        if (viewModel == null) return;

        viewModel.OnHealthChanged -= UpdateHealth;
        viewModel.OnStaminaChanged -= UpdateStamina;
        viewModel.OnXPChanged -= UpdateXP;
    }

    private void UpdateHealth(float current, float max)
    {
        if (healthSlider != null)
            healthSlider.value = max > 0 ? current / max : 0f;

        if (healthText != null)
            healthText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
    }

    private void UpdateStamina(float current, float max)
    {
        if (staminaSlider != null)
            staminaSlider.value = max > 0 ? current / max : 0f;

        if (staminaText != null)
            staminaText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(max)}";
    }

    private void UpdateXP(int xp)
    {
        if (xpText != null)
            xpText.text = $"XP: {xp}";
    }
}
