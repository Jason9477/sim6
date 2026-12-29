using UnityEngine;

// The office's own clock. It runs faster than a real one, and agent-office sets it.
public static class OfficeTime
{
    const double Day24 = 24 * 60;
    static readonly string[] Days = { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" };      // no weekends here

    static double at;
    static float rate;
    static float since;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reset()
    {
        at = 10 * 60;
        rate = 0f;
        since = 0f;
        Rain = 0f;
    }

    public static float Rain { get; set; }      // how hard it rains outside, 0 to 1

    // Minutes since the first Monday began.
    public static double Minutes => at + (Time.realtimeSinceStartup - since) * rate / 60.0;
    public static float Hour => (float)(Minutes % Day24 / 60.0);
    public static string Clock => $"{(int)Hour:00}:{(int)(Minutes % 60):00}";
    public static string Day => Days[(int)(Minutes / Day24) % Days.Length];

    public static string Words => $"{Clock}  {Day.Substring(0, 3)}";

    // 0 at night, 1 in the day, with a slow dawn and dusk.
    public static float Daylight => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(5.9f, 7.4f, Hour)) * Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(17.6f, 19.2f, Hour));

    public static void Set(double minutes, float speed)
    {
        at = minutes;
        rate = speed;
        since = Time.realtimeSinceStartup;
    }
}
