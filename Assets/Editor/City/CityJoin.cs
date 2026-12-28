using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// Collects the city's boxes and shapes, one list per material, and saves each list as one mesh.
// The whole city then costs one draw call per material, not one per building.
public sealed class CityJoin
{
    public const string Folder = "Assets/Office/Meshes/City";

    sealed class Part
    {
        public readonly List<Vector3> Vertices = new List<Vector3>();
        public readonly List<Vector3> Normals = new List<Vector3>();
        public readonly List<Vector2> Uvs = new List<Vector2>();
        public readonly List<int> Triangles = new List<int>();
    }

    readonly Dictionary<Material, Part> parts = new Dictionary<Material, Part>();

    // The uv of one of the 16 paints in the vehicle palette.
    public static Vector2 Paint(int colour) => new Vector2((colour + 0.5f) / 16f, 0.5f);

    // A box between two corners. Its faces are textured in metres, so a facade lines up across the wall.
    public void Box(Material material, Vector3 a, Vector3 b, Vector2 shift = default)
    {
        Cuboid(material, a, b, shift, false);
    }

    // A box in one flat colour of the palette, for cars and people.
    public void Solid(Material material, Vector3 a, Vector3 b, int colour)
    {
        Cuboid(material, a, b, Paint(colour), true);
    }

    // A shape from Shapes, such as a ball or a cylinder, set down at a place and stretched.
    public void Add(Material material, Mesh mesh, Vector3 at, Vector3 scale, Quaternion rotation)
    {
        var part = Get(material);
        var matrix = Matrix4x4.TRS(at, rotation, scale);
        var first = part.Vertices.Count;
        var vertices = mesh.vertices;
        var normals = mesh.normals;
        var uvs = mesh.uv;
        for (var i = 0; i < vertices.Length; i++)
        {
            part.Vertices.Add(matrix.MultiplyPoint3x4(vertices[i]));
            part.Normals.Add(normals.Length == vertices.Length ? matrix.MultiplyVector(normals[i]).normalized : Vector3.up);
            part.Uvs.Add(uvs.Length == vertices.Length ? uvs[i] : Vector2.zero);
        }
        foreach (var index in mesh.triangles)
        {
            part.Triangles.Add(first + index);
        }
    }

    // The one shape made for a material, or null if nothing was drawn in it. Not saved.
    public Mesh ToMesh(string name, Material material)
    {
        return parts.TryGetValue(material, out var part) ? Build(name, part) : null;
    }

    // Saves each material's shape as an asset, and puts one object per material under the parent.
    public void Place(Transform parent, string name)
    {
        foreach (var pair in parts)
        {
            var title = name + " " + pair.Key.name;
            var mesh = Save(Build(title, pair.Value), $"{Folder}/{title}.asset");
            var go = new GameObject(title);
            go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = pair.Key;
            renderer.receiveGI = ReceiveGI.LightProbes;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
        }
    }

    // Saves a mesh as an asset, or changes the one already there, and returns the asset.
    public static Mesh Save(Mesh mesh, string path)
    {
        Directory.CreateDirectory(Folder);
        var saved = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (saved == null)
        {
            AssetDatabase.CreateAsset(mesh, path);
            return mesh;
        }
        // Change the file in place, so that scenes which refer to it keep working.
        EditorUtility.CopySerialized(mesh, saved);
        Object.DestroyImmediate(mesh);
        AssetDatabase.SaveAssetIfDirty(saved);
        return saved;
    }

    static Mesh Build(string name, Part part)
    {
        var mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32 };
        mesh.SetVertices(part.Vertices);
        mesh.SetNormals(part.Normals);
        mesh.SetUVs(0, part.Uvs);
        mesh.SetTriangles(part.Triangles, 0);
        mesh.RecalculateBounds();
        return mesh;
    }

    void Cuboid(Material material, Vector3 a, Vector3 b, Vector2 uv, bool flat)
    {
        var part = Get(material);
        var min = Vector3.Min(a, b);
        var max = Vector3.Max(a, b);
        var x0 = min.x;
        var y0 = min.y;
        var z0 = min.z;
        var x1 = max.x;
        var y1 = max.y;
        var z1 = max.z;
        Quad(part, new Vector3(x1, y0, z0), new Vector3(x1, y1, z0), new Vector3(x1, y1, z1), new Vector3(x1, y0, z1), Vector3.right, uv, flat);
        Quad(part, new Vector3(x0, y0, z1), new Vector3(x0, y1, z1), new Vector3(x0, y1, z0), new Vector3(x0, y0, z0), Vector3.left, uv, flat);
        Quad(part, new Vector3(x0, y1, z0), new Vector3(x0, y1, z1), new Vector3(x1, y1, z1), new Vector3(x1, y1, z0), Vector3.up, uv, flat);
        Quad(part, new Vector3(x0, y0, z1), new Vector3(x0, y0, z0), new Vector3(x1, y0, z0), new Vector3(x1, y0, z1), Vector3.down, uv, flat);
        Quad(part, new Vector3(x0, y0, z0), new Vector3(x0, y1, z0), new Vector3(x1, y1, z0), new Vector3(x1, y0, z0), Vector3.back, uv, flat);
        Quad(part, new Vector3(x1, y0, z1), new Vector3(x1, y1, z1), new Vector3(x0, y1, z1), new Vector3(x0, y0, z1), Vector3.forward, uv, flat);
    }

    static void Quad(Part part, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 normal, Vector2 uv, bool flat)
    {
        var first = part.Vertices.Count;
        foreach (var p in new[] { a, b, c, d })
        {
            part.Vertices.Add(p);
            part.Normals.Add(normal);
            part.Uvs.Add(flat ? uv : Map(p, normal) + uv);
        }
        // Triangles face the way the normal points, as Unity reads them.
        var front = Vector3.Dot(Vector3.Cross(b - a, c - a), normal) > 0f;
        if (front)
        {
            part.Triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
        }
        else
        {
            part.Triangles.AddRange(new[] { first, first + 2, first + 1, first, first + 3, first + 2 });
        }
    }

    static Vector2 Map(Vector3 p, Vector3 normal)
    {
        if (Mathf.Abs(normal.x) > 0.5f) return new Vector2(p.z, p.y);
        return Mathf.Abs(normal.y) > 0.5f ? new Vector2(p.x, p.z) : new Vector2(p.x, p.y);
    }

    Part Get(Material material)
    {
        if (!parts.TryGetValue(material, out var part))
        {
            parts[material] = part = new Part();
        }
        return part;
    }
}
