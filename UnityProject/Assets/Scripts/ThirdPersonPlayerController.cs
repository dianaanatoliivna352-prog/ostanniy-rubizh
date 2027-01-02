using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public sealed class ThirdPersonPlayerController : MonoBehaviour
{
    [SerializeField] float walkSpeed = 3.8f, sprintSpeed = 6.2f, crouchSpeed = 1.8f;
    [SerializeField] float gravity = -22f, jumpHeight = 1.15f, turnSmooth = 0.1f;
    [SerializeField] Animator animator;
    CharacterController motor;
    float verticalSpeed, turnVelocity;
    bool crouched;

    void Awake() { motor = GetComponent<CharacterController>(); }
    void Update()
    {
        Vector2 stick = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        stick = Vector2.ClampMagnitude(stick, 1f);
        if (Input.GetKeyDown(KeyCode.C)) SetCrouched(!crouched);
        bool sprint = Input.GetKey(KeyCode.LeftShift) && !crouched && stick.sqrMagnitude > .01f;
        Transform cam = Camera.main ? Camera.main.transform : transform;
        Vector3 forward = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
        Vector3 move = (forward * stick.y + right * stick.x).normalized;
        if (move.sqrMagnitude > .001f)
        {
            float angle = Mathf.Atan2(move.x, move.z) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, Mathf.SmoothDampAngle(transform.eulerAngles.y, angle, ref turnVelocity, turnSmooth), 0);
        }
        motor.Move(move * (crouched ? crouchSpeed : sprint ? sprintSpeed : walkSpeed) * Time.deltaTime);
        if (motor.isGrounded && verticalSpeed < 0) verticalSpeed = -2f;
        if (motor.isGrounded && Input.GetButtonDown("Jump") && !crouched) verticalSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);
        verticalSpeed += gravity * Time.deltaTime;
        motor.Move(Vector3.up * verticalSpeed * Time.deltaTime);
        if (animator)
        {
            animator.SetFloat("MoveSpeed", stick.magnitude * (sprint ? 1.6f : 1f), .12f, Time.deltaTime);
            animator.SetBool("IsGrounded", motor.isGrounded);
            animator.SetBool("IsCrouched", crouched);
            animator.SetBool("IsSprinting", sprint);
        }
    }
    void SetCrouched(bool value)
    {
        crouched = value;
        motor.height = value ? 1.15f : 1.8f;
        motor.center = Vector3.up * motor.height * .5f;
    }
}