using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public sealed class ThirdPersonPlayerController : MonoBehaviour
{
    [SerializeField] float walkSpeed = 3.8f, sprintSpeed = 6.2f, crouchSpeed = 1.8f;
    [SerializeField] float gravity = -22f, jumpHeight = 1.15f, turnSmooth = 0.1f;
    [SerializeField] Animator animator;
    CharacterController motor;
    float verticalSpeed, turnVelocity;
    bool crouched, prone;

    public float CameraPivotHeight => prone ? .72f : crouched ? 1.05f : 1.48f;

    void Awake() { motor = GetComponent<CharacterController>(); }

    void Update()
    {
        bool touch = Application.isMobilePlatform || MobileInputState.IsTouchMode;
        Vector2 stick = touch
            ? MobileInputState.Move
            : new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        stick = Vector2.ClampMagnitude(stick, 1f);

        bool crouchPressed = touch ? MobileInputState.CrouchPressed : Input.GetKeyDown(KeyCode.C);
        if (crouchPressed)
        {
            SetCrouched(!crouched);
            if (touch) MobileInputState.CrouchPressed = false;
        }

        bool pronePressed = touch ? MobileInputState.PronePressed : Input.GetKeyDown(KeyCode.Z);
        if (pronePressed)
        {
            SetProne(!prone);
            if (touch) MobileInputState.PronePressed = false;
        }

        bool sprintHeld = touch ? MobileInputState.SprintHeld : Input.GetKey(KeyCode.LeftShift);
        bool sprint = sprintHeld && !crouched && !prone && stick.sqrMagnitude > .01f;
        Transform cam = Camera.main ? Camera.main.transform : transform;
        Vector3 forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
        Vector3 move = (forward * stick.y + right * stick.x).normalized;

        bool aiming = touch ? CombatInputState.AimHeld : Input.GetMouseButton(1);
        Vector3 facing = aiming ? forward : move;
        if (facing.sqrMagnitude > .001f)
        {
            float angle = Mathf.Atan2(facing.x, facing.z) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, Mathf.SmoothDampAngle(transform.eulerAngles.y, angle, ref turnVelocity, turnSmooth), 0);
        }

        motor.Move(move * (prone ? 1.0f : crouched ? crouchSpeed : sprint ? sprintSpeed : walkSpeed) * Time.deltaTime);
        if (motor.isGrounded && verticalSpeed < 0) verticalSpeed = -2f;

        bool jumpPressed = touch ? MobileInputState.JumpPressed : Input.GetButtonDown("Jump");
        if (jumpPressed && motor.isGrounded && !crouched && !prone) verticalSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);
        if (touch) MobileInputState.JumpPressed = false;

        verticalSpeed += gravity * Time.deltaTime;
        motor.Move(Vector3.up * verticalSpeed * Time.deltaTime);

        if (animator)
        {
            animator.SetFloat("MoveSpeed", stick.magnitude * (sprint ? 1.6f : 1f), .12f, Time.deltaTime);
            animator.SetBool("IsGrounded", motor.isGrounded);
            animator.SetBool("IsCrouched", crouched);
            animator.SetBool("IsProne", prone);
            animator.SetBool("IsSprinting", sprint);
        }
    }

    void SetCrouched(bool value)
    {
        if (value)
        {
            prone = false;
            crouched = true;
        }
        else
        {
            if (!CanFitStance(1.8f, .35f)) return;
            crouched = false;
        }
        ApplyStanceCapsule();
    }

    void SetProne(bool value)
    {
        if (value)
        {
            crouched = false;
            prone = true;
        }
        else
        {
            if (!CanFitStance(1.8f, .35f)) return;
            prone = false;
        }
        ApplyStanceCapsule();
    }

    bool CanFitStance(float height, float radius)
    {
        // Keep the character's feet fixed while checking the taller capsule.
        Vector3 feet = transform.TransformPoint(motor.center - Vector3.up * (motor.height * .5f));
        float halfSegment = Mathf.Max(0f, height * .5f - radius);
        Vector3 bottomSphere = feet + Vector3.up * (radius + .025f);
        Vector3 topSphere = feet + Vector3.up * (height - radius);
        if (halfSegment > 0f)
            bottomSphere = feet + Vector3.up * (radius + .025f);
        Collider[] overlaps = Physics.OverlapCapsule(
            bottomSphere, topSphere, Mathf.Max(.01f, radius - .025f),
            ~0, QueryTriggerInteraction.Ignore);

        foreach (Collider overlap in overlaps)
        {
            if (overlap == motor || overlap.transform.IsChildOf(transform)) continue;
            return false;
        }
        return true;
    }

    void ApplyStanceCapsule()
    {
        motor.height = prone ? .65f : crouched ? 1.15f : 1.8f;
        motor.center = Vector3.up * motor.height * .5f;
        motor.radius = prone ? .32f : .35f;
    }
}
