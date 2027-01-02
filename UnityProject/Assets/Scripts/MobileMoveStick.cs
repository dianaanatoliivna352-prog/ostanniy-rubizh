using UnityEngine;
using UnityEngine.EventSystems;

public sealed class MobileMoveStick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    [SerializeField] RectTransform baseArea;
    [SerializeField] RectTransform knob;
    [SerializeField] float radius = 72f;

    public void Configure(RectTransform baseRect, RectTransform knobRect)
    {
        baseArea = baseRect;
        knob = knobRect;
    }

    void Awake()
    {
        if (!baseArea) baseArea = transform as RectTransform;
    }
    public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

    void OnDisable()
    {
        MobileInputState.Move = Vector2.zero;
        if (knob) knob.anchoredPosition = Vector2.zero;
    }
    public void OnDrag(PointerEventData eventData)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(baseArea, eventData.position, eventData.pressEventCamera, out Vector2 local)) return;
        Vector2 clamped = Vector2.ClampMagnitude(local, radius);
        if (knob) knob.anchoredPosition = clamped;
        MobileInputState.Move = clamped / radius;
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        MobileInputState.Move = Vector2.zero;
        if (knob) knob.anchoredPosition = Vector2.zero;
    }
}
