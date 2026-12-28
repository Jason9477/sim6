using UnityEngine;
using UnityEngine.Rendering;

// Moves the sun across the sky with the office's clock. After sunset the same light is the
// moon. The rooms keep their ceiling light, and what lies outside gets dark.
public class DayNight : MonoBehaviour
{
    [SerializeField] Light sun;
    [SerializeField] ReflectionProbe[] reflections;
    [SerializeField] Color noon = new Color(1f, 0.965f, 0.9f);
    [SerializeField] Color low = new Color(1f, 0.62f, 0.34f);
    [SerializeField] Color moon = new Color(0.55f, 0.68f, 1f);
    [SerializeField] float brightest = 3f;

    [SerializeField] Material view;     // the sky while playing. The saved one lights the rooms.

    static readonly int Top = Shader.PropertyToID("_Top");
    static readonly int Horizon = Shader.PropertyToID("_Horizon");
    static readonly int Glow = Shader.PropertyToID("_Glow");
    static readonly int Cloud = Shader.PropertyToID("_Cloud");
    static readonly int Shade = Shader.PropertyToID("_Shade");
    static readonly int Sun = Shader.PropertyToID("_Sun");
    static readonly int Disc = Shader.PropertyToID("_Disc");
    static readonly int Stars = Shader.PropertyToID("_Stars");

    Material sky;
    Traffic traffic;
    CityLights city;
    Ambience ambience;
    float shown = -1f;

    void Start()
    {
        // Work on a copy, so that playing never changes the saved sky.
        sky = new Material(view);
        RenderSettings.skybox = sky;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        traffic = FindFirstObjectByType<Traffic>();
        city = FindFirstObjectByType<CityLights>();
        ambience = FindFirstObjectByType<Ambience>();
    }

    void OnDestroy() => Destroy(sky);

    void Update()
    {
        var hour = OfficeTime.Hour;
        var day = OfficeTime.Daylight;
        // The sun is up from half past six to half past six.
        var way = Mathf.InverseLerp(6.5f, 18.5f, hour);
        var height = hour > 6.5f && hour < 18.5f ? Mathf.Sin(way * Mathf.PI) : 0f;
        if (height > 0f)
        {
            sun.transform.rotation = Quaternion.Euler(Mathf.Lerp(1f, 50f, height), Mathf.Lerp(75f, 230f, way), 0f);
            sun.color = Color.Lerp(low, noon, Mathf.Sqrt(height));
            sun.intensity = brightest * Mathf.SmoothStep(0f, 1f, height * 3f);
        }
        else
        {
            sun.transform.rotation = Quaternion.Euler(38f, 120f, 0f);
            sun.color = moon;
            sun.intensity = 0.22f * (1f - day);
        }
        sky.SetVector(Sun, -sun.transform.forward);

        if (Mathf.Abs(day - shown) < 0.002f && shown >= 0f)
        {
            return;
        }
        shown = day;
        var dusk = 1f - Mathf.Abs(day * 2f - 1f);
        dusk *= dusk;
        var horizon = Mix(new Color(0.055f, 0.07f, 0.12f), new Color(0.66f, 0.79f, 0.90f), new Color(0.98f, 0.60f, 0.38f), day, dusk);
        sky.SetColor(Horizon, horizon);
        sky.SetColor(Top, Mix(new Color(0.008f, 0.014f, 0.035f), new Color(0.13f, 0.33f, 0.68f), new Color(0.17f, 0.22f, 0.42f), day, dusk));
        sky.SetColor(Glow, Mix(new Color(0.10f, 0.13f, 0.20f), new Color(1f, 0.93f, 0.80f), new Color(1f, 0.52f, 0.24f), day, dusk));
        sky.SetColor(Cloud, Mix(new Color(0.06f, 0.07f, 0.10f), new Color(1f, 1f, 1f), new Color(1f, 0.66f, 0.50f), day, dusk));
        sky.SetColor(Shade, Mix(new Color(0.03f, 0.035f, 0.055f), new Color(0.66f, 0.72f, 0.80f), new Color(0.42f, 0.34f, 0.42f), day, dusk));
        sky.SetFloat(Disc, Mathf.Lerp(3f, 14f, day));
        sky.SetFloat(Stars, Mathf.Clamp01(1f - day * 3f));
        RenderSettings.fogColor = horizon * 0.94f;
        RenderSettings.ambientSkyColor = Color.Lerp(new Color(0.045f, 0.06f, 0.11f), new Color(0.62f, 0.72f, 0.86f), day);
        RenderSettings.ambientEquatorColor = Color.Lerp(new Color(0.05f, 0.05f, 0.07f), new Color(0.6f, 0.63f, 0.66f), day);
        RenderSettings.ambientGroundColor = Color.Lerp(new Color(0.03f, 0.03f, 0.035f), new Color(0.34f, 0.33f, 0.31f), day);
        foreach (var probe in reflections)
        {
            probe.intensity = Mathf.Lerp(0.62f, 1f, day);
        }
        if (traffic != null)
        {
            traffic.Night = 1f - day;
        }
        if (city != null)
        {
            city.Night = 1f - day;
        }
        if (ambience != null)
        {
            ambience.Daylight = day;
        }
    }

    // Between night and day, with the colors of sunrise and sunset in the middle.
    static Color Mix(Color night, Color noon, Color low, float day, float dusk) => Color.Lerp(Color.Lerp(night, noon, day), low, dusk * 0.8f);
}
