using UnityEngine;

// Umbrellas in five colours over the people who wait at the crossings. Weather sets Open: 0 furled, 1 open.
// The canopy mesh has its base at the origin and its top along +y. Drawn with RenderMeshInstanced, one call per colour.
public class Umbrellas : MonoBehaviour
{
    const int Colours = 5;
    const float Sight = 250f;        // metres from the camera in which umbrellas are drawn
    const float Hold = 1.75f;        // metres above the pavement where a furled umbrella is held
    const float Top = 2.1f;          // metres above the pavement where an open canopy sits
    const float Small = 0.12f;       // size of a furled canopy against an open one

    [HideInInspector] public CrosswalkWaits people;
    [HideInInspector] public Material[] materials;    // one per colour, five in all
    [HideInInspector] public Mesh canopy;

    public float Open { get; set; }

    Vector3[] feet;
    Quaternion[] facings;
    int[] colour;
    int[] count;
    Matrix4x4[][] places;
    RenderParams[] looks;

    void Start()
    {
        (feet, facings) = people.Standing();
        if (feet.Length == 0 || materials == null || materials.Length < Colours || canopy == null)
        {
            enabled = false;
            return;
        }

        var area = new Bounds(feet[0], Vector3.zero);
        foreach (var foot in feet) area.Encapsulate(foot);
        area.Expand(4f);

        colour = new int[feet.Length];
        count = new int[Colours];
        places = new Matrix4x4[Colours][];
        looks = new RenderParams[Colours];
        for (var c = 0; c < Colours; c++)
        {
            places[c] = new Matrix4x4[feet.Length];
            looks[c] = new RenderParams(materials[c]) { layer = gameObject.layer, worldBounds = area };
        }
        for (var i = 0; i < feet.Length; i++) colour[i] = Random.Range(0, Colours);
    }

    void Update()
    {
        if (Open <= 0.01f)
        {
            return;     // put away
        }
        var camera = Camera.main;
        var eye = camera != null ? camera.transform.position : Vector3.zero;
        var forward = camera != null ? camera.transform.forward : Vector3.forward;
        var o = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Open));
        var height = Mathf.Lerp(Hold, Top, o);
        var size = Mathf.Lerp(Small, 1f, o);
        var scale = new Vector3(size, size, size);

        for (var c = 0; c < Colours; c++) count[c] = 0;
        for (var i = 0; i < feet.Length; i++)
        {
            if (!CityView.Seen(feet[i], eye, forward, Sight)) continue;
            var c = colour[i];
            places[c][count[c]++] = Matrix4x4.TRS(feet[i] + Vector3.up * height + facings[i] * new Vector3(0.14f, 0f, 0.1f), facings[i], scale);
        }
        for (var c = 0; c < Colours; c++)
        {
            if (count[c] > 0) Graphics.RenderMeshInstanced(looks[c], canopy, 0, places[c], count[c]);
        }
    }
}
