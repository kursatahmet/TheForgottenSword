using System;
using System.Collections;
using Reflex.Attributes;
using UnityEngine;

public class DeathPanelViewModel : MonoBehaviour
{
    [Inject] private PlayerHealth playerHealth;

    [Tooltip("Olum animasyonu/DeathRoutine suresiyle eslesmesi gereken gecikme (sn).")]
    [SerializeField] private float showDelay = 2f;

    public event Action OnShowDeathPanel;

    private void OnEnable()
    {
        if (playerHealth != null)
            playerHealth.Dying += HandleDying;
    }

    private void OnDisable()
    {
        if (playerHealth != null)
            playerHealth.Dying -= HandleDying;
    }

    private void HandleDying()
    {
        StartCoroutine(ShowAfterDelay());
    }

    private IEnumerator ShowAfterDelay()
    {
        yield return new WaitForSeconds(showDelay);
        OnShowDeathPanel?.Invoke();
    }
}
