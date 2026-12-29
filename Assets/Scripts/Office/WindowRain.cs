using UnityEngine;
using UnityEngine.Rendering;

// Drops that run down the inside of one window pane while it rains. Each pane is one component: the bottom
// corner, the bottom edge going across, and the height are set on it, and inside points into the room.
// Amount from 0 to 1 sets how many drops show. One mesh, drawn with RenderMeshInstanced.
public class WindowRain : MonoBehaviour
{
    const int Max = 1000;           // one call draws at most 1023
    const float PerMetre = 26f;
    const float Width = .004f, Length = .035f, Depth = .003f;

    [SerializeField] Vector3 corner;
    [SerializeField] Vector3 across = Vector3.right;
    [SerializeField] float height = 3.6f;
    [SerializeField] Vector3 inside = Vector3.forward;

    float amount;
    float clock;
    float[] xs;
    float[] phases;
    float[] speeds;
    Matrix4x4[] places;
    Quaternion turn;
    Mesh mesh;
    RenderParams look;
    Material material;
    int most;

    public float Amount
    {
        get => amount;
        set => amount = Mathf.Clamp01(value);
    }

    void Awake()
    {
        most = Mathf.Min(Max, Mathf.RoundToInt(across.magnitude * PerMetre));
        xs = new float[Max];
        phases = new float[Max];
        speeds = new float[Max];
        places = new Matrix4x4[Max];
        for (var i = 0; i < Max; i++)
        {
            xs[i] = Random.value;
            phases[i] = Random.value;
            speeds[i] = Random.value < .7f ? Random.Range(.004f, .02f) : Random.Range(.12f, .4f);
        }

        var primitive = GameObject.CreatePrimitive(PrimitiveType.Cube);
        var cube = primitive.GetComponent<MeshFilter>().sharedMesh;
        var parts = new[] { new CombineInstance { mesh = cube, transform = Matrix4x4.Scale(new Vector3(Width, Length, Depth)) } };
        mesh = new Mesh { name = "Window rain", indexFormat = IndexFormat.UInt32 };
        mesh.CombineMeshes(parts, true, true);
        Destroy(primitive);

        material = OfficeMaterials.Lit();
        material.SetFloat("_Smoothness", .95f);
        material.SetColor("_BaseColor", new Color(.72f, .80f, .86f));
        material.enableInstancing = true;
        turn = Quaternion.LookRotation(inside, Vector3.up);
        var reach = Mathf.Abs(across.x) + Mathf.Abs(across.z) + 1f;
        var center = corner + across / 2f + Vector3.up * (height / 2f);
        look = new RenderParams(material) { layer = gameObject.layer, worldBounds = new Bounds(center, new Vector3(reach, height + 1f, reach)) };
    }

    void OnDestroy()
    {
        if (mesh != null) Destroy(mesh);
        Destroy(material);
    }

    void Update()
    {
        clock += Time.deltaTime;
        var shown = Mathf.RoundToInt(amount * most);
        if (shown == 0) return;
        for (var i = 0; i < shown; i++)
        {
            var fall = (clock * speeds[i] + phases[i]) % 1f;
            var at = corner + across * xs[i] + Vector3.up * (height * (1f - fall)) + inside * .01f;
            places[i] = Matrix4x4.TRS(at, turn, Vector3.one);
        }
        Graphics.RenderMeshInstanced(look, mesh, 0, places, shown);
    }
}
