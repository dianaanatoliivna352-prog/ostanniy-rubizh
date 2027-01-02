using UnityEngine;
using UnityEngine.UI;
using OstanniyRubizh.Localization;

public sealed class CombatHud : MonoBehaviour
{
    [SerializeField] ThirdPersonWeapon weapon;
    [SerializeField] CombatantHealth playerHealth;
    Text ammoText;
    Text reloadText;
    Text healthText;
    Text weaponMasteryText;
    Text crosshairText;
    Image healthBarFill;

    void Awake()
    {
        ammoText = MakeText("Ammo", new Vector2(.80f,.035f), new Vector2(.98f,.12f), 30, TextAnchor.MiddleRight);
        reloadText = MakeText("Reload_Status", new Vector2(.72f,.13f), new Vector2(.98f,.20f), 20, TextAnchor.MiddleRight);
        healthText = MakeText("Player_Health", new Vector2(.025f,.88f), new Vector2(.25f,.97f), 28, TextAnchor.MiddleLeft);
        weaponMasteryText = MakeText("Weapon_Mastery", new Vector2(.025f,.81f), new Vector2(.42f,.88f), 19, TextAnchor.MiddleLeft);

        GameObject healthBar = new GameObject("Health_Bar_Background", typeof(RectTransform), typeof(Image));
        healthBar.transform.SetParent(transform, false);
        RectTransform barRect = healthBar.GetComponent<RectTransform>();
        barRect.anchorMin = new Vector2(.025f,.855f);
        barRect.anchorMax = new Vector2(.25f,.875f);
        barRect.offsetMin = Vector2.zero;
        barRect.offsetMax = Vector2.zero;
        healthBar.GetComponent<Image>().color = new Color(.025f,.035f,.04f,.78f);

        GameObject fill = new GameObject("Health_Bar_Fill", typeof(RectTransform), typeof(Image));
        fill.transform.SetParent(healthBar.transform, false);
        RectTransform fillRect = fill.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = new Vector2(2,2);
        fillRect.offsetMax = new Vector2(-2,-2);
        healthBarFill = fill.GetComponent<Image>();
        healthBarFill.type = Image.Type.Filled;
        healthBarFill.fillMethod = Image.FillMethod.Horizontal;
        healthBarFill.fillOrigin = (int)Image.OriginHorizontal.Left;
        healthBarFill.color = new Color(.18f,.82f,.38f,1f);

        GameObject crosshair = new GameObject("Crosshair", typeof(RectTransform), typeof(Text));
        crosshair.transform.SetParent(transform, false);
        RectTransform rect = crosshair.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(.48f,.48f); rect.anchorMax = new Vector2(.52f,.52f);
        rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        crosshairText = crosshair.GetComponent<Text>();
        crosshairText.text = "+"; crosshairText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        crosshairText.fontSize = 34; crosshairText.alignment = TextAnchor.MiddleCenter; crosshairText.color = Color.white;
        crosshairText.raycastTarget = false;
    }

    Text MakeText(string name, Vector2 min, Vector2 max, int size, TextAnchor align)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(transform, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = min; rect.anchorMax = max; rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        Text text = go.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = size; text.alignment = align; text.color = Color.white;
        text.raycastTarget = false;
        return text;
    }

    string L(string key, string fallback)
    {
        return LocalizationManager.Instance ? LocalizationManager.Instance.Get(key) : fallback;
    }

    void Update()
    {
        bool touch = Application.isMobilePlatform || MobileInputState.IsTouchMode;
        bool aiming = touch ? CombatInputState.AimHeld : Input.GetMouseButton(1);
        if (crosshairText)
        {
            crosshairText.text = aiming ? "·" : "+";
            crosshairText.fontSize = aiming ? 24 : 34;
            crosshairText.color = aiming ? new Color(1f, 1f, 1f, .82f) : Color.white;
        }
        if (!weapon) weapon = FindObjectOfType<ThirdPersonWeapon>();
        if (!playerHealth) 
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player) playerHealth = player.GetComponent<CombatantHealth>();
        }
        if (weapon)
        {
            ammoText.text = weapon.Magazine + " / " + weapon.ReserveAmmo;
            ammoText.color = weapon.Magazine <= 5
                ? new Color(1f, .28f, .22f, 1f)
                : weapon.ReserveAmmo <= 0
                    ? new Color(1f, .68f, .22f, 1f)
                    : Color.white;
            reloadText.text = weapon.IsReloading ? L("hud.reload", "RELOADING...") :
                weapon.Magazine == 0 && weapon.ReserveAmmo == 0 ? L("hud.no_ammo", "NO AMMO") : "";
            var item = weapon.EquippedItem;
            if (item != null)
            {
                string tier = L("arsenal.tier." + weapon.EquippedEvolution.ToString().ToLowerInvariant(),
                    OstanniyRubizh.Progression.WeaponProgression.GetTierName(weapon.EquippedEvolution));
                int total = weapon.WeaponEliminations;
                int remaining = weapon.EliminationsToNextTier;
                weaponMasteryText.text = item.Name + "  •  " + tier + "  •  " + total + " " +
                    L("hud.eliminations", "усунень") +
                    (remaining > 0 ? "  •  " + L("hud.next_level", "ще {0} до наступного рівня").Replace("{0}", remaining.ToString()) :
                    "  •  " + L("hud.max_level", "МАКСИМУМ"));
            }
        }
        if (playerHealth)
        {
            float healthRatio = playerHealth.Maximum > 0f
                ? Mathf.Clamp01(playerHealth.Current / playerHealth.Maximum) : 0f;
            healthText.text = "HP  " + Mathf.CeilToInt(playerHealth.Current) + " / " + Mathf.CeilToInt(playerHealth.Maximum);
            healthText.color = healthRatio <= .25f
                ? new Color(1f, .28f, .22f, 1f)
                : healthRatio <= .5f
                    ? new Color(1f, .72f, .25f, 1f)
                    : Color.white;
            if (healthBarFill)
            {
                healthBarFill.fillAmount = healthRatio;
                healthBarFill.color = healthRatio <= .25f
                    ? new Color(1f,.2f,.16f,1f)
                    : healthRatio <= .5f
                        ? new Color(1f,.65f,.18f,1f)
                        : new Color(.18f,.82f,.38f,1f);
            }
        }
        else
        {
            healthText.text = "HP  --";
            if (healthBarFill) healthBarFill.fillAmount = 0f;
        }
    }
}
