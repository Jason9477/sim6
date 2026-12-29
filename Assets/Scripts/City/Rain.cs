using UnityEngine;

// Soft rain outside the windows: thin streaks round the camera that fall in a loop. One mesh, drawn
// instanced. Streaks inside the office footprint are shrunk to nothing, so the rain stays outside the glass.
public class Rain : MonoBehaviour
{
    [SerializeField] Transform eye;
    [SerializeField] float radius = 16f;      // from the camera to the edge of the rain
    [SerializeField] float top = 7f;          // the rain falls from this height
    [SerializeField] float deep = 16f;        // and far down past the floor, as seen from a high window
    [SerializeField] float fall = 9f;         // metres per second
    [SerializeField] float streak = 0.6f;     // length of one drop

    public float Amount { get; set; }
    public float Light { get; set; } = 1f;

    const int Count = 900;                    // one call draws at most 1023 instances
    const float Fade = 0.5f;                  // full change in two seconds
    const float MinX = -0.3f, MaxX = 37.8f, MinZ = -0.3f, MaxZ = 21.3f;   // the office footprint, a little wider

    static readonly Color Tint = new Color(0.75f, 0.82f, 0.9f);

    readonly Vector3[] place = new Vector3[Count];
    readonly float[] phase = new float[Count];
    readonly Matrix4x4[] matrices = new Matrix4x4[Count];

    Mesh mesh;
    Material material;
    RenderParams render;
    float shown;

    void Awake()
    {
        if (eye == null && Camera.main != null) eye = Camera.main.transform;
        for (var i = 0; i < Count; i++)
        {
            place[i] = new Vector3(Random.Range(-radius, radius), 0f, Random.Range(-radius, radius));
            phase[i] = Random.Range(0f, deep);
        }

        mesh = Streak();
        material = OfficeMaterials.Unlit();
        material.enableInstancing = true;
        material.color = Tint;
        render = new RenderParams(material)
        {
            shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off,
            receiveShadows = false
        };
    }

    void Update()
    {
        if (eye == null) return;
        shown = Mathf.MoveTowards(shown, Mathf.Clamp01(Amount), Fade * Time.deltaTime);
        if (shown <= 0f) return;

        material.color = Tint * Mathf.Lerp(0.16f, 0.8f, Light);
        var origin = eye.position;
        var count = Mathf.RoundToInt(Mathf.SmoothStep(0f, 1f, shown) * Count);
        var time = Time.time * fall;
        for (var i = 0; i < count; i++)
        {
            var x = origin.x + place[i].x;
            var z = origin.z + place[i].z;
            var y = top - Mathf.Repeat(phase[i] + time, deep);
            var inside = x > MinX && x < MaxX && z > MinZ && z < MaxZ;
            var scale = inside ? 0f : 1f;
            matrices[i] = Matrix4x4.TRS(new Vector3(x, y, z), Quaternion.identity, new Vector3(scale, scale * streak, scale));
        }

        render.worldBounds = new Bounds(origin + Vector3.down * (deep * 0.25f), new Vector3(radius * 2f, deep * 2f, radius * 2f));
        Graphics.RenderMeshInstanced(render, mesh, 0, matrices, count);
    }

    void OnDestroy()
    {
        if (material != null) Destroy(material);
        if (mesh != null) Destroy(mesh);
    }

    // Two thin crossed quads, one unit tall, drawn from both sides.
    static Mesh Streak()
    {
        var w = 0.005f;
        var vertices = new Vector3[]
        {
            new Vector3(-w, 0f, 0f), new Vector3(w, 0f, 0f), new Vector3(w, 1f, 0f), new Vector3(-w, 1f, 0f),
            new Vector3(0f, 0f, -w), new Vector3(0f, 0f, w), new Vector3(0f, 1f, w), new Vector3(0f, 1f, -w)
        };
        var triangles = new int[]
        {
            0, 1, 2, 0, 2, 3, 4, 5, 6, 4, 6, 7,
            0, 2, 1, 0, 3, 2, 4, 6, 5, 4, 7, 6
        };
        var result = new Mesh { name = "Rain" };
        result.vertices = vertices;
        result.triangles = triangles;
        result.RecalculateBounds();
        return result;
    }
}
