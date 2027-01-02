using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(CombatantHealth))]
public sealed class BotCombatAI : MonoBehaviour
{
    [SerializeField] float detectionRange = 65f, preferredRange = 24f;
    [SerializeField] float moveSpeed = 2.15f, turnSpeed = 3.5f, gravity = -20f;
    [SerializeField] float shotsPerSecond = .65f, damage = 7f, spreadDegrees = 7f;
    [SerializeField] float hitChance = .34f;
    Transform target;
    CombatantHealth targetHealth;
    CharacterController motor;
    CombatantHealth health;
    float verticalSpeed, nextShot, strafeSeed;

    public void Initialize(Transform player)
    {
        target = player;
        targetHealth = player ? player.GetComponent<CombatantHealth>() : null;
        strafeSeed = Random.Range(0f, 10f);
    }

    void Awake()
    {
        motor = GetComponent<CharacterController>();
        health = GetComponent<CombatantHealth>();
    }

    void Update()
    {
        if (!health || !health.IsAlive) return;
        if (!target)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player) Initialize(player.transform);
            else return;
        }
        if (!targetHealth) targetHealth = target.GetComponent<CombatantHealth>();
        if (targetHealth && !targetHealth.IsAlive) return;

        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f;
        float distance = toTarget.magnitude;
        if (distance > detectionRange) return;

        Vector3 direction = toTarget.sqrMagnitude > .01f ? toTarget.normalized : transform.forward;
        Quaternion face = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, face, turnSpeed * Time.deltaTime);

        Vector3 move = Vector3.zero;
        if (distance > preferredRange + 3f) move = direction;
        else if (distance < preferredRange - 5f) move = -direction * .45f;
        else move = transform.right * Mathf.Sin(Time.time * 1.3f + strafeSeed) * .28f;

        if (motor.isGrounded && verticalSpeed < 0f) verticalSpeed = -2f;
        verticalSpeed += gravity * Time.deltaTime;
        motor.Move((move * moveSpeed + Vector3.up * verticalSpeed) * Time.deltaTime);

        if (distance <= detectionRange && distance > 3f && Time.time >= nextShot)
            FireAtPlayer();
    }

    void FireAtPlayer()
    {
        nextShot = Time.time + 1f / Mathf.Max(.1f, shotsPerSecond) + Random.Range(.1f, .8f);
        Vector3 origin = transform.position + Vector3.up * 1.42f;
        Vector3 aimPoint = target.position + Vector3.up * 1.1f;
        Vector3 direction = (aimPoint - origin).normalized;
        direction = Quaternion.Euler(Random.Range(-spreadDegrees, spreadDegrees), Random.Range(-spreadDegrees, spreadDegrees), 0f) * direction;
        if (Random.value > hitChance) direction = Quaternion.Euler(Random.Range(-12f,12f), Random.Range(-12f,12f),0f) * direction;

        if (Physics.Raycast(origin, direction, out RaycastHit hit, detectionRange, ~0, QueryTriggerInteraction.Ignore))
        {
            CombatantHealth victim = hit.collider.GetComponentInParent<CombatantHealth>();
            if (victim && victim == targetHealth) victim.ApplyDamage(damage);
        }
    }
}
