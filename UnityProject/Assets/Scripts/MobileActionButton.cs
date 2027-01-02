using UnityEngine;
using UnityEngine.EventSystems;

public sealed class MobileActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum Action { Sprint, Jump, Crouch, Prone, Fire, Aim, Reload }
    [SerializeField] Action action;
    public void Configure(Action value) => action = value;

    public void OnPointerDown(PointerEventData eventData)
    {
        if (action == Action.Sprint) MobileInputState.SprintHeld = true;
        if (action == Action.Jump) MobileInputState.JumpPressed = true;
        if (action == Action.Crouch) MobileInputState.CrouchPressed = true;
        if (action == Action.Prone) MobileInputState.PronePressed = true;
        if (action == Action.Fire) CombatInputState.FireHeld = true;
        if (action == Action.Aim) CombatInputState.AimHeld = true;
        if (action == Action.Reload) CombatInputState.ReloadPressed = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (action == Action.Sprint) MobileInputState.SprintHeld = false;
        if (action == Action.Fire) CombatInputState.FireHeld = false;
        if (action == Action.Aim) CombatInputState.AimHeld = false;
    }
}
