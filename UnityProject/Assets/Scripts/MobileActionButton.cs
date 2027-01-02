using UnityEngine;
using UnityEngine.EventSystems;

public sealed class MobileActionButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public enum Action { Sprint, Jump, Crouch }
    [SerializeField] Action action;
    public void Configure(Action value) => action = value;
    public void OnPointerDown(PointerEventData eventData)
    {
        if (action == Action.Sprint) MobileInputState.SprintHeld = true;
        if (action == Action.Jump) MobileInputState.JumpPressed = true;
        if (action == Action.Crouch) MobileInputState.CrouchPressed = true;
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        if (action == Action.Sprint) MobileInputState.SprintHeld = false;
    }
}
