using UnityEngine;

// Builds the cars, the taxi and the bus as rounded meshes at runtime, one per model and paint.
// Submesh 0 is the body, glass, wheels and trim, coloured from the city palette by the UV x value.
// Submesh 1 is the lamps, which glow at night (see Traffic).
public static class VehicleMeshes
{
    const int Tyre = 0, Glass = 7, White = 3, Red = 5, Sides = 16;
    const float Squareness = 0.3f;      // below one: flatter sides and rounder corners

    struct Model
    {
        public string Name;
        public float Length, Width, Low, Glass, Top, CabinBack, CabinFront, Wheel, Axle;
        public bool Cargo, Taxi;
        public int[] Paints;
    }

    struct Section
    {
        public float Z, Bottom, Top, Half;

        public Section(float z, float bottom, float top, float half)
        {
            Z = z;
            Bottom = bottom;
            Top = top;
            Half = half;
        }
    }

    sealed class Shell
    {
        public readonly System.Collections.Generic.List<Vector3> Points = new System.Collections.Generic.List<Vector3>();
        public readonly System.Collections.Generic.List<Vector2> Uvs = new System.Collections.Generic.List<Vector2>();
        public readonly System.Collections.Generic.List<int> Body = new System.Collections.Generic.List<int>();
        public readonly System.Collections.Generic.List<int> Lamps = new System.Collections.Generic.List<int>();

        public int Add(Vector3 at, int colour)
        {
            Points.Add(at);
            Uvs.Add(new Vector2((colour + 0.5f) / 16f, 0.5f));
            return Points.Count - 1;
        }

        // Turns the triangle so that its front faces away from centre.
        public void Tri(System.Collections.Generic.List<int> into, int a, int b, int c, Vector3 centre)
        {
            var normal = Vector3.Cross(Points[b] - Points[a], Points[c] - Points[a]);
            var middle = (Points[a] + Points[b] + Points[c]) / 3f - centre;
            if (Vector3.Dot(normal, middle) < 0f)
            {
                (b, c) = (c, b);
            }
            into.Add(a);
            into.Add(b);
            into.Add(c);
        }

        public void Face(System.Collections.Generic.List<int> into, int colour, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 centre)
        {
            var a = Add(p0, colour);
            var b = Add(p1, colour);
            var c = Add(p2, colour);
            var d = Add(p3, colour);
            Tri(into, a, b, c, centre);
            Tri(into, a, c, d, centre);
        }
    }

    static readonly Model[] Models =
    {
        new Model { Name = "hatchback", Length = 3.9f, Width = 1.75f, Low = 0.86f, Glass = 1.24f, Top = 1.42f,
            CabinBack = -1f, CabinFront = 0.85f, Wheel = 0.31f, Axle = 1.25f, Paints = new[] { 3, 5 } },
        new Model { Name = "saloon", Length = 4.6f, Width = 1.8f, Low = 0.88f, Glass = 1.3f, Top = 1.45f,
            CabinBack = -1.2f, CabinFront = 0.8f, Wheel = 0.32f, Axle = 1.45f, Paints = new[] { 4, 1 } },
        new Model { Name = "suv", Length = 4.6f, Width = 1.9f, Low = 0.95f, Glass = 1.5f, Top = 1.74f,
            CabinBack = -1.3f, CabinFront = 1f, Wheel = 0.37f, Axle = 1.4f, Paints = new[] { 7, 8 } },
        new Model { Name = "van", Length = 5f, Width = 1.95f, Low = 1.05f, Glass = 1.35f, Top = 2.05f,
            CabinBack = 0.6f, CabinFront = 2.2f, Wheel = 0.36f, Axle = 1.6f, Cargo = true, Paints = new[] { 3, 2 } },
        new Model { Name = "taxi", Length = 4.5f, Width = 1.8f, Low = 0.88f, Glass = 1.3f, Top = 1.45f,
            CabinBack = -1.2f, CabinFront = 0.8f, Wheel = 0.32f, Axle = 1.4f, Taxi = true, Paints = new[] { 6, 6 } },
        new Model { Name = "bus", Length = 10.5f, Width = 2.5f, Low = 1f, Glass = 2.8f, Top = 3.2f,
            CabinBack = -5f, CabinFront = 5f, Wheel = 0.5f, Axle = 3.4f, Paints = new[] { 6, 3 } },
    };

    // Calls save with each name, such as "taxi_0", and its new mesh.
    public static void Each(System.Action<string, Mesh> save)
    {
        foreach (var model in Models)
        {
            for (var i = 0; i < model.Paints.Length; i++)
            {
                save(model.Name + "_" + i, Build(model, model.Paints[i]));
            }
        }
    }

    // The mesh for a name such as "suv_1", or null if there is none.
    public static Mesh Make(string name)
    {
        foreach (var model in Models)
        {
            for (var i = 0; i < model.Paints.Length; i++)
            {
                if (model.Name + "_" + i == name)
                {
                    return Build(model, model.Paints[i]);
                }
            }
        }
        return null;
    }

    static Mesh Build(Model m, int paint)
    {
        var s = new Shell();
        var half = m.Width / 2f;
        var front = m.Length / 2f;
        var centre = new Vector3(0f, m.Low / 2f, 0f);

        // Lower body, rounded at both ends.
        Loft(s, s.Body, paint, new[]
        {
            new Section(-front, 0.3f, m.Low - 0.1f, half * 0.86f),
            new Section(-front + 0.3f, 0.26f, m.Low, half),
            new Section(front - 0.3f, 0.26f, m.Low, half),
            new Section(front, 0.3f, m.Low - 0.1f, half * 0.86f)
        });
        if (m.Cargo)
        {
            Loft(s, s.Body, paint, new[]
            {
                new Section(-front, 0.3f, m.Top - 0.25f, half * 0.86f),
                new Section(-front + 0.25f, 0.3f, m.Top, half * 0.96f),
                new Section(m.CabinBack, 0.3f, m.Top, half * 0.96f)
            });
        }

        // Windows wrap the cabin, and the roof sits on top of them.
        Loft(s, s.Body, Glass, new[]
        {
            new Section(m.CabinBack, m.Low - 0.02f, m.Glass - 0.05f, half * 0.9f),
            new Section(m.CabinBack + 0.12f, m.Low - 0.02f, m.Glass, half + 0.004f),
            new Section(m.CabinFront - 0.12f, m.Low - 0.02f, m.Glass, half + 0.004f),
            new Section(m.CabinFront, m.Low - 0.02f, m.Glass - 0.05f, half * 0.9f)
        });
        Loft(s, s.Body, paint, new[]
        {
            new Section(m.CabinBack + 0.25f, m.Glass - 0.02f, m.Top - 0.05f, half * 0.7f),
            new Section(m.CabinBack + 0.4f, m.Glass - 0.02f, m.Top, half * 0.8f),
            new Section(m.CabinFront - 0.4f, m.Glass - 0.02f, m.Top, half * 0.8f),
            new Section(m.CabinFront - 0.25f, m.Glass - 0.02f, m.Top - 0.05f, half * 0.7f)
        });
        if (m.Taxi)
        {
            Box(s, s.Body, White, new Vector3(0f, m.Top + 0.09f, -0.1f), new Vector3(0.7f, 0.18f, 0.3f));
        }

        var width = m.Length > 8f ? 0.3f : 0.24f;
        foreach (var side in new[] { -1f, 1f })
        {
            foreach (var end in new[] { -1f, 1f })
            {
                Wheel(s, new Vector3(side * (half - 0.05f), m.Wheel, end * m.Axle), m.Wheel, width, Tyre);
            }
        }

        var lamp = m.Length > 8f ? 0.5f : 0.3f;
        var height = m.Low * 0.68f;
        foreach (var side in new[] { -1f, 1f })
        {
            Lamp(s, White, new Vector3(side * half * 0.55f, height, front + 0.004f), lamp, 0.12f, centre);
            Lamp(s, Red, new Vector3(side * half * 0.6f, height, -front - 0.004f), lamp, 0.12f, centre);
        }

        var mesh = new Mesh { name = m.Name + "_" + paint };
        mesh.SetVertices(s.Points);
        mesh.SetUVs(0, s.Uvs);
        mesh.subMeshCount = 2;
        mesh.SetTriangles(s.Body, 0);
        mesh.SetTriangles(s.Lamps, 1);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    // Sections one after the other along z, each a rounded rectangle. The ends are capped.
    static void Loft(Shell s, System.Collections.Generic.List<int> into, int colour, Section[] sections)
    {
        var centre = Vector3.zero;
        foreach (var q in sections)
        {
            centre.y += (q.Bottom + q.Top) / 2f / sections.Length;
        }
        centre.z = (sections[0].Z + sections[sections.Length - 1].Z) / 2f;

        var rings = new int[sections.Length][];
        for (var i = 0; i < sections.Length; i++)
        {
            rings[i] = Ring(s, sections[i], colour);
        }
        for (var i = 0; i < sections.Length - 1; i++)
        {
            for (var k = 0; k < Sides; k++)
            {
                var next = (k + 1) % Sides;
                s.Tri(into, rings[i][k], rings[i + 1][k], rings[i][next], centre);
                s.Tri(into, rings[i][next], rings[i + 1][k], rings[i + 1][next], centre);
            }
        }
        Cap(s, into, rings[0], sections[0], colour, centre);
        Cap(s, into, rings[rings.Length - 1], sections[sections.Length - 1], colour, centre);
    }

    static int[] Ring(Shell s, Section q, int colour)
    {
        var ring = new int[Sides];
        var mid = (q.Bottom + q.Top) / 2f;
        var rise = (q.Top - q.Bottom) / 2f;
        for (var i = 0; i < Sides; i++)
        {
            var t = Mathf.PI * 2f * i / Sides;
            var at = new Vector3(q.Half * Superellipse(Mathf.Cos(t)), mid + rise * Superellipse(Mathf.Sin(t)), q.Z);
            ring[i] = s.Add(at, colour);
        }
        return ring;
    }

    static float Superellipse(float v) => Mathf.Sign(v) * Mathf.Pow(Mathf.Abs(v), Squareness);

    static void Cap(Shell s, System.Collections.Generic.List<int> into, int[] ring, Section q, int colour, Vector3 centre)
    {
        var middle = s.Add(new Vector3(0f, (q.Bottom + q.Top) / 2f, q.Z), colour);
        for (var k = 0; k < Sides; k++)
        {
            s.Tri(into, middle, ring[k], ring[(k + 1) % Sides], centre);
        }
    }

    // A wheel: a short cylinder along x, with its centre at the given place.
    static void Wheel(Shell s, Vector3 at, float radius, float width, int colour)
    {
        const int n = 12;
        var ends = new[] { at.x - width / 2f, at.x + width / 2f };
        var rings = new int[2][];
        for (var e = 0; e < 2; e++)
        {
            rings[e] = new int[n];
            for (var i = 0; i < n; i++)
            {
                var t = Mathf.PI * 2f * i / n;
                rings[e][i] = s.Add(new Vector3(ends[e], at.y + radius * Mathf.Cos(t), at.z + radius * Mathf.Sin(t)), colour);
            }
        }
        for (var i = 0; i < n; i++)
        {
            var next = (i + 1) % n;
            s.Tri(s.Body, rings[0][i], rings[1][i], rings[0][next], at);
            s.Tri(s.Body, rings[0][next], rings[1][i], rings[1][next], at);
        }
        foreach (var e in new[] { 0, 1 })
        {
            var middle = s.Add(new Vector3(ends[e], at.y, at.z), colour);
            for (var i = 0; i < n; i++)
            {
                s.Tri(s.Body, middle, rings[e][i], rings[e][(i + 1) % n], at);
            }
        }
    }

    static void Lamp(Shell s, int colour, Vector3 at, float width, float height, Vector3 centre)
    {
        var a = at + new Vector3(-width / 2f, -height / 2f, 0f);
        var b = at + new Vector3(width / 2f, -height / 2f, 0f);
        var c = at + new Vector3(width / 2f, height / 2f, 0f);
        var d = at + new Vector3(-width / 2f, height / 2f, 0f);
        s.Face(s.Lamps, colour, a, b, c, d, centre);
    }

    static void Box(Shell s, System.Collections.Generic.List<int> into, int colour, Vector3 at, Vector3 size)
    {
        var h = size / 2f;
        var x0 = at.x - h.x; var x1 = at.x + h.x;
        var y0 = at.y - h.y; var y1 = at.y + h.y;
        var z0 = at.z - h.z; var z1 = at.z + h.z;
        s.Face(into, colour, new Vector3(x0, y0, z0), new Vector3(x0, y1, z0), new Vector3(x0, y1, z1), new Vector3(x0, y0, z1), at);
        s.Face(into, colour, new Vector3(x1, y0, z0), new Vector3(x1, y0, z1), new Vector3(x1, y1, z1), new Vector3(x1, y1, z0), at);
        s.Face(into, colour, new Vector3(x0, y0, z0), new Vector3(x0, y0, z1), new Vector3(x1, y0, z1), new Vector3(x1, y0, z0), at);
        s.Face(into, colour, new Vector3(x0, y1, z0), new Vector3(x1, y1, z0), new Vector3(x1, y1, z1), new Vector3(x0, y1, z1), at);
        s.Face(into, colour, new Vector3(x0, y0, z0), new Vector3(x1, y0, z0), new Vector3(x1, y1, z0), new Vector3(x0, y1, z0), at);
        s.Face(into, colour, new Vector3(x0, y0, z1), new Vector3(x0, y1, z1), new Vector3(x1, y1, z1), new Vector3(x1, y0, z1), at);
    }
}
