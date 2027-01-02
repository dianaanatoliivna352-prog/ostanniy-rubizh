using UnityEngine;

public sealed class TrainingTarget : MonoBehaviour, IDamageable
{
    [SerializeField] float hitPoints = 100f;
    [SerializeField] GameObject hitEffect;
    public void ApplyDamage(float amount)
    {
        hitPoints -= amount;
        if (hitEffect) Instantiate(hitEffect, transform.position, Quaternion.identity);
        if (hitPoints <= 0f) Destroy(gameObject);
    }
}
