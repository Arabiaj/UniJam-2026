using UnityEngine;

public static class WindManager
{
    public static bool active;
    public static int sign = 1; 
    public static float strength = 0.5f;

    public static void SetWind(int newSign, bool enabled)
    {
        sign = newSign;
        active = enabled;
    }
}
