using UnityEngine;
using UnityEngine.UI;

public sealed class WeaponStyleProgression : MonoBehaviour
{
    const string SaveKey = "OR_WeaponStyleLevel";
    [SerializeField, Range(0,5)] int level;
    Transform rifle;
    Text status;
    Text buttonText;
    readonly string[] names = { "СТАНДАРТ", "РІДКІСНИЙ", "ЕПІЧНИЙ", "ЛЕГЕНДАРНИЙ", "МІФІЧНИЙ", "ВАУ • АБСОЛЮТ" };
    public int Level => level;
    public string WeaponDisplayName => "Штурмова гвинтівка";

    void Start()
    {
        level = Mathf.Clamp(PlayerPrefs.GetInt(SaveKey, level),0,5);
        FindRifle();
        BuildUpgradePanel();
        ApplyStyle();
    }

    void FindRifle()
    {
        foreach (Transform item in GetComponentsInChildren<Transform>(true))
            if (item.name == "Rifle_Visual") { rifle = item; break; }
    }

    void BuildUpgradePanel()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (!canvas) return;
        GameObject panel = new GameObject("Weapon_Style_Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(canvas.transform, false);
        RectTransform p = panel.GetComponent<RectTransform>();
        p.anchorMin = new Vector2(.015f,.025f); p.anchorMax = new Vector2(.25f,.18f);
        p.offsetMin = Vector2.zero; p.offsetMax = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(.025f,.04f,.055f,.82f);
        status = MakeText(panel.transform, "Style_Status", new Vector2(.04f,.48f), new Vector2(.96f,.96f), 18, TextAnchor.MiddleCenter);
        GameObject button = new GameObject("Upgrade_Button", typeof(RectTransform), typeof(Image), typeof(Button));
        button.transform.SetParent(panel.transform,false);
        RectTransform b = button.GetComponent<RectTransform>();
        b.anchorMin = new Vector2(.08f,.08f); b.anchorMax = new Vector2(.92f,.46f); b.offsetMin=Vector2.zero; b.offsetMax=Vector2.zero;
        button.GetComponent<Image>().color = new Color(.55f,.32f,.08f,.96f);
        Button click = button.GetComponent<Button>();
        click.onClick.AddListener(Upgrade);
        buttonText = MakeText(button.transform,"Upgrade_Label",Vector2.zero,Vector2.one,17,TextAnchor.MiddleCenter);
        RefreshPanel();
    }

    Text MakeText(Transform parent,string objectName,Vector2 min,Vector2 max,int size,TextAnchor align)
    {
        GameObject go = new GameObject(objectName,typeof(RectTransform),typeof(Text));
        go.transform.SetParent(parent,false);
        RectTransform r=go.GetComponent<RectTransform>(); r.anchorMin=min;r.anchorMax=max;r.offsetMin=Vector2.zero;r.offsetMax=Vector2.zero;
        Text t=go.GetComponent<Text>(); t.font=Resources.GetBuiltinResource<Font>("Arial.ttf");t.fontSize=size;t.alignment=align;t.color=Color.white;t.raycastTarget=false;
        return t;
    }

    public void Upgrade()
    {
        if (level >= 5) return;
        level++;
        PlayerPrefs.SetInt(SaveKey,level); PlayerPrefs.Save();
        ApplyStyle(); RefreshPanel();
    }

    void RefreshPanel()
    {
        if (status) status.text = "ВИГЛЯД ЗБРОЇ: " + names[level];
        if (buttonText) buttonText.text = level >= 5 ? "МАКСИМАЛЬНИЙ РІВЕНЬ" : "ПОКРАЩИТИ ВИГЛЯД  •  " + (level+1) + "/5";
    }

    void ApplyStyle()
    {
        if (!rifle) FindRifle();
        if (!rifle) return;
        Color[] colors = {
            new Color(.10f,.12f,.10f), new Color(.20f,.30f,.20f),
            new Color(.12f,.24f,.38f), new Color(.42f,.30f,.12f),
            new Color(.08f,.09f,.14f), new Color(.55f,.20f,.08f)
        };
        foreach(Renderer renderer in rifle.GetComponentsInChildren<Renderer>(true))
        {
            Material m = new Material(renderer.sharedMaterial);
            m.color = Color.Lerp(m.color,colors[level],.72f);
            renderer.material = m;
        }
        AddAttachment("Style_Optic",PrimitiveType.Cube,new Vector3(0,.10f,.12f),new Vector3(.07f,.08f,.10f),Color.black,level>=1);
        AddAttachment("Style_Rail",PrimitiveType.Cube,new Vector3(-.07f,.04f,.15f),new Vector3(.025f,.025f,.28f),colors[level],level>=2);
        AddAttachment("Style_Mag",PrimitiveType.Cube,new Vector3(0,-.18f,.12f),new Vector3(.07f,.22f,.08f),colors[level],level>=3);
        AddAttachment("Style_Muzzle",PrimitiveType.Cylinder,new Vector3(0,.015f,.53f),new Vector3(.04f,.10f,.04f),colors[level],level>=4);
        AddAttachment("Style_Gold",PrimitiveType.Cube,new Vector3(.06f,.02f,.12f),new Vector3(.015f,.09f,.22f),new Color(1f,.65f,.12f),level>=5);
    }

    void AddAttachment(string partName,PrimitiveType type,Vector3 pos,Vector3 scale,Color color,bool active)
    {
        Transform old=rifle.Find(partName);
        if(old) Destroy(old.gameObject);
        if(!active) return;
        GameObject part=GameObject.CreatePrimitive(type); part.name=partName;part.transform.SetParent(rifle,false);
        part.transform.localPosition=pos;part.transform.localScale=scale;
        Collider c=part.GetComponent<Collider>();if(c) Destroy(c);
        Shader shader=Shader.Find("Universal Render Pipeline/Lit");if(!shader)shader=Shader.Find("Standard");
        Material mat=new Material(shader);mat.color=color;part.GetComponent<Renderer>().material=mat;
    }
}