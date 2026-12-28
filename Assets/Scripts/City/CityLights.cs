using UnityEngine;

// Lights the city as night comes: the lit windows and the street lamps glow more. Night goes from
// 0 (day) to 1 (night). Only the shared materials change, so there is nothing to update per building.
public class CityLights : MonoBehaviour
{
    public Material[] windows;
    public Material[] lamps;
    public float Night { get; set; }

    static readonly Color WindowGlow = new Color(1f, 0.78f, 0.45f) * 1.6f;
    static readonly Color LampGlow = new Color(1f, 0.86f, 0.6f) * 3f;
    const float Speed = 0.25f;   // full change in four seconds

    float shown;

    void Awake()
    {
        shown = Mathf.Clamp01(Night);
        Apply();
    }

    void Update()
    {
        var next = Mathf.MoveTowards(shown, Mathf.Clamp01(Night), Speed * Time.deltaTime);
        if (Mathf.Approximately(next, shown)) return;
        shown = next;
        Apply();
    }

    void Apply()
    {
        var eased = Mathf.SmoothStep(0f, 1f, shown);
        if (windows != null)
        {
            foreach (var window in windows)
            {
                if (window != null) window.SetColor("_EmissionColor", WindowGlow * eased);
            }
        }
        if (lamps != null)
        {
            foreach (var lamp in lamps)
            {
                if (lamp != null) lamp.SetColor("_EmissionColor", LampGlow * eased);
            }
        }
    }
}
