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
    [SerializeField] float reloadSeconds = 2.1f;
    [SerializeField] LayerMask hitMask = ~0;
    [SerializeField] int equippedItemId = 1;
    int magazine;
    float nextShot;
    bool reloading;

    public int Magazine => magazine;
    public int ReserveAmmo => reserveAmmo;
    public bool IsReloading => reloading;
    public ArsenalItem EquippedItem => ArsenalCatalog.FindById(equippedItemId);
    public WeaponEvolution EquippedEvolution => WeaponProgression.GetEvolution(equippedItemId);
    public int WeaponEliminations => WeaponProgression.GetEliminations(equippedItemId);
    public int EliminationsToNextTier => WeaponProgression.GetEliminationsToNextTier(equippedItemId);

    public void EquipWeapon(int itemId)
    {
        if (ArsenalCatalog.FindById(itemId) == null) return;
        equippedItemId = itemId;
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
        ThirdPersonCameraRig cameraRig = viewCamera.GetComponent<ThirdPersonCameraRig>();
        if (cameraRig) cameraRig.AddRecoil(Random.Range(.45f,.8f), Random.Range(-.18f,.18f));
        if (muzzle)
        {
            muzzle.gameObject.SetActive(true);
            CancelInvoke(nameof(HideMuzzle));
            Invoke(nameof(HideMuzzle), .045f);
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
