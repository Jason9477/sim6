using UnityEngine;

// Rain as agent-office says: streaks outside, drops on the glass, and wet, shining streets
// that dry slowly. DayNight reads Clouds for the light.
public class Weather : MonoBehaviour
{
    [SerializeField] Rain rain;
    [SerializeField] WindowRain[] panes;

    public Material[] Streets { get; set; } = System.Array.Empty<Material>();
    public Puddles Puddles { get; set; }
    public Umbrellas Umbrellas { get; set; }
    public float Clouds { get; private set; }

    static readonly int Smoothness = Shader.PropertyToID("_Smoothness");
    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    float wet;
    float shownWet = -1f;
    float open;

    void Update()
    {
        var falling = OfficeTime.Rain;
        Clouds = Mathf.MoveTowards(Clouds, Mathf.Clamp01(falling * 1.6f), Time.deltaTime * 0.12f);
        wet = Mathf.MoveTowards(wet, falling > 0.05f ? 1f : 0f, Time.deltaTime * (falling > 0.05f ? 0.08f : 0.012f));
        rain.Amount = falling;
        open = Mathf.MoveTowards(open, falling > 0.12f ? 1f : 0f, Time.deltaTime * 0.6f);
        if (Umbrellas != null)
        {
            Umbrellas.Open = open;
        }
        if (Puddles != null)
        {
            Puddles.Wet = wet;
        }
        rain.Light = OfficeTime.Daylight;
        foreach (var pane in panes)
        {
            pane.Amount = wet * Mathf.Lerp(0.25f, 1f, falling);
        }
        if (Mathf.Abs(wet - shownWet) < 0.01f)
        {
            return;
        }
        shownWet = wet;
        foreach (var street in Streets)
        {
            street.SetFloat(Smoothness, Mathf.Lerp(1f, 1.75f, wet));
            street.SetColor(BaseColor, Color.white * Mathf.Lerp(1f, 0.6f, wet));
        }
    }
}
