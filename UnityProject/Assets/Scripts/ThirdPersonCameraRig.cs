using UnityEngine;

public sealed class ThirdPersonCameraRig : MonoBehaviour
{
    [SerializeField] Transform target;
    [SerializeField] float distance = 4.2f, sensitivity = 2.2f, touchSensitivity = .10f, followSharpness = 16f;
    [SerializeField] float minPitch = -28f, maxPitch = 62f;
    [SerializeField] LayerMask obstructionMask = ~0;
    float yaw, pitch = 12f;

    void Start()
    {
        if (target) yaw = target.eulerAngles.y;
        if (!Application.isMobilePlatform)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void LateUpdate()
    {
        if (!target) return;
        if (Application.isMobilePlatform || MobileInputState.IsTouchMode)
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
        Vector3 pivot = target.position + Vector3.up * 1.5f + target.right * .5f;
        Vector3 offset = -rotation * Vector3.forward * distance;
        Vector3 desired = pivot + offset;
        if (Physics.SphereCast(pivot, .18f, offset.normalized, out RaycastHit hit, offset.magnitude, obstructionMask, QueryTriggerInteraction.Ignore))
            desired = pivot + offset.normalized * Mathf.Max(.35f, hit.distance - .08f);
        transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-followSharpness * Time.deltaTime));
        transform.rotation = rotation;
    }

    public void SetTarget(Transform value) => target = value;
}
