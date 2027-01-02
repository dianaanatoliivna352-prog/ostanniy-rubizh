using UnityEngine;
using UnityEngine.EventSystems;

public sealed class MobileLookArea : MonoBehaviour, IDragHandler
{
    [SerializeField] float sensitivity = .12f;
    public void OnDrag(PointerEventData eventData)
    {
        MobileInputState.LookDelta += eventData.delta * sensitivity;
    }
}
