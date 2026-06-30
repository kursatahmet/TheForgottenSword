using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerInput))]
public class PlayerControl : MonoBehaviour, IControllable
{
    [SerializeField] private PlayerInput input;

    private void Start()
    {
        if (input == null) input = GetComponent<PlayerInput>();
    }

    public void ControlChange(bool isControllable)
    {
        var playerMap = input.actions.FindActionMap("Player");
        if (playerMap == null) return;

        if (isControllable)
            playerMap.Enable();
        else
            playerMap.Disable();
    }
}
