using UnityEngine;

// The city through the glass, birds by day, and the hum and crickets at night.
// The city is louder the nearer the boss is to the outer glass.
public class Ambience : MonoBehaviour
{
    [SerializeField] AudioSource city;
    [SerializeField] AudioSource birds;
    [SerializeField] AudioSource night;
    [SerializeField] float cityVolume = 0.35f;
    [SerializeField] float birdVolume = 0.25f;
    [SerializeField] float nightVolume = 0.2f;
    [SerializeField] float glassReach = 4f;     // metres from the outer glass that still count as near

    // The outer walls from the floor plan: x 0 to 37.5, z 0 to 21.
    const float east = 37.5f;
    const float north = 21f;

    Camera view;
    float window;       // 0 = far from the glass, 1 = at the glass

    public float Daylight { get; set; }

    void Awake()
    {
        view = Camera.main;
        Daylight = 1f;
    }

    void Update()
    {
        var at = view != null ? view.transform.position : Vector3.zero;
        var edge = Mathf.Min(Mathf.Min(at.x, east - at.x), Mathf.Min(at.z, north - at.z));
        var near = 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(edge / glassReach));
        var ease = 1f - Mathf.Exp(-2f * Time.deltaTime);
        window = Mathf.Lerp(window, near, ease);
        city.volume = Mathf.Lerp(city.volume, cityVolume * Mathf.Lerp(0.35f, 1f, window), ease);
        birds.volume = Mathf.Lerp(birds.volume, birdVolume * Daylight, ease);
        night.volume = Mathf.Lerp(night.volume, nightVolume * (1f - Daylight), ease);
    }
}
