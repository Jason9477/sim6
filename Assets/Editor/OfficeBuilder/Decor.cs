using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// What makes the rooms feel expensive: soft light washing down from hidden ledges, ring lamps
// over the lounges, and large, quiet pictures.
public static class Decor
{
    static Transform root;

    public static void Build(Transform parent)
    {
        root = parent;
        // Light ledges along the solid walls: x of the wall, from z, to z, and which side.
        Ledge(13.5f, 12.1f, 20.9f, -1);
        Ledge(13.5f, 12.1f, 20.9f, 1);
        Ledge(27f, 12.1f, 20.9f, -1);
        Ledge(27f, 12.1f, 20.9f, 1);
        Ledge(12f, 0.1f, 8.9f, -1);
        Ledge(12f, 0.1f, 8.9f, 1);
        Ledge(27f, 0.1f, 8.9f, 1);

        Rings("Lounge Rings", new Vector3(29.6f, 2.75f, 15f), 0.75f, 0.45f);
        Rings("Reception Rings", new Vector3(33.7f, 2.8f, 1.9f), 0.95f, 0.6f);

        Rings("Table Rings", new Vector3(4.3f, 3.08f, 4.5f), 0.7f, 0.42f);
        Rings("Table Rings", new Vector3(7.7f, 3.08f, 4.5f), 0.7f, 0.42f);

        // Reception: oak slats on one side of the name, a living wall on the other.
        Slats(new Vector3(27.1f, 0f, 1.25f), 2.1f);
        LivingWall(new Vector3(27.1f, 1.75f, 7.75f), new Vector2(1.9f, 2.7f));
        // The boss's wall screen hangs on marble in a brass frame.
        Slab(new Vector3(27.1f, 1.68f, 15f), new Vector2(3.9f, 2.9f));
        FloorLamp(new Vector3(28.15f, 0f, 16.75f));

        for (var i = 0; i < 3; i++)
        {
            PictureLight(new Vector3(20.75f + i * 1.6f, 2.62f, 9.1f));
            Picture(i, new Vector3(20.75f + i * 1.6f, 1.75f, 9.1f), 180f, new Vector2(1.15f, 1.45f));
        }
        Picture(3, new Vector3(12.11f, 1.75f, 5.4f), 270f, new Vector2(2.4f, 1.3f));
    }

    // Oak slats from floor to ceiling over a dark back, on a wall that looks east.
    static void Slats(Vector3 at, float wide)
    {
        var piece = new Piece("OakSlats");
        const float high = Building.Height - 0.24f;
        piece.Box(Mats.Charcoal, new Vector3(0f, high / 2f, 0.004f), new Vector3(wide, high, 0.008f), 0f);
        var count = Mathf.RoundToInt(wide / 0.075f);
        for (var i = 0; i < count; i++)
        {
            piece.Box(Mats.Oak, new Vector3((i + 0.5f) * wide / count - wide / 2f, high / 2f, 0.026f), new Vector3(0.036f, high, 0.036f), 0.003f);
        }
        foreach (var side in new[] { -1f, 1f })
        {
            piece.Box(Mats.Brass, new Vector3(side * (wide / 2f + 0.006f), high / 2f, 0.024f), new Vector3(0.012f, high, 0.048f), 0.001f);
        }
        Stand(piece, "Oak Slats", at, 90f);
    }

    // Leaves of four greens in a brass frame, on a wall that looks east.
    static void LivingWall(Vector3 at, Vector2 size)
    {
        var random = new System.Random(5);
        float Pick(float from, float to) => Mathf.Lerp(from, to, (float)random.NextDouble());
        var points = new List<Vector3>();
        var normals = new List<Vector3>();
        var uvs = new List<Vector2>();
        var triangles = new List<int>();
        const float step = 0.15f;
        for (var y = -size.y / 2f + 0.1f; y < size.y / 2f - 0.06f; y += step)
        {
            for (var x = -size.x / 2f + 0.1f; x < size.x / 2f - 0.06f; x += step)
            {
                var middle = new Vector3(x + Pick(-0.04f, 0.04f), y + Pick(-0.04f, 0.04f), Pick(0.05f, 0.13f));
                var turn = Quaternion.LookRotation(new Vector3(Pick(-0.7f, 0.7f), Pick(-0.2f, 0.9f), 1f)) * Quaternion.Euler(0f, 0f, Pick(0f, 360f));
                // Large patches of one kind, as a gardener plants them.
                var kind = Mathf.PerlinNoise(x * 1.1f + 7f, y * 1.1f + 3f);
                var tile = kind < 0.4f ? new Vector2(0f, 0f) : kind < 0.5f ? new Vector2(0f, 0.5f) : kind < 0.6f ? new Vector2(0.5f, 0f) : new Vector2(0.5f, 0.5f);
                var half = Pick(0.13f, 0.19f);
                var first = points.Count;
                foreach (var corner in new[] { new Vector2(-1, -1), new Vector2(-1, 1), new Vector2(1, 1), new Vector2(1, -1) })
                {
                    points.Add(middle + turn * (corner * half));
                    normals.Add((turn * Vector3.forward + Vector3.forward + Vector3.up * 0.4f).normalized);
                    uvs.Add(tile + (corner + Vector2.one) * 0.25f);
                }
                triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
            }
        }
        var leaves = new Mesh { name = "Living wall leaves" };
        leaves.SetVertices(points);
        leaves.SetNormals(normals);
        leaves.SetUVs(0, uvs);
        leaves.SetTriangles(triangles, 0);
        leaves.RecalculateTangents();
        leaves.RecalculateBounds();
        var piece = new Piece("LivingWall");
        piece.Box(Mats.LeavesDark, new Vector3(0f, 0f, 0.02f), new Vector3(size.x, size.y, 0.04f), 0f);
        Frame(piece, size, 0.09f);
        piece.Add(leaves, Mats.Foliage, Vector3.zero);
        Stand(piece, "Living Wall", at, 90f, false);
        var light = Glow("Living Wall Light", LightType.Spot, at + new Vector3(1.3f, 1.6f, 0f), 14f);
        light.spotAngle = 75f;
        light.transform.rotation = Quaternion.LookRotation(at + Vector3.down * 0.3f - light.transform.position);
    }

    static void Frame(Piece piece, Vector2 size, float deep)
    {
        foreach (var side in new[] { -1f, 1f })
        {
            piece.Box(Mats.Brass, new Vector3(side * (size.x / 2f + 0.007f), 0f, deep / 2f), new Vector3(0.014f, size.y + 0.028f, deep), 0.001f);
            piece.Box(Mats.Brass, new Vector3(0f, side * (size.y / 2f + 0.007f), deep / 2f), new Vector3(size.x, 0.014f, deep), 0.001f);
        }
    }

    static void Slab(Vector3 at, Vector2 size)
    {
        var piece = new Piece("MarbleSlab");
        piece.Box(Mats.Marble, new Vector3(0f, 0f, 0.006f), new Vector3(size.x, size.y, 0.012f), 0f);
        Frame(piece, size, 0.016f);
        Stand(piece, "Marble Slab", at, 90f);
    }

    // A slim brass stem that bends over the sofa table, with a white globe.
    static void FloorLamp(Vector3 at)
    {
        var piece = new Piece("GlobeLamp");
        piece.Add(Shapes.Cylinder(0.15f, 0.025f, 40), Mats.Marble, new Vector3(0f, 0.0125f, 0f));
        piece.Rod(Mats.Brass, new Vector3(0f, 0.02f, 0f), new Vector3(0f, 1.45f, 0f), 0.009f);
        piece.Add(Shapes.Cylinder(0.035f, 0.03f, 24), Mats.Brass, new Vector3(0f, 1.455f, 0f));
        piece.Add(Shapes.Ball(0.13f, 32), Mats.LightPanel, new Vector3(0f, 1.59f, 0f));
        Stand(piece, "Globe Lamp", at, 0f, false);
        Glow("Globe Light", LightType.Point, at + Vector3.up * 1.59f, 1.4f).range = 5f;
    }

    static void PictureLight(Vector3 at)
    {
        var piece = new Piece("PictureLight");
        piece.Rod(Mats.Brass, new Vector3(0f, 0f, 0f), new Vector3(0f, 0.03f, 0.14f), 0.005f);
        piece.Rod(Mats.Brass, new Vector3(-0.28f, 0.03f, 0.14f), new Vector3(0.28f, 0.03f, 0.14f), 0.013f);
        piece.Box(Mats.LightPanel, new Vector3(0f, 0.018f, 0.138f), new Vector3(0.52f, 0.006f, 0.012f), 0f);
        Stand(piece, "Picture Light", at, 0f, false);
        var light = Glow("Picture Light", LightType.Spot, at + new Vector3(0f, 0.03f, 0.16f), 5f);
        light.spotAngle = 100f;
        light.transform.rotation = Quaternion.LookRotation(new Vector3(0f, -1f, -0.35f));
    }

    // A white ledge just below the ceiling, with a strip of light lying on it.
    static void Ledge(float wall, float from, float to, int side)
    {
        var length = to - from;
        var piece = new Piece($"LightLedge{length * 100:0}");
        piece.Box(Mats.White, new Vector3(0, 0, 0), new Vector3(0.2f, 0.025f, length), 0f);
        piece.Box(Mats.White, new Vector3(0.09f, 0.03f, 0), new Vector3(0.02f, 0.05f, length), 0f);
        piece.Box(Mats.LightPanel, new Vector3(0, 0.02f, 0), new Vector3(0.05f, 0.015f, length), 0f);
        var at = new Vector3(wall + side * 0.2f, Building.Height - 0.2f, (from + to) / 2f);
        Stand(piece, "Light Ledge", at, side > 0 ? 0f : 180f);
        var parts = Mathf.CeilToInt(length / 5f);
        for (var i = 0; i < parts; i++)
        {
            var light = Glow("Ledge Light", LightType.Rectangle, new Vector3(at.x, at.y + 0.05f, from + length / parts * (i + 0.5f)), 16f);
            light.areaSize = new Vector2(0.1f, length / parts);
            light.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
        }
    }

    static Light Glow(string name, LightType type, Vector3 at, float strength)
    {
        var light = new GameObject(name).AddComponent<Light>();
        light.transform.SetParent(root, false);
        light.transform.position = at;
        light.type = type;
        light.color = new Color(1f, 0.965f, 0.91f);
        light.intensity = strength;
        light.range = 9f;
        light.lightmapBakeType = LightmapBakeType.Baked;
        light.shadows = LightShadows.Soft;
        return light;
    }

    // Two slim rings on thin cables, one lower than the other.
    static void Rings(string name, Vector3 at, float large, float small)
    {
        var piece = new Piece(name.Replace(" ", ""));
        var second = new Vector3(large * 0.45f, -0.32f, large * 0.2f);
        foreach (var (middle, radius) in new[] { (Vector3.zero, large), (second, small) })
        {
            piece.Add(Band(radius, 0.028f, 0.05f), Mats.Aluminium, middle);
            piece.Add(Band(radius, 0.022f, 0.012f), Mats.LightPanel, middle + Vector3.down * 0.03f);
            for (var i = 0; i < 3; i++)
            {
                var turn = i * Mathf.PI * 2f / 3f;
                var end = middle + new Vector3(Mathf.Cos(turn) * radius, 0.02f, Mathf.Sin(turn) * radius);
                piece.Rod(Mats.Steel, end, new Vector3(end.x, Building.Height - at.y, end.z), 0.0025f, 5);
            }
        }
        Stand(piece, name, at, 0f, false);
        var light = Glow("Ring Light", LightType.Disc, at + Vector3.down * 0.06f, 5f);
        light.areaSize = Vector2.one * large;
        light.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }

    static Mesh Band(float radius, float thick, float high)
    {
        const int sides = 72;
        var name = $"Band{radius * 100:0}x{thick * 1000:0}x{high * 1000:0}";
        var points = new List<Vector3>();
        var triangles = new List<int>();
        var corners = new[] { new Vector2(-1, -1), new Vector2(1, -1), new Vector2(1, 1), new Vector2(-1, 1) };
        for (var i = 0; i < sides; i++)
        {
            for (var side = 0; side < 4; side++)
            {
                var first = points.Count;
                foreach (var step in new[] { i, i + 1 })
                {
                    var turn = step * Mathf.PI * 2f / sides;
                    foreach (var corner in new[] { corners[side], corners[(side + 1) % 4] })
                    {
                        var out_ = radius + corner.x * thick / 2f;
                        points.Add(new Vector3(Mathf.Cos(turn) * out_, corner.y * high / 2f, Mathf.Sin(turn) * out_));
                    }
                }
                triangles.AddRange(new[] { first, first + 1, first + 2, first + 1, first + 3, first + 2 });
            }
        }
        var mesh = new Mesh { name = name };
        mesh.SetVertices(points);
        mesh.SetUVs(0, points.ConvertAll(p => new Vector2(p.x, p.z)));
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
        return mesh;
    }

    // A picture behind a wide white mount, in a thin oak frame. yaw: 180 looks north, 270 east.
    static void Picture(int number, Vector3 at, float yaw, Vector2 size)
    {
        var piece = new Piece("Picture" + number);
        const float frame = 0.02f;
        piece.Box(Mats.Paper, Vector3.zero, new Vector3(size.x, size.y, 0.02f), 0f);
        foreach (var side in new[] { -1f, 1f })
        {
            piece.Box(Mats.Oak, new Vector3(side * (size.x + frame) / 2f, 0, -0.008f), new Vector3(frame, size.y + frame * 2f, 0.045f), 0.002f);
            piece.Box(Mats.Oak, new Vector3(0, side * (size.y + frame) / 2f, -0.008f), new Vector3(size.x, frame, 0.045f), 0.002f);
        }
        var inner = size - Vector2.one * 0.26f;
        var material = Mats.Lit("Picture " + number, Color.white, 0.12f, 0f, Paint(number, inner.x / inner.y));
        material.SetTextureScale("_BaseMap", Vector2.one);
        piece.AddScaled(Resources.GetBuiltinResource<Mesh>("Quad.fbx"), material, new Vector3(0, 0, -0.0115f), new Vector3(inner.x, inner.y, 1f));
        Stand(piece, "Picture", at, yaw);
    }

    // Quiet shapes in the colors of the rooms: suns, hills and arches on paper.
    static Texture2D Paint(int number, float wide)
    {
        const int height = 512;
        var width = Mathf.RoundToInt(height * wide);
        var paper = new Color(.945f, .925f, .89f);
        var colors = new[] { new Color(.80f, .49f, .34f), new Color(.40f, .49f, .44f), new Color(.86f, .72f, .52f), new Color(.22f, .30f, .37f), new Color(.72f, .74f, .70f) };
        var pixels = new Color[width * height];
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
            {
                var u = (x + 0.5f) / height;
                var v = (y + 0.5f) / height;
                var color = paper;
                void Shape(float inside, Color fill) => color = Color.Lerp(color, fill, Mathf.Clamp01(inside * height * 0.7f + 0.5f));
                float Disc(float cx, float cy, float r) => r - Mathf.Sqrt((u - cx) * (u - cx) + (v - cy) * (v - cy));
                float Hill(float level, float wave, float shift) => level + Mathf.Sin(u * wave + shift) * 0.07f + Mathf.Sin(u * wave * 2.3f + shift * 2f) * 0.02f - v;
                if (number == 0)
                {
                    Shape(Disc(wide * 0.5f, 0.66f, 0.2f), colors[0]);
                    Shape(Hill(0.42f, 5f, 0.4f), colors[4]);
                    Shape(Hill(0.28f, 6f, 2f), colors[1]);
                    Shape(Hill(0.13f, 4f, 4f), colors[3]);
                }
                else if (number == 1)
                {
                    for (var i = 0; i < 4; i++)
                    {
                        var r = 0.33f - i * 0.075f;
                        var arch = v > 0.42f ? Disc(wide * 0.5f, 0.42f, r) : Mathf.Min(r - Mathf.Abs(u - wide * 0.5f), v - 0.1f);
                        Shape(arch, i % 2 == 1 ? paper : colors[i == 0 ? 1 : 2]);
                    }
                }
                else if (number == 2)
                {
                    Shape(Disc(wide * 0.38f, 0.60f, 0.24f), colors[2]);
                    Shape(Disc(wide * 0.62f, 0.40f, 0.24f), colors[3]);
                    Shape(Mathf.Min(Disc(wide * 0.38f, 0.60f, 0.24f), Disc(wide * 0.62f, 0.40f, 0.24f)), colors[0]);
                }
                else
                {
                    Shape(Disc(wide * 0.72f, 0.64f, 0.17f), colors[0]);
                    Shape(Hill(0.52f, 2.6f, 0.2f), colors[4]);
                    Shape(Hill(0.40f, 3.1f, 1.9f), colors[2]);
                    Shape(Hill(0.27f, 2.4f, 3.7f), colors[1]);
                    Shape(Hill(0.13f, 3.4f, 5.2f), colors[3]);
                }
                pixels[y * width + x] = color * (0.975f + 0.05f * Mathf.PerlinNoise(x * 0.7f, y * 0.7f));
                pixels[y * width + x].a = 1f;
            }
        }
        return Mats.SavePng(pixels, width, height, $"Assets/Office/Textures/Picture{number}.png", true);
    }

    static void Stand(Piece piece, string name, Vector3 at, float yaw, bool lightmapped = true)
    {
        var made = (GameObject)PrefabUtility.InstantiatePrefab(piece.Save(lightmapped, false), root);
        made.name = name;
        GameObjectUtility.SetStaticEditorFlags(made, StaticEditorFlags.BatchingStatic | StaticEditorFlags.ReflectionProbeStatic | (lightmapped ? StaticEditorFlags.ContributeGI : 0));
        made.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        made.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
    }
}
