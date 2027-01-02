using System.Collections;
using UnityEngine;
using OstanniyRubizh.Arsenal;
using OstanniyRubizh.Progression;

public sealed class ThirdPersonWeapon : MonoBehaviour
{
    [SerializeField] Camera viewCamera;
    [SerializeField] Transform muzzle;
    [SerializeField] float damage = 25f, range = 180f, shotsPerSecond = 8f;
    [SerializeField] int magazineSize = 30, reserveAmmo = 120;
    [SerializeField, Min(1)] int shotgunPellets = 8;
    [SerializeField, Min(0f)] float shotgunSpread = .055f;
    [SerializeField] float reloadSeconds = 2.1f;
    [SerializeField] LayerMask hitMask = ~0;
    [SerializeField] int equippedItemId = 1;
    int magazine;
    float nextShot;
    bool reloading;

    public int Magazine => magazine;
    public int ReserveAmmo => reserveAmmo;
    public int MagazineCapacity => magazineSize;
    public bool IsReloading => reloading;
    public ArsenalItem EquippedItem => ArsenalCatalog.FindById(equippedItemId);
    public WeaponEvolution EquippedEvolution => WeaponProgression.GetEvolution(equippedItemId);
    public int WeaponEliminations => WeaponProgression.GetEliminations(equippedItemId);
    public int EliminationsToNextTier => WeaponProgression.GetEliminationsToNextTier(equippedItemId);

    public void EquipWeapon(int itemId)
    {
        ArsenalItem item = ArsenalCatalog.FindById(itemId);
        if (item == null || !IsFirearm(item.Category)) return;

        equippedItemId = itemId;
        ApplyWeaponProfile(item.Category);
        magazine = magazineSize;
        reserveAmmo = magazineSize * 4;
        reloading = false;
        StopAllCoroutines();
    }

    static bool IsFirearm(ArsenalCategory category)
    {
        return category == ArsenalCategory.AssaultRifle ||
            category == ArsenalCategory.SubmachineGun ||
            category == ArsenalCategory.SniperRifle ||
            category == ArsenalCategory.MarksmanRifle ||
            category == ArsenalCategory.Shotgun ||
            category == ArsenalCategory.LightMachineGun ||
            category == ArsenalCategory.Sidearm;
    }

    // Prototype balance profiles. Final values need playtesting and balancing.
    void ApplyWeaponProfile(ArsenalCategory category)
    {
        switch (category)
        {
            case ArsenalCategory.AssaultRifle:
                damage = 25f; range = 180f; shotsPerSecond = 8f;
                magazineSize = 30; reloadSeconds = 2.1f; break;
            case ArsenalCategory.SubmachineGun:
                damage = 18f; range = 95f; shotsPerSecond = 12f;
                magazineSize = 35; reloadSeconds = 1.8f; break;
            case ArsenalCategory.SniperRifle:
                damage = 85f; range = 420f; shotsPerSecond = 1f;
                magazineSize = 5; reloadSeconds = 2.8f; break;
            case ArsenalCategory.MarksmanRifle:
                damage = 42f; range = 260f; shotsPerSecond = 3f;
                magazineSize = 10; reloadSeconds = 2.3f; break;
            case ArsenalCategory.Shotgun:
                damage = 12f; range = 32f; shotsPerSecond = 1.2f;
                magazineSize = 6; reloadSeconds = 2.6f; break;
            case ArsenalCategory.LightMachineGun:
                damage = 23f; range = 190f; shotsPerSecond = 9f;
                magazineSize = 60; reloadSeconds = 3.4f; break;
            case ArsenalCategory.Sidearm:
                damage = 24f; range = 75f; shotsPerSecond = 4f;
                magazineSize = 15; reloadSeconds = 1.5f; break;
        }
    }

    // Compatibility entry point: progression, not a caller-provided value,
    // determines the actual tier and therefore the Kill Box appearance.
    public void SetWeaponAppearance(int itemId, WeaponEvolution ignoredRequestedTier)
    {
        EquipWeapon(itemId);
    }

    public bool RecordElimination()
    {
        return WeaponProgression.RecordElimination(equippedItemId);
    }

    void Awake()
    {
        ArsenalItem initial = ArsenalCatalog.FindById(equippedItemId);
        if (initial != null && IsFirearm(initial.Category))
            ApplyWeaponProfile(initial.Category);
        magazine = magazineSize;
        if (!viewCamera) viewCamera = Camera.main;
    }

    void Update()
    {
        bool touch = Application.isMobilePlatform || MobileInputState.IsTouchMode;
        bool fire = touch ? CombatInputState.FireHeld : Input.GetMouseButton(0);
        bool reload = touch ? CombatInputState.ReloadPressed : Input.GetKeyDown(KeyCode.R);
        if (reload)
        {
            CombatInputState.ReloadPressed = false;
            if (!reloading && magazine < magazineSize && reserveAmmo > 0) StartCoroutine(Reload());
        }
        if (fire && !reloading && Time.time >= nextShot) Shoot();
    }

    void Shoot()
    {
        if (magazine <= 0)
        {
            if (reserveAmmo > 0) StartCoroutine(Reload());
            return;
        }
        nextShot = Time.time + 1f / Mathf.Max(1f, shotsPerSecond);
        magazine--;
        if (!viewCamera) viewCamera = Camera.main;
        if (!viewCamera) return;

        Ray ray = viewCamera.ViewportPointToRay(new Vector3(.5f, .5f, 0));
        int pellets = EquippedItem != null && EquippedItem.Category == ArsenalCategory.Shotgun
            ? shotgunPellets : 1;
        for (int i = 0; i < pellets; i++)
        {
            Vector3 direction = ray.direction;
            if (pellets > 1)
            {
                Vector2 spread = Random.insideUnitCircle * shotgunSpread;
                direction = (direction + viewCamera.transform.right * spread.x +
                    viewCamera.transform.up * spread.y).normalized;
            }
            ApplyRayDamage(new Ray(ray.origin, direction));
        }
        ThirdPersonCameraRig cameraRig = viewCamera.GetComponent<ThirdPersonCameraRig>();
        if (cameraRig) cameraRig.AddRecoil(Random.Range(.45f,.8f), Random.Range(-.18f,.18f));
        if (muzzle)
        {
            muzzle.gameObject.SetActive(true);
            CancelInvoke(nameof(HideMuzzle));
            Invoke(nameof(HideMuzzle), .045f);
        }
    }


    void ApplyRayDamage(Ray ray)
    {
        RaycastHit[] hits = Physics.RaycastAll(ray, range, hitMask, QueryTriggerInteraction.Ignore);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        foreach (RaycastHit hit in hits)
        {
            if (hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
            IDamageable receiver = hit.collider.GetComponentInParent<IDamageable>();
            CombatantHealth healthTarget = receiver as CombatantHealth;
            if (healthTarget != null) healthTarget.ApplyDamage(damage, this);
            else if (receiver != null) receiver.ApplyDamage(damage);
            break;
        }
    }

    void HideMuzzle() { if (muzzle) muzzle.gameObject.SetActive(false); }

    IEnumerator Reload()
    {
        reloading = true;
        yield return new WaitForSeconds(reloadSeconds);
        int needed = magazineSize - magazine;
        int loaded = Mathf.Min(needed, reserveAmmo);
        magazine += loaded;
        reserveAmmo -= loaded;
        reloading = false;
    }
}
