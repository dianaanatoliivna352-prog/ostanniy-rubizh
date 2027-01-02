using System.Collections;
using UnityEngine;

public sealed class ThirdPersonWeapon : MonoBehaviour
{
    [SerializeField] Camera viewCamera;
    [SerializeField] Transform muzzle;
    [SerializeField] float damage = 25f, range = 180f, shotsPerSecond = 8f;
    [SerializeField] int magazineSize = 30, reserveAmmo = 120;
    [SerializeField] float reloadSeconds = 2.1f;
    [SerializeField] LayerMask hitMask = ~0;
    int magazine;
    float nextShot;
    bool reloading;

    public int Magazine => magazine;
    public int ReserveAmmo => reserveAmmo;
    public bool IsReloading => reloading;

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
        if (Physics.Raycast(ray, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
        {
            IDamageable receiver = hit.collider.GetComponentInParent<IDamageable>();
            if (receiver != null) receiver.ApplyDamage(damage);
        }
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
