using System;
using UnityEngine;
using OstanniyRubizh.Arsenal;
using OstanniyRubizh.Loot;

public sealed class CombatantHealth : MonoBehaviour, IDamageable
{
    public static event Action<string, string, string> EliminationReported;
    [SerializeField] float maxHealth = 100f;
    [SerializeField] bool destroyOnDeath;
    float health;
    bool deathHandled;
    public float Current => health;
    public float Maximum => maxHealth;
    public bool IsAlive => health > 0f;

    void Awake() { health = maxHealth; }

    public void ApplyDamage(float amount) { ApplyDamage(amount, null); }

    public void ApplyDamage(float amount, ThirdPersonWeapon sourceWeapon)
    {
        if (!IsAlive) return;
        health = Mathf.Max(0f, health - Mathf.Max(0f, amount));
        if (health <= 0f && !deathHandled)
        {
            deathHandled = true;
            if (sourceWeapon != null)
            {
                sourceWeapon.RecordElimination();
                EliminationReported?.Invoke(sourceWeapon.gameObject.name, gameObject.name,
                    sourceWeapon.EquippedItem != null ? sourceWeapon.EquippedItem.Name : "Weapon");
                KillBoxVisual.Spawn(transform.position, sourceWeapon.EquippedItem, sourceWeapon.EquippedEvolution);
            }
            if (destroyOnDeath) Destroy(gameObject);
        }
    }

    public void SetDestroyOnDeath(bool value) { destroyOnDeath = value; }

    public void Restore(float amount)
    {
        health = Mathf.Min(maxHealth, health + Mathf.Max(0f, amount));
        if (health > 0f) deathHandled = false;
    }
}
