using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using OstanniyRubizh.Localization;

public static class KillFeedSystem
{
    public static System.Action<string,string,string,int> OnElimination;
    public static void Report(string killer, string victim, string weapon, int style)
    {
        OnElimination?.Invoke(killer, victim, weapon, style);
    }
}

public sealed class KillFeedHud : MonoBehaviour
{
    readonly List<GameObject> entries = new List<GameObject>();
    Font font;

    void Awake() { font = Resources.GetBuiltinResource<Font>("Arial.ttf"); }
    void OnEnable() { KillFeedSystem.OnElimination += AddEntry; }
    void OnDisable() { KillFeedSystem.OnElimination -= AddEntry; }

    void AddEntry(string killer, string victim, string weapon, int style)
    {
        entries.RemoveAll(entry => entry == null);
        GameObject row = new GameObject("Kill_Feed_Entry", typeof(RectTransform), typeof(Image));
        row.transform.SetParent(transform, false);
        Image bg = row.GetComponent<Image>();
        bg.color = new Color(.025f,.035f,.045f,.78f);
        GameObject label = new GameObject("Text", typeof(RectTransform), typeof(Text));
        label.transform.SetParent(row.transform, false);
        RectTransform tr = label.GetComponent<RectTransform>();
        tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one;
        tr.offsetMin = new Vector2(10,2); tr.offsetMax = new Vector2(-8,-2);
        Text text = label.GetComponent<Text>();
        text.font = font; text.fontSize = 20; text.alignment = TextAnchor.MiddleRight;
        int tier = Mathf.Clamp(style, 0, 4);
        text.color = TierColor(tier);
        string[] tierKeys =
        {
            "arsenal.tier.standard", "arsenal.tier.rare", "arsenal.tier.epic",
            "arsenal.tier.legendary", "arsenal.tier.mythic"
        };
        string tierName = LocalizationManager.Instance
            ? LocalizationManager.Instance.Get(tierKeys[tier])
            : new[] { "Звичайний", "Рідкісний", "Епічний", "Легендарний", "Міфічний" }[tier];
        text.text = Safe(killer) + "  ✦  " + Safe(victim) + "   [" + Safe(weapon) +
            "]  ·  " + tierName;
        entries.Insert(0, row);
        while (entries.Count > 4)
        {
            GameObject oldest = entries[entries.Count - 1];
            entries.RemoveAt(entries.Count - 1);
            if (oldest) Destroy(oldest);
        }
        for (int i = 0; i < entries.Count; i++)
        {
            RectTransform rect = entries[i].GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(.58f, .86f - i * .055f);
            rect.anchorMax = new Vector2(.985f, .91f - i * .055f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
        Destroy(row, 5f);
    }

    static Color TierColor(int tier)
    {
        switch (tier)
        {
            case 1: return new Color(.28f, .82f, .42f, 1f); // Rare
            case 2: return new Color(.28f, .62f, 1f, 1f);   // Epic
            case 3: return new Color(.72f, .38f, .95f, 1f); // Legendary
            case 4: return new Color(1f, .72f, .22f, 1f);   // Mythic
            default: return new Color(.86f, .88f, .9f, 1f);
        }
    }

    static string Safe(string value)
    {
        return string.IsNullOrEmpty(value) ? "?" : value.Replace("<", "").Replace(">", "");
    }
}

public sealed class KillBoxDropper : MonoBehaviour
{
    public static void Drop(Vector3 position, int styleLevel)
    {
        GameObject crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        crate.name = "Elimination_Loot_Box";
        crate.transform.position = position + Vector3.up * .45f;
        crate.transform.localScale = new Vector3(.85f,.65f,.65f);
        Renderer renderer = crate.GetComponent<Renderer>();
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (!shader) shader = Shader.Find("Standard");
        Material material = new Material(shader);
        material.color = styleLevel >= 4 ? new Color(.95f,.58f,.12f) : new Color(.16f,.29f,.34f);
        renderer.material = material;
        GameObject lid = GameObject.CreatePrimitive(PrimitiveType.Cube);
        lid.name = "Crate_Lid";
        lid.transform.SetParent(crate.transform, false);
        lid.transform.localPosition = new Vector3(0,.55f,0);
        lid.transform.localScale = new Vector3(1.04f,.18f,1.04f);
        lid.GetComponent<Renderer>().material = material;
        GameObject beacon = new GameObject("Loot_Beacon");
        beacon.transform.position = crate.transform.position + Vector3.up * 1.25f;
        Light light = beacon.AddComponent<Light>();
        light.type = LightType.Point; light.range = 5f; light.intensity = styleLevel >= 4 ? 4f : 2f;
        light.color = styleLevel >= 4 ? new Color(1f,.55f,.12f) : new Color(.15f,.8f,1f);
        beacon.transform.SetParent(crate.transform, true);
        Destroy(crate, 35f);
    }
}