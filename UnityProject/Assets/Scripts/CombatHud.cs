using UnityEngine;
using UnityEngine.UI;

public sealed class CombatHud : MonoBehaviour
{
    [SerializeField] ThirdPersonWeapon weapon;
    [SerializeField] CombatantHealth playerHealth;
    Text ammoText;
    Text reloadText;
    Text healthText;
    Text weaponMasteryText;
    Text crosshairText;

    void Awake()
    {
        ammoText = MakeText("Ammo", new Vector2(.80f,.035f), new Vector2(.98f,.12f), 30, TextAnchor.MiddleRight);
        reloadText = MakeText("Reload_Status", new Vector2(.72f,.13f), new Vector2(.98f,.20f), 20, TextAnchor.MiddleRight);
        healthText = MakeText("Player_Health", new Vector2(.025f,.88f), new Vector2(.25f,.97f), 28, TextAnchor.MiddleLeft);
        weaponMasteryText = MakeText("Weapon_Mastery", new Vector2(.025f,.81f), new Vector2(.42f,.88f), 19, TextAnchor.MiddleLeft);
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
            reloadText.text = weapon.IsReloading ? "RELOADING..." : "";
            var item = weapon.EquippedItem;
            if (item != null)
            {
                string tier = OstanniyRubizh.Progression.WeaponProgression.GetTierName(weapon.EquippedEvolution);
                int total = weapon.WeaponEliminations;
                int remaining = weapon.EliminationsToNextTier;
                weaponMasteryText.text = item.Name + "  •  " + tier + "  •  " + total + " усунень" +
                    (remaining > 0 ? "  •  ще " + remaining + " до наступного рівня" : "  •  МАКСИМУМ");
            }
        }
        if (playerHealth)
            healthText.text = "HP  " + Mathf.CeilToInt(playerHealth.Current) + " / " + Mathf.CeilToInt(playerHealth.Maximum);
    }
}
