using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Canvas))]
public sealed class MobileControlsBootstrap : MonoBehaviour
{
    [SerializeField] Font uiFont;
    Canvas canvas;

    void Awake()
    {
        canvas = GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.enabled = Application.isMobilePlatform;
        CanvasScaler scaler = GetComponent<CanvasScaler>();
        if (!scaler) scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = .5f;
        if (!GetComponent<GraphicRaycaster>()) gameObject.AddComponent<GraphicRaycaster>();
        if (!FindObjectOfType<EventSystem>())
        {
            GameObject events = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        // Transparent right-side drag zone; buttons sit above it.
        GameObject look = Panel("Look_Area", canvas.transform, new Vector2(.43f, 0), new Vector2(1, 1), new Color(1,1,1,.015f));
        look.AddComponent<MobileLookArea>();

        GameObject stick = Panel("Move_Stick", canvas.transform, new Vector2(.055f, .07f), new Vector2(.24f, .36f), new Color(.08f,.10f,.09f,.34f));
        RectTransform stickRect = stick.GetComponent<RectTransform>();
        MobileMoveStick move = stick.AddComponent<MobileMoveStick>();
        Image knob = Panel("Stick_Knob", stick.transform, new Vector2(.5f,.5f), new Vector2(.5f,.5f), new Color(.75f,.80f,.72f,.52f)).GetComponent<Image>();
        RectTransform knobRect = knob.rectTransform;
        knobRect.sizeDelta = new Vector2(82,82);
        move.Configure(stickRect, knobRect);

        Action("PRONE", MobileActionButton.Action.Prone, new Vector2(.65f,.16f), new Vector2(.77f,.29f));
        Action("SPRINT", MobileActionButton.Action.Sprint, new Vector2(.79f,.16f), new Vector2(.91f,.29f));
        Action("JUMP", MobileActionButton.Action.Jump, new Vector2(.88f,.34f), new Vector2(.98f,.48f));
        Action("CROUCH", MobileActionButton.Action.Crouch, new Vector2(.76f,.34f), new Vector2(.87f,.48f));
        Action("FIRE", MobileActionButton.Action.Fire, new Vector2(.87f,.55f), new Vector2(.99f,.76f));
        Action("AIM", MobileActionButton.Action.Aim, new Vector2(.75f,.53f), new Vector2(.85f,.66f));
        Action("RELOAD", MobileActionButton.Action.Reload, new Vector2(.86f,.39f), new Vector2(.98f,.49f));
    }

    void OnApplicationPause(bool paused)
    {
        if (paused) ResetInputState();
    }

    void OnDisable() { ResetInputState(); }

    static void ResetInputState()
    {
        MobileInputState.Reset();
        CombatInputState.Reset();
    }

    GameObject Panel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Color color)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin; rect.anchorMax = anchorMax;
        rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        Image image = go.GetComponent<Image>();
        image.color = color;
        return go;
    }

    void Action(string caption, MobileActionButton.Action action, Vector2 min, Vector2 max)
    {
        GameObject go = Panel(caption + "_Button", canvas.transform, min, max, new Color(.10f,.13f,.11f,.62f));
        go.AddComponent<MobileActionButton>().Configure(action);
        GameObject label = new GameObject("Label", typeof(RectTransform), typeof(Text));
        label.transform.SetParent(go.transform, false);
        RectTransform rect = label.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        Text text = label.GetComponent<Text>();
        text.text = caption; text.alignment = TextAnchor.MiddleCenter;
        text.font = uiFont ? uiFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 24; text.color = Color.white;
        text.raycastTarget = false;
    }
}
