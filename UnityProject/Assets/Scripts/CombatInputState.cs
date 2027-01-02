public static class CombatInputState
{
    public static bool FireHeld;
    public static bool AimHeld;
    public static bool ReloadPressed;

    public static void Reset()
    {
        FireHeld = false;
        AimHeld = false;
        ReloadPressed = false;
    }
}
