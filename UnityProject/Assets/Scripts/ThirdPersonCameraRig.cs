using UnityEngine;

public sealed class ThirdPersonCameraRig : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float distance = 4.2f, aimDistance = 2.6f, sensitivity = 2.2f, touchSensitivity = .10f, followSharpness = 16f;
    [SerializeField] float minPitch = -28f, maxPitch = 62f;
    [SerializeField] LayerMask obstructionMask = ~0;
    float yaw, pitch = 12f;
    Camera attachedCamera;

    void Start()
    {
        if (target) yaw = target.eulerAngles.y;
        attachedCamera = GetComponent<Camera>();
        if (!Application.isMobilePlatform)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void LateUpdate()
    {
        if (!target) return;
        bool touch = Application.isMobilePlatform || MobileInputState.IsTouchMode;
        bool aiming = touch ? CombatInputState.AimHeld : Input.GetMouseButton(1);
        if (touch)
        {
            Vector2 look = MobileInputState.LookDelta;
            yaw += look.x * touchSensitivity;
            pitch = Mathf.Clamp(pitch - look.y * touchSensitivity, minPitch, maxPitch);
            MobileInputState.LookDelta = Vector2.zero;
        }
        else
        {
            yaw += Input.GetAxis("Mouse X") * sensitivity;
            pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * sensitivity, minPitch, maxPitch);
        }

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 pivot = target.position + Vector3.up * 1.5f + target.right * (aiming ? .30f : .5f);
        float wantedDistance = aiming ? aimDistance : distance;
        Vector3 offset = -rotation * Vector3.forward * wantedDistance;
        Vector3 desired = pivot + offset;
        if (Physics.SphereCast(pivot, .18f, offset.normalized, out RaycastHit hit, offset.magnitude, obstructionMask, QueryTriggerInteraction.Ignore))
            desired = pivot + offset.normalized * Mathf.Max(.35f, hit.distance - .08f);
        transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-followSharpness * Time.deltaTime));
        transform.rotation = rotation;
        if (attachedCamera)
            attachedCamera.fieldOfView = Mathf.Lerp(attachedCamera.fieldOfView, aiming ? 48f : 68f, 1f - Mathf.Exp(-12f * Time.deltaTime));
    }

    public void SetTarget(Transform value) => target = value;
}
