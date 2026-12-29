using UnityEngine;
using UnityEngine.Rendering;

// Flat, dark, shining puddles on the pavement round our block. They grow while it rains (Wet goes up)
// and shrink slowly afterwards. Each puddle has its own size and starts to show at its own level.
// One mesh, drawn instanced.
public class Puddles : MonoBehaviour
{
    const int Count = 200;
    const int Edge = 28;
    const float Grow = 0.1f;                 // full in ten seconds
    const float Shrink = 0.02f;              // full in fifty seconds
    const float Span = 0.2f;                 // one puddle grows over this much of Wet
    const float Lift = 0.012f;              // just above the pavement, so it does not flicker
    const float Margin = CityMap.Road / 2f + CityMap.Corner + 2f;   // keep clear of the crossings

    float wet;
    float shown;
    float drawn = -1f;

    readonly Vector3[] spots = new Vector3[Count];
    readonly float[] sizes = new float[Count];
    readonly float[] starts = new float[Count];
    readonly Matrix4x4[] matrices = new Matrix4x4[Count];

    Mesh mesh;
    Material material;
    RenderParams render;

    public float Wet { get => wet; set => wet = Mathf.Clamp01(value); }

    void Awake()
    {
        for (var i = 0; i < Count; i++)
        {
            spots[i] = Spot();
            spots[i].y = CityMap.Height(spots[i].x, spots[i].z) + Lift;
            sizes[i] = Random.Range(0.3f, 1.1f);
            starts[i] = Random.Range(0f, 0.8f);
        }

        mesh = Disc();
        material = OfficeMaterials.Lit();
        material.SetColor("_BaseColor", new Color(.2f, .235f, .28f));
        material.SetFloat("_Smoothness", 0.96f);
        material.SetFloat("_Metallic", 0.35f);      // more sky in the water
        var area = new Bounds(new Vector3(CityMap.StreetX(0) + CityMap.BlockX / 2f, CityMap.Ground + CityMap.Kerb + 1f, CityMap.StreetZ(0) + CityMap.BlockZ / 2f),
            new Vector3(CityMap.BlockX + 4f, 4f, CityMap.BlockZ + 4f));
        render = new RenderParams(material) { layer = gameObject.layer, worldBounds = area };
    }

    void OnDestroy()
    {
        if (material != null) Destroy(material);
        if (mesh != null) Destroy(mesh);
    }

    void Update()
    {
        shown = Mathf.MoveTowards(shown, wet, (wet > shown ? Grow : Shrink) * Time.deltaTime);
        if (shown <= 0f) return;
        if (shown != drawn)
        {
            drawn = shown;
            for (var i = 0; i < Count; i++)
            {
                var level = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(starts[i], starts[i] + Span, shown));
                var scale = sizes[i] * level;
                matrices[i] = Matrix4x4.TRS(spots[i], Quaternion.Euler(0f, i * 137.5f, 0f), new Vector3(scale * 1.3f, 1f, scale));
            }
        }
        Graphics.RenderMeshInstanced(render, mesh, 0, matrices, Count);
    }

    // A place on the pavement beside one of the four streets round our block, away from the crossings.
    static Vector3 Spot()
    {
        var street = Random.Range(0, 2);
        var lateral = (Random.value < 0.5f ? -1f : 1f) * Random.Range(8f, 11f);
        if (Random.value < 0.5f)
            return new Vector3(CityMap.StreetX(street) + lateral, 0f, CityMap.StreetZ(0) + Random.Range(Margin, CityMap.BlockZ - Margin));
        return new Vector3(CityMap.StreetX(0) + Random.Range(Margin, CityMap.BlockX - Margin), 0f, CityMap.StreetZ(street) + lateral);
    }

    // A flat round disc of radius one, seen from above.
    static Mesh Disc()
    {
        var vertices = new Vector3[Edge + 1];
        var normals = new Vector3[Edge + 1];
        var triangles = new int[Edge * 3];
        for (var i = 0; i <= Edge; i++) normals[i] = Vector3.up;
        for (var i = 0; i < Edge; i++)
        {
            var angle = i * Mathf.PI * 2f / Edge;
            var reach = 0.82f + 0.13f * Mathf.Sin(angle * 2f + 0.6f) + 0.08f * Mathf.Sin(angle * 3f + 2f) + 0.05f * Mathf.Sin(angle * 5f);     // not a perfect circle
            vertices[i + 1] = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * reach;
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = (i + 1) % Edge + 1;
            triangles[i * 3 + 2] = i + 1;
        }
        var result = new Mesh { name = "Puddle", indexFormat = IndexFormat.UInt16 };
        result.vertices = vertices;
        result.normals = normals;
        result.triangles = triangles;
        result.RecalculateBounds();
        return result;
    }
}
