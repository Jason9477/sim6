using UnityEngine;

// The lights of the city: windows, shops and street lamps come on as it gets dark.
public class CityLights : MonoBehaviour
{
    static readonly int Emission = Shader.PropertyToID("_EmissionColor");

    public Material[] windows;
    public Material[] lamps;

    float night = -1f;

    // 0 by day, 1 at night.
    public float Night
    {
        get => night;
        set
        {
            if (Mathf.Abs(value - night) < 0.004f)
            {
                return;
            }
            night = value;
            var warm = new Color(1f, 0.86f, 0.66f);
            foreach (var material in windows)
            {
                // Shops and a few offices have their lights on by day, too.
                material.SetColor(Emission, warm * Mathf.Lerp(0.12f, 1.5f, night));
            }
            foreach (var material in lamps)
            {
                material.SetColor(Emission, warm * Mathf.Lerp(0f, 3.5f, night * night));
            }
        }
    }
}
