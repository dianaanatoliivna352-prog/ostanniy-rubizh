using UnityEngine;
using UnityEngine.UI;

/// <summary>Lightweight top-down minimap and heading strip for the local demo.</summary>
[RequireComponent(typeof(Canvas))]
public sealed class TacticalHudMap : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float mapRange = 85f;
    Camera mapCamera;
    RenderTexture mapTexture;
    RawImage mapImage;
    Text compassText;

    void Awake()
    {
        Canvas canvas = GetComponent<Canvas>();
        if (!target)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player) target = player.transform;
        }

        GameObject mapRoot = new GameObject("Tactical_Minimap", typeof(RectTransform), typeof(Image));
        mapRoot.transform.SetParent(transform, false);
        RectTransform rootRect = mapRoot.GetComponent<RectTransform>();
        rootRect.anchorMin = new Vector2(.025f, .68f);
        rootRect.anchorMax = new Vector2(.19f, .96f);
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;
        Image backing = mapRoot.GetComponent<Image>();
        backing.color = new Color(.035f, .055f, .05f, .88f);
        backing.raycastTarget = false;

        GameObject imageObject = new GameObject("Map_View", typeof(RectTransform), typeof(RawImage));
        imageObject.transform.SetParent(mapRoot.transform, false);
        RectTransform imageRect = imageObject.GetComponent<RectTransform>();
        imageRect.anchorMin = new Vector2(.035f, .035f);
        imageRect.anchorMax = new Vector2(.965f, .965f);
        imageRect.offsetMin = Vector2.zero;
        imageRect.offsetMax = Vector2.zero;
        mapImage = imageObject.GetComponent<RawImage>();
        mapImage.raycastTarget = false;

        GameObject compassObject = new GameObject("Compass", typeof(RectTransform), typeof(Text));
        compassObject.transform.SetParent(transform, false);
        RectTransform compassRect = compassObject.GetComponent<RectTransform>();
        compassRect.anchorMin = new Vector2(.34f, .91f);
        compassRect.anchorMax = new Vector2(.66f, .98f);
        compassRect.offsetMin = Vector2.zero;
        compassRect.offsetMax = Vector2.zero;
        compassText = compassObject.GetComponent<Text>();
        compassText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        compassText.fontSize = 25;
        compassText.alignment = TextAnchor.MiddleCenter;
        compassText.color = Color.white;
        compassText.raycastTarget = false;

        GameObject cameraObject = new GameObject("Minimap_Camera");
        cameraObject.transform.SetParent(transform, false);
        mapCamera = cameraObject.AddComponent<Camera>();
        mapCamera.orthographic = true;
        mapCamera.orthographicSize = mapRange;
        mapCamera.nearClipPlane = .1f;
        mapCamera.farClipPlane = 180f;
        mapCamera.clearFlags = CameraClearFlags.SolidColor;
        mapCamera.backgroundColor = new Color(.12f, .17f, .14f);
        mapCamera.depth = -5;
        mapCamera.cullingMask = ~0;
        mapCamera.allowHDR = false;
        mapCamera.allowMSAA = false;
        mapTexture = new RenderTexture(256, 256, 16, RenderTextureFormat.ARGB32);
        mapTexture.name = "Greystone_Minimap_RT";
        mapTexture.Create();
        mapCamera.targetTexture = mapTexture;
        mapImage.texture = mapTexture;
    }

    void LateUpdate()
    {
        if (!target)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player) target = player.transform;
        }
        if (target && mapCamera)
        {
            mapCamera.transform.position = target.position + Vector3.up * 95f;
            mapCamera.transform.rotation = Quaternion.Euler(90f, target.eulerAngles.y, 0f);
            compassText.text = Heading(target.eulerAngles.y);
        }
    }

    static string Heading(float angle)
    {
        string[] directions = { "N", "NE", "E", "SE", "S", "SW", "W", "NW" };
        int index = Mathf.RoundToInt(Mathf.Repeat(angle, 360f) / 45f) % 8;
        return directions[index] + "   " + Mathf.RoundToInt(Mathf.Repeat(angle, 360f)) + "°";
    }

    void OnDestroy()
    {
        if (mapCamera) mapCamera.targetTexture = null;
        if (mapTexture)
        {
            mapTexture.Release();
            Destroy(mapTexture);
        }
    }
}
