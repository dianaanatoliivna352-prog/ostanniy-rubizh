using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using OstanniyRubizh.Localization;

/// <summary>In-match language picker with a scrollable list of all supported languages.</summary>
public sealed class LanguageCycleButton : MonoBehaviour
{
    Text label;
    GameObject popup;
    Font uiFont;
    readonly Dictionary<GameLanguage, Image> optionBackgrounds = new Dictionary<GameLanguage, Image>();

    void Awake()
    {
        if (!LocalizationManager.Instance)
            new GameObject("LocalizationManager").AddComponent<LocalizationManager>();
        uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        BuildButton();
        BuildPopup();
    }

    void OnEnable() { LocalizationManager.LanguageChanged += Refresh; }
    void OnDisable() { LocalizationManager.LanguageChanged -= Refresh; }

    void Start() { Refresh(); }

    void BuildButton()
    {
        GameObject root = new GameObject("Language_Switch", typeof(RectTransform), typeof(Image), typeof(Button));
        root.transform.SetParent(transform, false);
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(.78f, .91f);
        rect.anchorMax = new Vector2(.975f, .985f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        root.GetComponent<Image>().color = new Color(.07f, .10f, .12f, .9f);
        root.GetComponent<Button>().onClick.AddListener(() => popup.SetActive(!popup.activeSelf));

        GameObject textObject = new GameObject("Language_Label", typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(root.transform, false);
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(4, 2);
        textRect.offsetMax = new Vector2(-4, -2);
        label = textObject.GetComponent<Text>();
        label.font = uiFont;
        label.fontSize = 18;
        label.alignment = TextAnchor.MiddleCenter;
        label.color = Color.white;
        label.raycastTarget = false;
    }

    void BuildPopup()
    {
        popup = new GameObject("Language_Options_Popup", typeof(RectTransform), typeof(Image), typeof(ScrollRect));
        popup.transform.SetParent(transform, false);
        RectTransform root = popup.GetComponent<RectTransform>();
        root.anchorMin = new Vector2(.70f, .42f);
        root.anchorMax = new Vector2(.975f, .90f);
        root.offsetMin = Vector2.zero;
        root.offsetMax = Vector2.zero;
        popup.GetComponent<Image>().color = new Color(.025f, .035f, .045f, .97f);

        GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
        viewport.transform.SetParent(popup.transform, false);
        RectTransform viewportRect = viewport.GetComponent<RectTransform>();
        viewportRect.anchorMin = Vector2.zero;
        viewportRect.anchorMax = Vector2.one;
        viewportRect.offsetMin = new Vector2(4, 4);
        viewportRect.offsetMax = new Vector2(-4, -4);
        viewport.GetComponent<Image>().color = Color.white;
        viewport.GetComponent<Mask>().showMaskGraphic = false;

        GameObject content = new GameObject("Options", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        content.transform.SetParent(viewport.transform, false);
        RectTransform contentRect = content.GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0, 1);
        contentRect.anchorMax = new Vector2(1, 1);
        contentRect.pivot = new Vector2(.5f, 1);
        contentRect.anchoredPosition = Vector2.zero;
        contentRect.sizeDelta = Vector2.zero;

        VerticalLayoutGroup layout = content.GetComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(5, 5, 5, 5);
        layout.spacing = 3;
        layout.childControlHeight = true;
        layout.childControlWidth = true;
        layout.childForceExpandHeight = false;
        layout.childForceExpandWidth = true;
        content.GetComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        ScrollRect scroll = popup.GetComponent<ScrollRect>();
        scroll.viewport = viewportRect;
        scroll.content = contentRect;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;

        AddLanguageOption(content.transform, GameLanguage.Auto);
        foreach (GameLanguage language in LocalizationManager.Instance.Languages)
            AddLanguageOption(content.transform, language);
        popup.SetActive(false);
    }

    void AddLanguageOption(Transform parent, GameLanguage language)
    {
        GameObject row = new GameObject("Language_" + language, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
        row.transform.SetParent(parent, false);
        row.GetComponent<LayoutElement>().preferredHeight = 42;
        Image background = row.GetComponent<Image>();
        background.color = new Color(.11f, .15f, .18f, 1f);
        optionBackgrounds[language] = background;
        Button button = row.GetComponent<Button>();
        button.onClick.AddListener(() =>
        {
            if (LocalizationManager.Instance)
                LocalizationManager.Instance.SetLanguage(language);
            popup.SetActive(false);
            Refresh();
        });

        GameObject textObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
        textObject.transform.SetParent(row.transform, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(10, 2);
        rect.offsetMax = new Vector2(-8, -2);
        Text text = textObject.GetComponent<Text>();
        text.font = uiFont;
        text.fontSize = 17;
        text.alignment = TextAnchor.MiddleLeft;
        text.color = Color.white;
        text.text = LocalizationManager.Instance.GetLanguageDisplayName(language);
        text.raycastTarget = false;
    }

    void Refresh()
    {
        if (!label) return;
        if (!LocalizationManager.Instance)
        {
            label.text = "LANGUAGE";
            return;
        }
        GameLanguage selected = LocalizationManager.Instance.SelectedLanguage;
        label.text = LocalizationManager.Instance.GetLanguageDisplayName(selected);
        foreach (KeyValuePair<GameLanguage, Image> option in optionBackgrounds)
        {
            if (option.Value)
                option.Value.color = option.Key == selected
                    ? new Color(.16f, .34f, .27f, 1f)
                    : new Color(.11f, .15f, .18f, 1f);
        }
    }
}
