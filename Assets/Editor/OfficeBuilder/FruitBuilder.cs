using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A bowl of fruit: oranges that stay, and six apples to take and eat.
public static class FruitBuilder
{
    const float Radius = 0.036f;        // of an apple
    const float BiteRadius = 0.024f;
    const int Stages = 5;               // whole, three bites, core

    // Where each bite is, seen from the middle of the apple. The boss's face is on the -Z side.
    static readonly Vector3[] Bites = { new Vector3(0, 0.15f, -1f), new Vector3(-0.9f, 0, -0.5f), new Vector3(0.8f, 0.25f, -0.6f) };

    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    // Makes the pieces and the sound of a bite. Call it from OfficeBuild.Pieces, after Sounds.Build.
    public static void Build()
    {
        Crunch();
        var bowl = new Piece("SnackBowl");
        bowl.Add(Shapes.Lathe(40, new Vector2(0, 0.004f), new Vector2(0.06f, 0.004f), new Vector2(0.12f, 0.035f), new Vector2(0.15f, 0.085f),
            new Vector2(0.144f, 0.087f), new Vector2(0.112f, 0.042f), new Vector2(0, 0.014f)), Mats.Ceramic, Vector3.zero);
        var orange = Shapes.Ball(0.037f, 20);
        bowl.Add(orange, Mats.Amber, V(0, 0.051f, 0));
        for (var i = 0; i < 3; i++)
        {
            bowl.Add(orange, Mats.Amber, Around(i * 120f + 60f, 0.073f, 0.0705f));
        }
        bowl.Save(false, false);

        var flesh = Mats.Lit("AppleFlesh", new Color(0.93f, 0.87f, 0.68f), 0.35f, 0f);
        for (var stage = 0; stage < Stages; stage++)
        {
            Apple(stage, flesh);
        }
    }

    // Puts the apples in and lets the boss take them. Call it from Life.Build.
    public static void Install(Transform office)
    {
        var bowl = Life.Find(office, "SnackBowl");
        for (var i = 0; i < 3; i++)
        {
            // Three between the oranges, and three on top, each resting on an orange as well.
            Offer(bowl, Around(i * 120f, 0.073f, 0.0705f), V(12f, i * 95f, -9f));
            Offer(bowl, Around(i * 120f + 30f, 0.042f, 0.13f), V(-14f, i * 140f + 40f, 11f));
        }
    }

    static Vector3 Around(float angle, float distance, float height) => Quaternion.Euler(0, angle, 0) * V(0, height, distance);

    static void Offer(Transform bowl, Vector3 at, Vector3 turn)
    {
        var item = FridgeBuilder.Loose("Apple0", bowl, at);
        item.transform.localRotation = Quaternion.Euler(turn);
        var shape = item.AddComponent<SphereCollider>();
        shape.radius = 0.042f;
        shape.isTrigger = true;
        Wire.Set(item.AddComponent<Snack>(), ("title", "Apple"), ("taste", "Take a bite"), ("sound", Sounds.Load("Crunch")),
            ("stages", FridgeBuilder.Shown("Apple", Stages)), ("tastes", Stages - 1), ("tip", 0f),
            ("held", V(0.17f, -0.2f, 0.38f)), ("lip", V(0, 0, -0.03f)), ("grip", V(0.05f, -0.01f, -0.05f)));
    }

    // Every stage has skin, stem and flesh in this order, because the stages take turns on one
    // renderer. The whole apple hides its bit of flesh inside.
    static void Apple(int stage, Material flesh)
    {
        var apple = new Piece($"Apple{stage}");
        Mesh inner;
        if (stage == 0)
        {
            apple.Add(Shapes.Lathe(28, Outline(22)), Mats.Red, Vector3.zero);
            inner = Shapes.Ball(0.004f, 6);
        }
        else if (stage < Stages - 1)
        {
            Bitten(stage, out var skin, out inner);
            apple.Add(skin, Mats.Red, Vector3.zero);
        }
        else
        {
            var line = Outline(40);
            var below = line.Take(11).ToArray();
            var above = line.Skip(30).ToArray();
            apple.Add(Shapes.Lathe(28, below), Mats.Red, Vector3.zero);
            apple.Add(Shapes.Lathe(28, above), Mats.Red, Vector3.zero);
            inner = Shapes.Lathe(28, below[10], new Vector2(0.0125f, -0.012f), new Vector2(0.0105f, 0), new Vector2(0.0125f, 0.012f), above[0]);
        }
        apple.Rod(Mats.Coffee, V(0, 0.02f, 0), V(0.004f, 0.044f, 0), 0.0013f, 6);
        apple.Add(inner, flesh, Vector3.zero);
        apple.Save(false, false);
    }

    // Half the outline of an apple from the bottom to the top, with a dent at both ends.
    static Vector2[] Outline(int steps)
    {
        var line = new Vector2[steps + 1];
        for (var i = 0; i <= steps; i++)
        {
            var angle = Mathf.PI * (i / (float)steps - 0.5f);
            var x = Mathf.Max(0f, Mathf.Cos(angle)) * Radius * (1f + 0.07f * Mathf.Sin(angle));
            var dent = (i * 2 > steps ? 0.009f : 0.005f) * Mathf.Exp(-x * x / 0.00012f);
            line[i] = new Vector2(x, Mathf.Sin(angle) * (Radius * 0.92f - dent));
        }
        return line;
    }

    // Pushes the surface inside each bite onto a round hollow, and splits off that part as flesh.
    static void Bitten(int bites, out Mesh skin, out Mesh flesh)
    {
        var whole = Shapes.Lathe(56, Outline(40));
        var points = whole.vertices;
        var normals = whole.normals;
        var hollow = whole.normals;
        var eaten = new bool[points.Length];
        // A few rounds, so that bites that touch each other meet in a clean edge.
        for (var round = 0; round < 4; round++)
        {
            for (var bite = 0; bite < bites; bite++)
            {
                var center = Bites[bite].normalized * (Radius + 0.011f);
                for (var i = 0; i < points.Length; i++)
                {
                    var from = points[i] - center;
                    if (from.sqrMagnitude < BiteRadius * BiteRadius)
                    {
                        points[i] = center + from.normalized * BiteRadius;
                        hollow[i] = -from.normalized;
                        eaten[i] = true;
                    }
                }
            }
        }
        var triangles = whole.triangles;
        var outside = new List<int>();
        var inside = new List<int>();
        for (var i = 0; i < triangles.Length; i += 3)
        {
            var (a, b, c) = (triangles[i], triangles[i + 1], triangles[i + 2]);
            (eaten[a] && eaten[b] && eaten[c] ? inside : outside).AddRange(new[] { a, b, c });
        }
        skin = Part(points, normals, whole.uv, outside.ToArray());
        flesh = Part(points, hollow, whole.uv, inside.ToArray());
    }

    // One sharp crack and two smaller ones.
    static void Crunch()
    {
        var random = new System.Random(23);
        var sound = new float[(int)(Sounds.Rate * 0.42f)];
        var crisp = 0f;
        for (var i = 0; i < sound.Length; i++)
        {
            var t = i / (float)Sounds.Rate;
            crisp += (((float)random.NextDouble() * 2f - 1f) - crisp) * 0.5f;
            var crack = Mathf.Exp(-t * 55f) + 0.55f * Mathf.Exp(-Mathf.Abs(t - 0.09f) * 70f) + 0.35f * Mathf.Exp(-Mathf.Abs(t - 0.17f) * 60f);
            sound[i] = crisp * crack * Mathf.Min(1f, t * 900f);
        }
        Sounds.Save("Crunch", sound);
    }

    static Mesh Part(Vector3[] points, Vector3[] normals, Vector2[] uvs, int[] triangles)
    {
        var mesh = new Mesh();
        mesh.vertices = points;
        mesh.normals = normals;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        return mesh;
    }
}
