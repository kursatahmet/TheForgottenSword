// View that manages the health bar + name UI shown above the boss's head.
// Expected to be used inside a World Space Canvas (different from the Screen Space pattern in HUDView).

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossHealthBarView : MonoBehaviour
{
    [Header("ViewModel")]
    [SerializeField] private BossHealthBarViewModel viewModel;

    [Header("UI")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private GameObject root;

    private void OnEnable()
    {
        if (viewModel == null) return;

        viewModel.OnHealthChanged += UpdateHealth;
        viewModel.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        if (viewModel == null) return;

        viewModel.OnHealthChanged -= UpdateHealth;
        viewModel.OnDeath -= HandleDeath;
    }

    private void Start()
    {
        if (nameText != null && viewModel != null)
            nameText.text = viewModel.BossName;
    }

    private void UpdateHealth(float current, float max)
    {
        if (healthSlider != null)
            healthSlider.value = max > 0 ? current / max : 0f;
    }

    private void HandleDeath()
    {
        if (root != null)
            root.SetActive(false);
    }
}
