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

    static readonly int Exposure = Shader.PropertyToID("_Exposure");
    static readonly int Atmosphere = Shader.PropertyToID("_AtmosphereThickness");
    static readonly int Tint = Shader.PropertyToID("_SkyTint");
    static readonly int Ground = Shader.PropertyToID("_GroundColor");

    Material sky;
    Color skyTint;
    Color ground;
    Color haze;
    float exposure;
    float atmosphere;
    Ambience ambience;
    float shown = -1f;

    void Start()
    {
        // Work on a copy, so that playing never changes the saved sky.
        sky = new Material(RenderSettings.skybox);
        skyTint = sky.GetColor(Tint);
        ground = sky.GetColor(Ground);
        exposure = sky.GetFloat(Exposure);
        atmosphere = sky.GetFloat(Atmosphere);
        haze = RenderSettings.fogColor;
        RenderSettings.skybox = sky;
        RenderSettings.ambientMode = AmbientMode.Trilight;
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

        if (Mathf.Abs(day - shown) < 0.002f && shown >= 0f)
        {
            return;
        }
        shown = day;
        var dusk = 1f - Mathf.Abs(day * 2f - 1f);
        sky.SetFloat(Exposure, Mathf.Lerp(0.035f, exposure, day * day));
        sky.SetFloat(Atmosphere, atmosphere + dusk * 0.55f);
        sky.SetColor(Tint, Color.Lerp(new Color(0.2f, 0.28f, 0.5f), skyTint, day));
        sky.SetColor(Ground, ground * Mathf.Lerp(0.1f, 1f, day));
        RenderSettings.fogColor = Color.Lerp(Color.Lerp(new Color(0.03f, 0.045f, 0.08f), haze, day), new Color(0.86f, 0.6f, 0.45f), dusk * 0.35f);
        RenderSettings.ambientSkyColor = Color.Lerp(new Color(0.045f, 0.06f, 0.11f), new Color(0.62f, 0.72f, 0.86f), day);
        RenderSettings.ambientEquatorColor = Color.Lerp(new Color(0.05f, 0.05f, 0.07f), new Color(0.6f, 0.63f, 0.66f), day);
        RenderSettings.ambientGroundColor = Color.Lerp(new Color(0.03f, 0.03f, 0.035f), new Color(0.34f, 0.33f, 0.31f), day);
        foreach (var probe in reflections)
        {
            probe.intensity = Mathf.Lerp(0.62f, 1f, day);
        }
        if (ambience != null)
        {
            ambience.Daylight = day;
        }
    }
}
