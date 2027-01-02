using UnityEngine;
using OstanniyRubizh.Arsenal;
using OstanniyRubizh.Loot;

public sealed class CombatantHealth : MonoBehaviour, IDamageable
{
    [SerializeField] float maxHealth = 100f;
    [SerializeField] bool destroyOnDeath;
    float health;
    bool deathHandled;
    public float Current => health;
    public float Maximum => maxHealth;
    public bool IsAlive => health > 0f;

    void Awake()
    {
        maxHealth = IsFinite(maxHealth) ? Mathf.Max(1f, maxHealth) : 100f;
        health = maxHealth;
    }

    static bool IsFinite(float value)
    {
        return !float.IsNaN(value) && !float.IsInfinity(value);
    }

    public void ApplyDamage(float amount) { ApplyDamage(amount, null); }

    public void ApplyDamage(float amount, ThirdPersonWeapon sourceWeapon)
    {
        if (!IsAlive || !IsFinite(amount) || amount <= 0f) return;
        health = Mathf.Max(0f, health - amount);
        if (health <= 0f && !deathHandled)
        {
            deathHandled = true;
            if (sourceWeapon != null)
            {
                sourceWeapon.RecordElimination();
                KillFeedSystem.Report(sourceWeapon.gameObject.name, gameObject.name,
                    sourceWeapon.EquippedItem != null ? sourceWeapon.EquippedItem.Name : "Weapon",
                    (int)sourceWeapon.EquippedEvolution);
                KillBoxVisual.Spawn(transform.position, sourceWeapon.EquippedItem, sourceWeapon.EquippedEvolution);
            }
            if (destroyOnDeath) Destroy(gameObject);
        }
    }

    public void SetDestroyOnDeath(bool value) { destroyOnDeath = value; }

    public void Restore(float amount)
    {
        if (!IsFinite(amount) || amount <= 0f || !IsFinite(health)) return;
        health = Mathf.Min(maxHealth, health + amount);
        if (health > 0f) deathHandled = false;
    }
}
