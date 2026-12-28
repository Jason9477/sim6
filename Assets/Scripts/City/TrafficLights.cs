using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Signal poles on the four corners of the crossings around our block. Each pole shows red, amber or
// green for its own direction, with the same timing the cars and people use. One mesh holds the pole
// and the housing (submesh 0) and one lens per colour (submeshes 1 to 3). Drawn with RenderMeshInstanced.
public class TrafficLights : MonoBehaviour
{
    const float AmberTime = 3f;                         // seconds of amber at the end of green
    const float Offset = CityMap.Road / 2f + 1.2f;      // from the middle of a crossing to its poles, on the pavement
    const float Base = CityMap.Ground + CityMap.Kerb;   // the pavement

    [HideInInspector] public Crossings crossings;
    [HideInInspector] public Material body;             // pole and housing
    [HideInInspector] public Material red, amber, green;

    struct Pole
    {
        public Vector3 At;
        public Quaternion Facing;
        public int Crossing;
        public bool EastWest;
    }

    Pole[] poles;
    Matrix4x4[] places;
    Matrix4x4[][] lit;
    readonly int[] litCount = new int[3];
    Mesh mesh;
    RenderParams housing;
    RenderParams[] lens;

    void Awake()
    {
        var found = new List<Pole>();
        for (var ix = 0; ix <= 1; ix++)
            for (var iz = 0; iz <= 1; iz++)
            {
                var cx = CityMap.StreetX(ix);
                var cz = CityMap.StreetZ(iz);
                var crossing = Find(cx, cz);
                if (crossing < 0) continue;
                foreach (var sx in new[] { -1f, 1f })
                    foreach (var sz in new[] { -1f, 1f })
                    {
                        // Diagonal corners share a light: NE and SW for east-west cars, NW and SE for north-south.
                        var eastWest = sx * sz > 0f;
                        var toward = eastWest ? new Vector3(-sx, 0f, 0f) : new Vector3(0f, 0f, -sz);
                        found.Add(new Pole
                        {
                            At = new Vector3(cx + sx * Offset, Base, cz + sz * Offset),
                            Facing = Quaternion.Euler(0f, Mathf.Atan2(toward.x, toward.z) * Mathf.Rad2Deg, 0f),
                            Crossing = crossing, EastWest = eastWest
                        });
                    }
            }
        poles = found.ToArray();
        if (poles.Length == 0)
        {
            enabled = false;
            return;
        }

        places = new Matrix4x4[poles.Length];
        lit = new Matrix4x4[3][];
        for (var i = 0; i < poles.Length; i++) places[i] = Matrix4x4.TRS(poles[i].At, poles[i].Facing, Vector3.one);
        for (var s = 0; s < 3; s++) lit[s] = new Matrix4x4[poles.Length];

        mesh = Shape();
        var area = new Bounds(poles[0].At, Vector3.zero);
        foreach (var pole in poles) area.Encapsulate(pole.At);
        area.Expand(4f);
        housing = new RenderParams(body) { layer = gameObject.layer, worldBounds = area };
        lens = new[]
        {
            new RenderParams(red) { layer = gameObject.layer, worldBounds = area },
            new RenderParams(amber) { layer = gameObject.layer, worldBounds = area },
            new RenderParams(green) { layer = gameObject.layer, worldBounds = area }
        };
    }

    void OnDestroy()
    {
        if (mesh != null) Destroy(mesh);
    }

    void Update()
    {
        for (var s = 0; s < 3; s++) litCount[s] = 0;
        for (var i = 0; i < poles.Length; i++)
        {
            var state = StateOf(poles[i]);
            lit[state][litCount[state]++] = places[i];
        }
        Graphics.RenderMeshInstanced(housing, mesh, 0, places, places.Length);
        for (var s = 0; s < 3; s++)
        {
            if (litCount[s] > 0) Graphics.RenderMeshInstanced(lens[s], mesh, s + 1, lit[s], litCount[s]);
        }
    }

    // 0 red, 1 amber, 2 green, from the crossing's own timing.
    int StateOf(Pole pole)
    {
        var left = crossings.GreenLeft(pole.Crossing, pole.EastWest);
        return left > AmberTime ? 2 : left > 0f ? 1 : 0;
    }

    int Find(float x, float z)
    {
        for (var i = 0; i < crossings.middles.Length; i++)
        {
            var at = crossings.middles[i];
            if (Mathf.Abs(at.x - x) < 0.5f && Mathf.Abs(at.z - z) < 0.5f) return i;
        }
        return -1;
    }

    // The pole faces +z, with its housing in front and the lenses on the front face.
    static Mesh Shape()
    {
        var vertices = new List<Vector3>();
        var normals = new List<Vector3>();
        var parts = new List<int>[4];
        for (var i = 0; i < parts.Length; i++) parts[i] = new List<int>();
        Box(vertices, normals, parts[0], new Vector3(0f, 1.5f, 0f), new Vector3(0.12f, 3f, 0.12f));
        Box(vertices, normals, parts[0], new Vector3(0f, 0.04f, 0f), new Vector3(0.3f, 0.08f, 0.3f));
        Box(vertices, normals, parts[0], new Vector3(0f, 3.4f, 0.1f), new Vector3(0.3f, 0.9f, 0.25f));
        for (var k = 0; k < 3; k++)
        {
            Box(vertices, normals, parts[k + 1], new Vector3(0f, 3.62f - 0.22f * k, 0.236f), new Vector3(0.18f, 0.18f, 0.02f));
        }
        var result = new Mesh { name = "Traffic lights", indexFormat = IndexFormat.UInt32 };
        result.SetVertices(vertices);
        result.SetNormals(normals);
        result.subMeshCount = parts.Length;
        for (var i = 0; i < parts.Length; i++) result.SetTriangles(parts[i], i);
        result.RecalculateBounds();
        return result;
    }

    static void Box(List<Vector3> vertices, List<Vector3> normals, List<int> triangles, Vector3 centre, Vector3 size)
    {
        for (var face = 0; face < 6; face++)
        {
            var axis = face / 2;
            var sign = face % 2 == 0 ? 1f : -1f;
            var a = (axis + 1) % 3;
            var b = (axis + 2) % 3;
            var normal = Vector3.zero;
            normal[axis] = sign;
            var ua = Vector3.zero;
            ua[a] = 1f;
            var ub = Vector3.zero;
            ub[b] = 1f;
            var start = vertices.Count;
            for (var k = 0; k < 4; k++)
            {
                var sa = k == 1 || k == 2 ? 1f : -1f;
                var sb = k >= 2 ? 1f : -1f;
                vertices.Add(centre + normal * (size[axis] / 2f) + ua * (sa * size[a] / 2f) + ub * (sb * size[b] / 2f));
                normals.Add(normal);
            }
            // Unity draws clockwise triangles as front faces, so flip a quad that faces the wrong way.
            var turned = Vector3.Dot(Vector3.Cross(vertices[start + 1] - vertices[start], vertices[start + 2] - vertices[start]), normal) > 0f;
            if (turned)
            {
                triangles.AddRange(new[] { start, start + 1, start + 2, start, start + 2, start + 3 });
            }
            else
            {
                triangles.AddRange(new[] { start, start + 2, start + 1, start, start + 3, start + 2 });
            }
        }
    }
}
