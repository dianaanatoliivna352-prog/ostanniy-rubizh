using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using OstanniyRubizh.Arsenal;
using OstanniyRubizh.Progression;
using OstanniyRubizh.Localization;

/// <summary>
/// Runtime prototype menu for browsing all 70 catalogue entries and equipping
/// a selected entry. Weapon mastery is earned through eliminations, not bought.
/// This UI does not yet provide distinct 3D weapon models or tactical-item use.
/// </summary>
public sealed class ArsenalMenuBootstrap : MonoBehaviour
{
    ThirdPersonWeapon playerWeapon;
    GameObject panel;
    Text selectedTitle;
    Text selectedDetails;
    Button equipButton;
    int selectedId = 1;
    Font uiFont;
    readonly List<Text> itemRowLabels = new List<Text>();
    Text headingLabel;
    Text openLabel;
    Text closeLabel;
    Text progressionNote;

    void OnEnable() { LocalizationManager.LanguageChanged += RefreshLocalization; }
    void OnDisable() { LocalizationManager.LanguageChanged -= RefreshLocalization; }

    void Awake()
    {
        if (!ArsenalCatalog.ValidateCount())
        {
            Debug.LogError("Arsenal menu was disabled because the catalogue failed validation.");
            enabled = false;
            return;
        }

        uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        playerWeapon = FindObjectOfType<ThirdPersonWeapon>();
        BuildOpenButton();
        BuildPanel();
        SelectItem(ArsenalCatalog.FindById(selectedId));
    }

    void BuildOpenButton()
    {
        Button open = MakeButton(L("arsenal.open", "АРСЕНАЛ"), transform, new Vector2(.025f,.72f), new Vector2(.17f,.80f), 22);
        openLabel = open.GetComponentInChildren<Text>();
        open.onClick.AddListener(() => panel.SetActive(true));
    }

    void BuildPanel()
    {
        panel = new GameObject("Arsenal_Menu_Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(transform, false);
        RectTransform root = panel.GetComponent<RectTransform>();
        root.anchorMin = new Vector2(.12f,.08f);
        root.anchorMax = new Vector2(.88f,.92f);
        root.offsetMin = Vector2.zero;
        root.offsetMax = Vector2.zero;
        Image background = panel.GetComponent<Image>();
        background.color = new Color(.035f,.045f,.055f,.97f);

        headingLabel = MakeText(L("arsenal.title", "АРСЕНАЛ — 70 ПРЕДМЕТІВ"), panel.transform,
            new Vector2(.04f,.89f), new Vector2(.72f,.99f), 30, TextAnchor.MiddleLeft);
        headingLabel.fontStyle = FontStyle.Bold;

        Button close = MakeButton(L("ui.close", "ЗАКРИТИ"), panel.transform,
            new Vector2(.78f,.90f), new Vector2(.97f,.98f), 18);
        closeLabel = close.GetComponentInChildren<Text>();
        close.onClick.AddListener(() => panel.SetActive(false));

        GameObject scrollObject = new GameObject("Item_List", typeof(RectTransform), typeof(Image), typeof(ScrollRect));
        scrollObject.transform.SetParent(panel.transform, false);
        RectTransform scrollRectTransform = scrollObject.GetComponent<RectTransform>();
        scrollRectTransform.anchorMin = new Vector2(.035f,.08f);
        scrollRectTransform.anchorMax = new Vector2(.48f,.87f);
        scrollRectTransform.offsetMin = Vector2.zero;
        scrollRectTransform.offsetMax = Vector2.zero;
        scrollObject.GetComponent<Image>().color = new Color(.08f,.095f,.11f,.95f);

        GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
        viewport.transform.SetParent(scrollObject.transform, false);
        RectTransform viewportRect = viewport.GetComponent<RectTransform>();
        viewportRect.anchorMin = Vector2.zero;
        viewportRect.anchorMax = Vector2.one;
        viewportRect.offsetMin = new Vector2(5,5);
        viewportRect.offsetMax = new Vector2(-5,-5);
        viewport.GetComponent<Image>().color = Color.white;
        viewport.GetComponent<Mask>().showMaskGraphic = false;

        GameObject content = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        content.transform.SetParent(viewport.transform, false);
        RectTransform contentRect = content.GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0,1);
        contentRect.anchorMax = new Vector2(1,1);
        contentRect.pivot = new Vector2(.5f,1);
        contentRect.anchoredPosition = Vector2.zero;
        contentRect.sizeDelta = Vector2.zero;
        VerticalLayoutGroup layout = content.GetComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(8,8,8,8);
        layout.spacing = 5;
        layout.childControlHeight = true;
        layout.childControlWidth = true;
        layout.childForceExpandHeight = false;
        layout.childForceExpandWidth = true;
        ContentSizeFitter fitter = content.GetComponent<ContentSizeFitter>();
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;

        ScrollRect scroll = scrollObject.GetComponent<ScrollRect>();
        scroll.viewport = viewportRect;
        scroll.content = contentRect;
        scroll.horizontal = false;
        scroll.vertical = true;
        scroll.movementType = ScrollRect.MovementType.Clamped;

        foreach (ArsenalItem item in ArsenalCatalog.All)
        {
            ArsenalItem captured = item;
            Button row = MakeButton("", content.transform, Vector2.zero, Vector2.one, 17);
            itemRowLabels.Add(row.GetComponentInChildren<Text>());
            LayoutElement rowLayout = row.gameObject.AddComponent<LayoutElement>();
            rowLayout.minHeight = 58;
            rowLayout.preferredHeight = 58;
            row.onClick.AddListener(() => SelectItem(captured));
        }

        selectedTitle = MakeText("Selected_Title", panel.transform,
            new Vector2(.53f,.72f), new Vector2(.96f,.86f), 28, TextAnchor.MiddleLeft);
        selectedTitle.fontStyle = FontStyle.Bold;
        selectedDetails = MakeText("Selected_Details", panel.transform,
            new Vector2(.53f,.37f), new Vector2(.96f,.70f), 19, TextAnchor.UpperLeft);

        equipButton = MakeButton(L("arsenal.equip", "ОБРАТИ ЗБРОЮ"), panel.transform,
            new Vector2(.60f,.17f), new Vector2(.91f,.28f), 22);
        equipButton.onClick.AddListener(EquipSelected);

        progressionNote = MakeText("Progression_Note", panel.transform,
            new Vector2(.53f,.04f), new Vector2(.96f,.13f), 15, TextAnchor.MiddleLeft);
        progressionNote.color = new Color(.78f,.82f,.86f);

        panel.SetActive(false);
        RefreshLocalization();
    }

    void RefreshLocalization()
    {
        if (headingLabel) headingLabel.text = L("arsenal.title", "АРСЕНАЛ — 70 ПРЕДМЕТІВ");
        if (openLabel) openLabel.text = L("arsenal.open", "АРСЕНАЛ");
        if (closeLabel) closeLabel.text = L("ui.close", "ЗАКРИТИ");
        if (progressionNote) progressionNote.text = L("arsenal.progression", "Рівні відкриваються за усунення: 5 / 15 / 30 / 50. Без купівлі рівнів.");
        int index = 0;
        foreach (ArsenalItem item in ArsenalCatalog.All)
        {
            if (index < itemRowLabels.Count && itemRowLabels[index])
                itemRowLabels[index].text = item.Id.ToString("00") + "  " + item.Name + "   ·   " + CategoryName(item.Category);
            index++;
        }
        SelectItem(ArsenalCatalog.FindById(selectedId));
    }

    void SelectItem(ArsenalItem item)
    {
        if (item == null) return;
        selectedId = item.Id;
        int eliminations = WeaponProgression.GetEliminations(item.Id);
        WeaponEvolution tier = WeaponProgression.GetEvolution(item.Id);
        int remaining = WeaponProgression.GetEliminationsToNextTier(item.Id);
        selectedTitle.text = item.Name + "  ·  " + CategoryName(item.Category);
        selectedDetails.text = L(DescriptionKey(item.Category), item.Description) + "\n\n" + L("arsenal.appearance", "Рівень вигляду:") + " " +
            L("arsenal.tier." + tier.ToString().ToLowerInvariant(), ArsenalCatalog.EvolutionNames[(int)tier]) +
            "\n" + L("arsenal.eliminations", "Усунень цією зброєю:") + " " + eliminations +
            (remaining > 0 ? "\n" + L("arsenal.remaining", "До наступного рівня:") + " " + remaining :
            "\n" + L("arsenal.max_tier", "Досягнуто максимального рівня."));
        equipButton.interactable = item.Category != ArsenalCategory.Tactical;
        equipButton.GetComponentInChildren<Text>().text =
            item.Category == ArsenalCategory.Tactical ? L("arsenal.tactical", "ТАКТИЧНИЙ ПРЕДМЕТ") : L("arsenal.equip", "ОБРАТИ ЗБРОЮ");
    }

    void EquipSelected()
    {
        if (!playerWeapon) playerWeapon = FindObjectOfType<ThirdPersonWeapon>();
        ArsenalItem item = ArsenalCatalog.FindById(selectedId);
        if (playerWeapon && item != null && item.Category != ArsenalCategory.Tactical)
        {
            playerWeapon.EquipWeapon(item.Id);
            panel.SetActive(false);
        }
    }

    Button MakeButton(string caption, Transform parent, Vector2 min, Vector2 max, int fontSize)
    {
        GameObject go = new GameObject("Button_" + caption, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = min; rect.anchorMax = max;
        rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        Image image = go.GetComponent<Image>();
        image.color = new Color(.12f,.16f,.19f,.98f);
        Button button = go.GetComponent<Button>();
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color(.22f,.30f,.34f,1);
        colors.pressedColor = new Color(.30f,.39f,.42f,1);
        button.colors = colors;
        Text label = MakeText("Label", go.transform, Vector2.zero, Vector2.one, fontSize, TextAnchor.MiddleCenter);
        label.text = caption;
        label.resizeTextForBestFit = true;
        label.raycastTarget = false;
        return button;
    }

    Text MakeText(string objectName, Transform parent, Vector2 min, Vector2 max, int size, TextAnchor anchor)
    {
        GameObject go = new GameObject(objectName, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = min; rect.anchorMax = max;
        rect.offsetMin = new Vector2(8,4); rect.offsetMax = new Vector2(-8,-4);
        Text text = go.GetComponent<Text>();
        text.font = uiFont;
        text.fontSize = size;
        text.alignment = anchor;
        text.color = Color.white;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        return text;
    }

    string L(string key, string fallback)
    {
        return LocalizationManager.Instance ? LocalizationManager.Instance.Get(key) : fallback;
    }

    string DescriptionKey(ArsenalCategory category)
    {
        switch (category)
        {
            case ArsenalCategory.AssaultRifle: return "arsenal.desc.assault";
            case ArsenalCategory.SubmachineGun: return "arsenal.desc.smg";
            case ArsenalCategory.SniperRifle: return "arsenal.desc.sniper";
            case ArsenalCategory.MarksmanRifle: return "arsenal.desc.marksman";
            case ArsenalCategory.Shotgun: return "arsenal.desc.shotgun";
            case ArsenalCategory.LightMachineGun: return "arsenal.desc.lmg";
            case ArsenalCategory.Sidearm: return "arsenal.desc.sidearm";
            case ArsenalCategory.Melee: return "arsenal.desc.melee";
            default: return "arsenal.desc.tactical";
        }
    }

    string CategoryName(ArsenalCategory category)
    {
        switch (category)
        {
            case ArsenalCategory.AssaultRifle: return L("arsenal.cat.assault", "Штурмова");
            case ArsenalCategory.SubmachineGun: return L("arsenal.cat.smg", "Пістолет-кулемет");
            case ArsenalCategory.SniperRifle: return L("arsenal.cat.sniper", "Снайперська");
            case ArsenalCategory.MarksmanRifle: return L("arsenal.cat.marksman", "Марксманська");
            case ArsenalCategory.Shotgun: return L("arsenal.cat.shotgun", "Дробовик");
            case ArsenalCategory.LightMachineGun: return L("arsenal.cat.lmg", "Кулемет");
            case ArsenalCategory.Sidearm: return L("arsenal.cat.sidearm", "Пістолет");
            case ArsenalCategory.Melee: return L("arsenal.cat.melee", "Ближній бій");
            default: return L("arsenal.cat.tactical", "Тактичне");
        }
    }
}
