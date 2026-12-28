using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// Collects shapes, joins the ones that share a material, and saves the result
// as one prefab. Fewer objects keeps a full office fast to draw.
public class Piece
{
    public const string PrefabFolder = "Assets/Office/Prefabs";
    public const string MeshFolder = "Assets/Office/Meshes";

    readonly string name;
    readonly List<Material> materials = new List<Material>();
    readonly Dictionary<Material, List<CombineInstance>> parts = new Dictionary<Material, List<CombineInstance>>();

    public Piece(string name)
    {
        this.name = name;
    }

    public Piece Add(Mesh mesh, Material material, Vector3 position, Vector3 rotation = default, float scale = 1f)
    {
        if (!parts.TryGetValue(material, out var list))
        {
            parts[material] = list = new List<CombineInstance>();
            materials.Add(material);
        }
        list.Add(new CombineInstance
        {
            mesh = mesh,
            transform = Matrix4x4.TRS(position, Quaternion.Euler(rotation), Vector3.one * scale)
        });
        return this;
    }

    // For shapes that need squashing, such as basins and toilet bowls.
    public Piece AddScaled(Mesh mesh, Material material, Vector3 position, Vector3 scale, Vector3 rotation = default)
    {
        Add(mesh, material, position, rotation);
        var list = parts[material];
        var last = list[list.Count - 1];
        last.transform = Matrix4x4.TRS(position, Quaternion.Euler(rotation), scale);
        list[list.Count - 1] = last;
        return this;
    }

    public Piece Box(Material material, Vector3 position, Vector3 size, float radius = 0.004f, Vector3 rotation = default)
    {
        return Add(Shapes.Box(size, radius, radius > 0.012f ? 4 : 2), material, position, rotation);
    }

    public Piece Rod(Material material, Vector3 from, Vector3 to, float radius, int sides = 12)
    {
        var mesh = Shapes.Cylinder(radius, Vector3.Distance(from, to), sides);
        return Add(mesh, material, (from + to) * 0.5f, Quaternion.FromToRotation(Vector3.up, to - from).eulerAngles);
    }

    // Saves the piece as a prefab. A lit piece gets its own area in the lightmap;
    // the rest are lit by the room's light probes, which suits small objects.
    public GameObject Save(bool lightmapped = false, bool collider = true)
    {
        Directory.CreateDirectory(PrefabFolder);
        Directory.CreateDirectory(MeshFolder);

        var layers = new List<CombineInstance>();
        foreach (var material in materials)
        {
            var joined = new Mesh { indexFormat = IndexFormat.UInt32 };
            joined.CombineMeshes(parts[material].ToArray(), true, true);
            layers.Add(new CombineInstance { mesh = joined, transform = Matrix4x4.identity });
        }
        var mesh = new Mesh { name = name, indexFormat = IndexFormat.UInt32 };
        mesh.CombineMeshes(layers.ToArray(), false, false);
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
        if (lightmapped)
        {
            Unwrapping.GenerateSecondaryUVSet(mesh);
        }

        var meshPath = $"{MeshFolder}/{name}.asset";
        var saved = AssetDatabase.LoadAssetAtPath<Mesh>(meshPath);
        if (saved != null)
        {
            // Change the file in place. Deleting it first can leave a prefab without its shape.
            EditorUtility.CopySerialized(mesh, saved);
            Object.DestroyImmediate(mesh);
            mesh = saved;
            AssetDatabase.SaveAssetIfDirty(mesh);
        }
        else
        {
            AssetDatabase.CreateAsset(mesh, meshPath);
        }

        var root = new GameObject(name);
        root.AddComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = root.AddComponent<MeshRenderer>();
        renderer.sharedMaterials = materials.ToArray();
        renderer.receiveGI = lightmapped ? ReceiveGI.Lightmaps : ReceiveGI.LightProbes;
        GameObjectUtility.SetStaticEditorFlags(root, StaticEditorFlags.ContributeGI
            | StaticEditorFlags.BatchingStatic | StaticEditorFlags.ReflectionProbeStatic);
        if (collider)
        {
            var box = root.AddComponent<BoxCollider>();
            box.center = mesh.bounds.center;
            box.size = mesh.bounds.size;
        }

        var prefab = PrefabUtility.SaveAsPrefabAsset(root, $"{PrefabFolder}/{name}.prefab");
        Object.DestroyImmediate(root);
        return prefab;
    }
}
