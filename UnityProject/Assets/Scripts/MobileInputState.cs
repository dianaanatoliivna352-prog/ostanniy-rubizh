using UnityEngine;

public static class MobileInputState
{
    public static Vector2 Move;
    public static Vector2 LookDelta;
    public static bool SprintHeld;
    public static bool JumpPressed;
    public static bool CrouchPressed;
    public static bool PronePressed;
    public static bool IsTouchMode;

    public static void Reset()
    {
        Move = Vector2.zero;
        LookDelta = Vector2.zero;
        SprintHeld = false;
        JumpPressed = false;
        CrouchPressed = false;
        PronePressed = false;
    }
}
