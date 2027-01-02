using UnityEngine;
using UnityEngine.UI;
using OstanniyRubizh.Localization;

/// <summary>Compact in-match language switcher; cycles through Auto and all supported languages.</summary>
public sealed class LanguageCycleButton : MonoBehaviour
{
    Text label;
    Button button;
    void Awake()
    {
        GameObject root = new GameObject("Language_Switch", typeof(RectTransform), typeof(Image), typeof(Button));
        root.transform.SetParent(transform, false);
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(.78f, .91f);
        rect.anchorMax = new Vector2(.975f, .985f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        root.GetComponent<Image>().color = new Color(.07f, .10f, .12f, .82f);
        button = root.GetComponent<Button>();
        button.onClick.AddListener(CycleLanguage);

        GameObject textObject = new GameObject("Language_Label", typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(root.transform, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(4, 2);
        textRect.offsetMax = new Vector2(-4, -2);
        label = textObject.GetComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.fontSize = 18;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
        label.raycastTarget = false;
    }

    void OnEnable() { LocalizationManager.LanguageChanged += Refresh; }
    void OnDisable() { LocalizationManager.LanguageChanged -= Refresh; }

    void Start() { Refresh(); }

    void CycleLanguage()
    {
        if (!LocalizationManager.Instance) return;
        int next = ((int)LocalizationManager.Instance.SelectedLanguage + 1) % 18;
        LocalizationManager.Instance.SetLanguage((GameLanguage)next);
        Refresh();
    }

    void Refresh()
    {
        if (!label) return;
        if (!LocalizationManager.Instance)
        {
            label.text = "LANGUAGE";
            return;
        }
        label.text = LocalizationManager.Instance.GetLanguageDisplayName(
            LocalizationManager.Instance.SelectedLanguage);
    }
}
