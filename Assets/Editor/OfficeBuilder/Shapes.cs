using System.Collections.Generic;
using UnityEngine;

// The basic shapes every built piece of the office is made from. UVs are in
// metres, so a material's tiling is the same size on every object.
public static class Shapes
{
    static readonly Vector3[] Axes = { Vector3.right, Vector3.up, Vector3.forward };

    // A box with softened edges. Segments = 0 gives sharp corners.
    public static Mesh Box(Vector3 size, float radius = 0f, int segments = 0)
    {
        var half = size * 0.5f;
        radius = Mathf.Min(radius, Mathf.Min(half.x, Mathf.Min(half.y, half.z)) * 0.999f);
        if (segments <= 0 || radius <= 0f)
        {
            segments = 0;
            radius = 0f;
        }

        var core = half - Vector3.one * radius;
        var vertices = new List<Vector3>();
        var normals = new List<Vector3>();
        var uvs = new List<Vector2>();
        var triangles = new List<int>();

        for (var axis = 0; axis < 3; axis++)
        {
            var u = (axis + 1) % 3;
            var v = (axis + 2) % 3;
            var stepsU = Steps(half[u], radius, segments);
            var stepsV = Steps(half[v], radius, segments);
            for (var side = -1; side <= 1; side += 2)
            {
                var first = vertices.Count;
                foreach (var pv in stepsV)
                {
                    foreach (var pu in stepsU)
                    {
                        var p = Vector3.zero;
                        p[axis] = side * half[axis];
                        p[u] = pu;
                        p[v] = pv;
                        var normal = Axes[axis] * side;
                        if (radius > 0f)
                        {
                            var inner = new Vector3(
                                Mathf.Clamp(p.x, -core.x, core.x),
                                Mathf.Clamp(p.y, -core.y, core.y),
                                Mathf.Clamp(p.z, -core.z, core.z));
                            normal = (p - inner).normalized;
                            p = inner + normal * radius;
                        }
                        vertices.Add(p);
                        normals.Add(normal);
                        // Keep "up" up on walls: the vertical axis always drives V.
                        uvs.Add(axis == 0 ? new Vector2(p.z, p.y) : axis == 1 ? new Vector2(p.x, p.z) : new Vector2(p.x, p.y));
                    }
                }

                var width = stepsU.Count;
                for (var y = 0; y < stepsV.Count - 1; y++)
                {
                    for (var x = 0; x < width - 1; x++)
                    {
                        var a = first + y * width + x;
                        AddQuad(triangles, a, a + 1, a + width + 1, a + width, side > 0);
                    }
                }
            }
        }
        return Finish(vertices, normals, uvs, triangles);
    }

    // A round shape made by spinning an outline of (radius, height) points.
    public static Mesh Lathe(int sides, params Vector2[] outline)
    {
        var vertices = new List<Vector3>();
        var normals = new List<Vector3>();
        var uvs = new List<Vector2>();
        var triangles = new List<int>();
        var length = 0f;

        for (var i = 0; i < outline.Length - 1; i++)
        {
            var a = outline[i];
            var b = outline[i + 1];
            var flat = Normal(a, b);
            var start = i > 0 ? Blend(flat, Normal(outline[i - 1], a)) : flat;
            var end = i < outline.Length - 2 ? Blend(flat, Normal(b, outline[i + 2])) : flat;
            var next = length + Vector2.Distance(a, b);
            var first = vertices.Count;
            for (var s = 0; s <= sides; s++)
            {
                var angle = s * Mathf.PI * 2f / sides;
                var direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
                vertices.Add(direction * a.x + Vector3.up * a.y);
                vertices.Add(direction * b.x + Vector3.up * b.y);
                normals.Add((direction * start.x + Vector3.up * start.y).normalized);
                normals.Add((direction * end.x + Vector3.up * end.y).normalized);
                var around = angle * Mathf.Max(a.x, b.x);
                uvs.Add(new Vector2(around, length));
                uvs.Add(new Vector2(around, next));
            }
            for (var s = 0; s < sides; s++)
            {
                var k = first + s * 2;
                AddQuad(triangles, k, k + 2, k + 3, k + 1, false);
            }
            length = next;
        }
        return Finish(vertices, normals, uvs, triangles);
    }

    public static Mesh Cylinder(float radius, float height, int sides = 24, float topRadius = -1f)
    {
        var top = topRadius < 0f ? radius : topRadius;
        var bevel = Mathf.Min(0.004f, height * 0.2f, radius * 0.3f);
        var h = height * 0.5f;
        return Lathe(sides,
            new Vector2(0f, -h), new Vector2(radius - bevel, -h), new Vector2(radius, -h + bevel),
            new Vector2(top, h - bevel), new Vector2(Mathf.Max(0f, top - bevel), h), new Vector2(0f, h));
    }

    public static Mesh Ball(float radius, int sides = 20)
    {
        var outline = new Vector2[sides / 2 + 1];
        for (var i = 0; i < outline.Length; i++)
        {
            var angle = Mathf.PI * (i / (float)(outline.Length - 1) - 0.5f);
            outline[i] = new Vector2(Mathf.Max(0f, Mathf.Cos(angle)) * radius, Mathf.Sin(angle) * radius);
        }
        return Lathe(sides, outline);
    }

    // A cushion or shell: a rectangle with round corners and soft edges, facing -Z.
    public static Mesh Panel(float width, float height, float depth, float corner, float bend = 0f)
    {
        const int cornerSteps = 7;
        const int edgeSteps = 4;
        const int rings = 5;
        var soft = Mathf.Min(depth * 0.49f, corner * 0.9f);
        var outline = new List<Vector3>();
        var outward = new List<Vector3>();
        for (var quarter = 0; quarter < 4; quarter++)
        {
            var center = new Vector3((quarter == 0 || quarter == 3 ? 1 : -1) * (width / 2 - corner), (quarter < 2 ? 1 : -1) * (height / 2 - corner));
            for (var i = 0; i <= cornerSteps; i++)
            {
                var angle = (quarter + i / (float)cornerSteps) * Mathf.PI / 2;
                var direction = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle));
                outline.Add(center + direction * corner);
                outward.Add(direction);
            }
        }

        var vertices = new List<Vector3>();
        var normals = new List<Vector3>();
        var uvs = new List<Vector2>();
        var triangles = new List<int>();
        var count = outline.Count;
        System.Action<float, float, float, float> ring = (shrink, inset, z, tilt) =>
        {
            for (var i = 0; i < count; i++)
            {
                var point = (outline[i] - outward[i] * inset) * shrink;
                vertices.Add(new Vector3(point.x, point.y, z + point.x * point.x * bend));
                normals.Add((outward[i] * Mathf.Cos(tilt) + Vector3.forward * Mathf.Sin(tilt) - Vector3.right * (2f * bend * point.x * Mathf.Sin(tilt))).normalized);
                uvs.Add(point);
            }
        };
        for (var i = 0; i < rings; i++)
        {
            ring(i / (float)rings, soft, -depth / 2, -Mathf.PI / 2);
        }
        for (var i = 0; i <= edgeSteps; i++)
        {
            var a = i / (float)edgeSteps * Mathf.PI / 2;
            ring(1f, soft * (1f - Mathf.Sin(a)), -depth / 2 + soft * (1f - Mathf.Cos(a)), a - Mathf.PI / 2);
        }
        for (var i = edgeSteps; i >= 0; i--)
        {
            var a = i / (float)edgeSteps * Mathf.PI / 2;
            ring(1f, soft * (1f - Mathf.Sin(a)), depth / 2 - soft * (1f - Mathf.Cos(a)), Mathf.PI / 2 - a);
        }
        for (var i = rings - 1; i >= 0; i--)
        {
            ring(i / (float)rings, soft, depth / 2, Mathf.PI / 2);
        }
        for (var r = 0; r < vertices.Count / count - 1; r++)
        {
            for (var i = 0; i < count; i++)
            {
                var a = r * count + i;
                var b = r * count + (i + 1) % count;
                AddQuad(triangles, a, b, b + count, a + count, false);
            }
        }
        return Finish(vertices, normals, uvs, triangles);
    }

    // A flat card facing -Z with 0..1 UVs, for screens, posters and signs.
    public static Mesh Card(float width, float height)
    {
        var w = width * 0.5f;
        var h = height * 0.5f;
        return Finish(
            new List<Vector3> { new Vector3(-w, -h), new Vector3(w, -h), new Vector3(w, h), new Vector3(-w, h) },
            new List<Vector3> { Vector3.back, Vector3.back, Vector3.back, Vector3.back },
            new List<Vector2> { Vector2.zero, Vector2.right, Vector2.one, Vector2.up },
            new List<int> { 0, 3, 2, 0, 2, 1 });
    }

    // Bends a mesh around the X axis: seat backs, curved screens.
    public static Mesh Bend(Mesh mesh, float depthPerMetreSquared, int axis = 0)
    {
        var vertices = mesh.vertices;
        for (var i = 0; i < vertices.Length; i++)
        {
            var along = vertices[i][axis];
            vertices[i].z += along * along * depthPerMetreSquared;
        }
        mesh.vertices = vertices;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    static List<float> Steps(float half, float radius, int segments)
    {
        var steps = new List<float>();
        if (segments == 0)
        {
            steps.Add(-half);
            steps.Add(half);
            return steps;
        }
        for (var i = 0; i <= segments; i++)
        {
            steps.Add(-half + radius * i / segments);
        }
        for (var i = 0; i <= segments; i++)
        {
            steps.Add(half - radius + radius * i / segments);
        }
        return steps;
    }

    static Vector2 Normal(Vector2 a, Vector2 b)
    {
        var d = (b - a).normalized;
        return new Vector2(d.y, -d.x);
    }

    static Vector2 Blend(Vector2 a, Vector2 b)
    {
        return Vector2.Angle(a, b) < 40f ? (a + b).normalized : a;
    }

    static void AddQuad(List<int> triangles, int a, int b, int c, int d, bool flip)
    {
        if (flip)
        {
            triangles.AddRange(new[] { a, b, c, a, c, d });
        }
        else
        {
            triangles.AddRange(new[] { a, c, b, a, d, c });
        }
    }

    static Mesh Finish(List<Vector3> vertices, List<Vector3> normals, List<Vector2> uvs, List<int> triangles)
    {
        // Point every triangle the way its normals face, whatever order it was added in.
        for (var i = 0; i < triangles.Count; i += 3)
        {
            var a = vertices[triangles[i]];
            var face = Vector3.Cross(vertices[triangles[i + 1]] - a, vertices[triangles[i + 2]] - a);
            var want = normals[triangles[i]] + normals[triangles[i + 1]] + normals[triangles[i + 2]];
            if (Vector3.Dot(face, want) < 0f)
            {
                (triangles[i + 1], triangles[i + 2]) = (triangles[i + 2], triangles[i + 1]);
            }
        }
        var mesh = new Mesh();
        if (vertices.Count > 65000)
        {
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        }
        mesh.SetVertices(vertices);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
        return mesh;
    }
}
