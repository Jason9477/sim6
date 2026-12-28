using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

// The flat faces of the city, collected by material, so that each material is drawn in one go.
// An outline is a ring of corners seen from above, without dents. Its y is the world's z.
public class CityMesh
{
    class Faces
    {
        public readonly List<Vector3> Points = new List<Vector3>();
        public readonly List<Vector3> Normals = new List<Vector3>();
        public readonly List<Vector2> Uvs = new List<Vector2>();
        public readonly List<int> Triangles = new List<int>();
    }

    readonly Dictionary<Material, Faces> faces = new Dictionary<Material, Faces>();

    public void AddTo(Piece piece)
    {
        foreach (var pair in faces)
        {
            var mesh = new Mesh { indexFormat = IndexFormat.UInt32 };
            mesh.SetVertices(pair.Value.Points);
            mesh.SetNormals(pair.Value.Normals);
            mesh.SetUVs(0, pair.Value.Uvs);
            mesh.SetTriangles(pair.Value.Triangles, 0);
            piece.Add(mesh, pair.Key, Vector3.zero);
        }
    }

    // Walls with windows. U counts bays and V counts floors, so windows never end in the middle
    // at a corner. The high outline can be smaller than the low one.
    public void Walls(Material material, Vector2[] low, Vector2[] high, float bottom, float top, float bay, int floors, Vector2Int shift = default, bool round = false)
    {
        var middle = Area(low).center;
        var at = shift.x;
        for (var i = 0; i < low.Length; i++)
        {
            var j = (i + 1) % low.Length;
            var corners = new[] { At(low[i], bottom), At(low[j], bottom), At(high[j], top), At(high[i], top) };
            var along = corners[1] - corners[0];
            var bays = Mathf.Max(1, Mathf.RoundToInt(along.magnitude / bay));
            var normal = Vector3.Cross(along, corners[3] - corners[0]).normalized;
            if (Vector3.Dot(normal, corners[0] - At(middle, bottom)) < 0f)
            {
                normal = -normal;
            }
            var normals = Same(normal, 4);
            if (round)
            {
                normals[0] = normals[3] = At(low[i] - middle, 0f).normalized;
                normals[1] = normals[2] = At(low[j] - middle, 0f).normalized;
            }
            var uvs = new Vector2[4];
            for (var k = 0; k < 4; k++)
            {
                uvs[k] = new Vector2(at + Vector3.Dot(corners[k] - corners[0], along) / along.sqrMagnitude * bays, shift.y + (k < 2 ? 0 : floors));
            }
            Face(material, corners, normals, uvs);
            at += bays;
        }
    }

    public void Cap(Material material, Vector2[] outline, float height, bool down = false)
    {
        Face(material, outline.Select(p => At(p, height)).ToArray(), Same(down ? Vector3.down : Vector3.up, outline.Length), outline);
    }

    // A solid slab. Its sides take their colour from just inside the edge.
    public void Plate(Material material, Vector2[] outline, float bottom, float top)
    {
        Cap(material, outline, top);
        Cap(material, outline, bottom, true);
        for (var i = 0; i < outline.Length; i++)
        {
            var a = outline[i];
            var b = outline[(i + 1) % outline.Length];
            var normal = Outward(outline, i);
            Face(material, new[] { At(a, bottom), At(b, bottom), At(b, top), At(a, top) }, Same(At(normal, 0f), 4),
                new[] { a - normal * 0.25f, b - normal * 0.25f, b - normal * 0.02f, a - normal * 0.02f });
        }
    }

    // The low wall around a roof.
    public void Rim(Material material, Vector2[] outline, float bottom, float height, float width)
    {
        var inner = Shrink(outline, width);
        var top = bottom + height;
        for (var i = 0; i < outline.Length; i++)
        {
            var j = (i + 1) % outline.Length;
            var normal = At(Outward(outline, i), 0f);
            Upright(material, outline[i], outline[j], bottom, top, normal);
            Upright(material, inner[i], inner[j], bottom, top, -normal);
            var ring = new[] { outline[i], outline[j], inner[j], inner[i] };
            Face(material, ring.Select(p => At(p, top)).ToArray(), Same(Vector3.up, 4), ring);
        }
    }

    void Upright(Material material, Vector2 a, Vector2 b, float bottom, float top, Vector3 normal)
    {
        var length = Vector2.Distance(a, b);
        Face(material, new[] { At(a, bottom), At(b, bottom), At(b, top), At(a, top) }, Same(normal, 4),
            new[] { new Vector2(0f, bottom), new Vector2(length, bottom), new Vector2(length, top), new Vector2(0f, top) });
    }

    // Every triangle is turned to face its normal.
    void Face(Material material, Vector3[] points, Vector3[] normals, Vector2[] uvs)
    {
        if (!faces.TryGetValue(material, out var list))
        {
            faces[material] = list = new Faces();
        }
        var first = list.Points.Count;
        list.Points.AddRange(points);
        list.Normals.AddRange(normals);
        list.Uvs.AddRange(uvs);
        for (var i = 2; i < points.Length; i++)
        {
            var front = Vector3.Dot(Vector3.Cross(points[i - 1] - points[0], points[i] - points[0]), normals[0]) > 0f;
            list.Triangles.Add(first);
            list.Triangles.Add(first + (front ? i - 1 : i));
            list.Triangles.Add(first + (front ? i : i - 1));
        }
    }

    public static Vector2[] Corners(Rect area) =>
        new[] { area.min, new Vector2(area.xMax, area.yMin), area.max, new Vector2(area.xMin, area.yMax) };

    // One step cuts the corners off straight.
    public static Vector2[] Rounded(Rect area, float radius, int steps)
    {
        var points = new List<Vector2>();
        for (var quarter = 0; quarter < 4; quarter++)
        {
            var center = new Vector2(quarter == 0 || quarter == 3 ? area.xMax - radius : area.xMin + radius, quarter < 2 ? area.yMax - radius : area.yMin + radius);
            for (var i = 0; i <= steps; i++)
            {
                var angle = (quarter + i / (float)steps) * Mathf.PI / 2f;
                points.Add(center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius);
            }
        }
        return points.ToArray();
    }

    public static Vector2[] Circle(Vector2 center, float radius, int sides)
    {
        var points = new Vector2[sides];
        for (var i = 0; i < sides; i++)
        {
            var angle = i * Mathf.PI * 2f / sides;
            points[i] = center + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
        }
        return points;
    }

    // Moves every side in by this many metres, or out when it is negative.
    public static Vector2[] Shrink(Vector2[] outline, float metres)
    {
        var area = Area(outline);
        var scale = new Vector2(1f - 2f * metres / area.width, 1f - 2f * metres / area.height);
        return outline.Select(p => area.center + Vector2.Scale(p - area.center, scale)).ToArray();
    }

    public static Rect Area(Vector2[] outline) =>
        Rect.MinMaxRect(outline.Min(p => p.x), outline.Min(p => p.y), outline.Max(p => p.x), outline.Max(p => p.y));

    static Vector2 Outward(Vector2[] outline, int side)
    {
        var a = outline[side];
        var along = outline[(side + 1) % outline.Length] - a;
        var normal = new Vector2(along.y, -along.x).normalized;
        return Vector2.Dot(normal, a - Area(outline).center) < 0f ? -normal : normal;
    }

    static Vector3 At(Vector2 point, float height) => new Vector3(point.x, height, point.y);

    static Vector3[] Same(Vector3 normal, int count) => Enumerable.Repeat(normal, count).ToArray();
}
