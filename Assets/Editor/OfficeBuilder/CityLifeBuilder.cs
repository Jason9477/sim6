using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// Everything that moves outside: traffic, people, birds and aircraft. All of it is painted from one
// small picture, so it shares one material, and what there is a lot of is drawn with instancing.
public static class CityLifeBuilder
{
    // The picture has a square for each of these. How shiny they are is in the alpha.
    enum Paint
    {
        White, Silver, Grey, Black, Blue, Red, Taxi, Bus, Window, Tyre, Lamp, TailLamp, Shade,
        SoftShade, Cloud, Smoke, Beak, Skin, Tan, Brown, Hair, Navy, Denim, Camel, Sage, Rust
    }

    static readonly Color[] Colors =
    {
        new Color(0.9f, 0.9f, 0.89f, 0.75f), new Color(0.66f, 0.68f, 0.7f, 0.75f), new Color(0.32f, 0.34f, 0.36f, 0.75f), new Color(0.05f, 0.052f, 0.056f, 0.8f),
        new Color(0.12f, 0.25f, 0.42f, 0.75f), new Color(0.5f, 0.1f, 0.09f, 0.75f), new Color(0.94f, 0.68f, 0.13f, 0.7f), new Color(0.16f, 0.42f, 0.44f, 0.7f),
        new Color(0.07f, 0.09f, 0.11f, 0.92f), new Color(0.05f, 0.05f, 0.05f, 0.15f), new Color(0.95f, 0.95f, 0.92f, 0.9f), new Color(0.55f, 0.05f, 0.05f, 0.85f),
        new Color(0.09f, 0.09f, 0.095f, 0f), new Color(0.4f, 0.4f, 0.4f, 0f), new Color(0.88f, 0.88f, 0.86f, 0.1f), new Color(0.5f, 0.52f, 0.55f, 0.1f),
        new Color(0.86f, 0.56f, 0.14f, 0.2f), new Color(0.86f, 0.68f, 0.57f, 0.2f), new Color(0.68f, 0.48f, 0.36f, 0.2f), new Color(0.38f, 0.25f, 0.18f, 0.2f),
        new Color(0.12f, 0.09f, 0.07f, 0.2f), new Color(0.12f, 0.15f, 0.22f, 0.1f), new Color(0.26f, 0.35f, 0.48f, 0.1f), new Color(0.72f, 0.57f, 0.4f, 0.1f),
        new Color(0.47f, 0.54f, 0.45f, 0.1f), new Color(0.6f, 0.3f, 0.2f, 0.1f)
    };

    const int Squares = 8;      // in a row of the picture

    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    // A model painted from the picture. Few, sharp shapes: it is only ever seen from far away.
    class Model
    {
        readonly Piece piece;
        readonly Material material;

        public Model(string name, Material material)
        {
            piece = new Piece(name);
            this.material = material;
        }

        public Model Add(Paint paint, Mesh mesh, Vector3 at, Vector3 turn = default)
        {
            var spot = new Vector2((int)paint % Squares + 0.5f, (int)paint / Squares + 0.5f) / Squares;
            mesh.uv = Enumerable.Repeat(spot, mesh.vertexCount).ToArray();
            piece.Add(mesh, material, at, turn);
            return this;
        }

        // A box. Its top can be smaller than its foot, and pushed forward or back.
        public Model Block(Paint paint, Vector3 at, Vector3 size, float topWidth = 1f, float topLength = 1f, float push = 0f, Vector3 turn = default)
        {
            var mesh = Shapes.Box(size);
            var vertices = mesh.vertices;
            for (var i = 0; i < vertices.Length; i++)
            {
                if (vertices[i].y > 0f)
                {
                    vertices[i].x *= topWidth;
                    vertices[i].z = vertices[i].z * topLength + push;
                }
            }
            mesh.vertices = vertices;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return Add(paint, mesh, at, turn);
        }

        // Round and lying down: each point of the outline is a radius and a place from back to front.
        public Model Hull(Paint paint, int sides, Vector3 at, params Vector2[] outline)
        {
            return Add(paint, Shapes.Lathe(sides, outline), at, V(90, 0, 0));
        }

        public GameObject Save() => piece.Save(false, false);

        public Mesh Shape() => Save().GetComponent<MeshFilter>().sharedMesh;
    }

    static Material Palette()
    {
        const int square = 8;       // pixels
        const int size = Squares * square;
        var pixels = new Color[size * size];
        for (var i = 0; i < pixels.Length; i++)
        {
            var paint = i / size / square * Squares + i % size / square;
            pixels[i] = Colors[Mathf.Min(paint, Colors.Length - 1)];
        }
        var picture = Mats.SavePng(pixels, size, size, "Assets/Office/Textures/city_life.png", true, true);
        var material = Mats.Lit("CityLife", Color.white, 1f, 0f, picture);
        material.SetFloat("_SmoothnessTextureChannel", 1f);
        material.EnableKeyword("_SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A");
        return material;
    }

    // Cars stand on y 0 and drive toward +Z.
    static Mesh Sedan(Material material, Paint color)
    {
        var car = new Model("CitySedan" + color, material);
        car.Block(color, V(0, 0.5f, 0), V(1.82f, 0.56f, 4.6f), 0.95f, 0.97f);
        car.Block(Paint.Window, V(0, 1.06f, -0.25f), V(1.66f, 0.56f, 2.75f), 0.82f, 0.6f, -0.05f);
        car.Block(color, V(0, 1.35f, -0.3f), V(1.42f, 0.05f, 1.72f), 0.95f, 0.95f);
        if (color == Paint.Taxi)
        {
            car.Block(Paint.Cloud, V(0, 1.45f, -0.25f), V(0.6f, 0.16f, 0.2f), 0.9f, 0.7f);
        }
        return Road(car, 1.82f, 4.6f, 1.4f, 0.32f);
    }

    static Mesh Suv(Material material, Paint color)
    {
        var car = new Model("CitySuv" + color, material);
        car.Block(color, V(0, 0.61f, 0), V(1.88f, 0.7f, 4.5f), 0.95f, 0.97f);
        car.Block(Paint.Window, V(0, 1.27f, -0.45f), V(1.74f, 0.64f, 3.3f), 0.84f, 0.78f, -0.12f);
        car.Block(color, V(0, 1.61f, -0.57f), V(1.5f, 0.06f, 2.66f), 0.95f, 0.96f);
        return Road(car, 1.88f, 4.5f, 1.38f, 0.36f);
    }

    static Mesh Van(Material material)
    {
        var van = new Model("CityVan", material);
        van.Block(Paint.White, V(0, 1.3f, -0.65f), V(2f, 1.9f, 4.1f), 0.94f, 0.99f);
        van.Block(Paint.White, V(0, 0.72f, 1.95f), V(1.98f, 0.76f, 1.4f), 0.96f, 0.94f);
        van.Block(Paint.Window, V(0, 1.6f, 1.75f), V(1.9f, 1f, 1.5f), 0.93f, 0.45f, -0.4f);
        return Road(van, 2f, 5.4f, 1.7f, 0.35f);
    }

    static Mesh Coach(Material material)
    {
        var bus = new Model("CityBus", material);
        bus.Block(Paint.Bus, V(0, 0.75f, 0), V(2.55f, 0.9f, 12f));
        bus.Block(Paint.Window, V(0, 1.85f, 0), V(2.5f, 1.3f, 11.94f));
        bus.Block(Paint.Cloud, V(0, 2.72f, 0), V(2.55f, 0.44f, 12f), 0.94f, 0.985f);
        bus.Block(Paint.Silver, V(0, 3.05f, 2.6f), V(1.7f, 0.24f, 2.4f), 0.9f, 0.92f);
        bus.Block(Paint.Silver, V(0, 3.05f, -3.2f), V(1.7f, 0.24f, 3f), 0.9f, 0.92f);
        return Road(bus, 2.55f, 12f, 3.6f, 0.48f);
    }

    // What everything on the road has: lamps, wheels, and the dark patch under it.
    static Mesh Road(Model car, float width, float length, float axle, float wheel)
    {
        car.Block(Paint.Shade, V(0, 0.04f, 0), V(width + 0.3f, 0.02f, length + 0.3f));
        foreach (var side in new[] { -1, 1 })
        {
            car.Block(Paint.Lamp, V(side * width * 0.34f, wheel * 1.9f, length / 2 - 0.02f), V(width * 0.2f, 0.13f, 0.08f));
            car.Block(Paint.TailLamp, V(side * width * 0.36f, wheel * 2.05f, -length / 2 + 0.02f), V(width * 0.18f, 0.13f, 0.08f));
            foreach (var end in new[] { -1, 1 })
            {
                var round = Shapes.Lathe(8, new Vector2(0, -0.11f), new Vector2(wheel, -0.11f), new Vector2(wheel, 0.11f), new Vector2(0, 0.11f));
                car.Add(Paint.Tyre, round, V(side * (width / 2 - 0.09f), wheel, end * axle), V(0, 0, 90));
            }
        }
        return car.Shape();
    }

    // Somebody without legs. The legs swing, so they are drawn on their own.
    static Mesh Person(Material material, int number, Paint coat, Paint hair, Paint skin)
    {
        var person = new Model("CityPerson" + number, material);
        person.Block(Paint.SoftShade, V(0, 0.02f, 0), V(0.55f, 0.02f, 0.45f));
        person.Block(coat, V(0, 1.13f, 0), V(0.36f, 0.58f, 0.22f), 1.15f, 1.05f);
        person.Block(coat, V(-0.25f, 1.1f, 0), V(0.09f, 0.6f, 0.12f), 1f, 1f, 0f, V(0, 0, -3));
        person.Block(coat, V(0.25f, 1.1f, 0), V(0.09f, 0.6f, 0.12f), 1f, 1f, 0f, V(0, 0, 3));
        person.Block(skin, V(0, 1.55f, 0.01f), V(0.15f, 0.26f, 0.18f), 1.1f);
        person.Block(hair, V(0, 1.67f, -0.02f), V(0.18f, 0.13f, 0.21f), 0.85f, 0.85f);
        if (number % 2 == 0)
        {
            person.Block(Paint.Camel, V(0.32f, 0.78f, 0), V(0.1f, 0.26f, 0.3f), 0.9f, 0.9f);
        }
        return person.Shape();
    }

    // Hangs down from the hip.
    static Mesh Leg(Material material, Paint color)
    {
        return new Model("CityLeg" + color, material)
            .Block(color, V(0, -0.4f, 0), V(0.12f, 0.8f, 0.14f), 1.2f, 1.2f)
            .Block(Paint.Black, V(0, -0.82f, 0.04f), V(0.1f, 0.07f, 0.26f))
            .Shape();
    }

    // A gull, 1.4 m from tip to tip.
    static Mesh Gull(Material material)
    {
        return new Model("CityGull", material)
            .Hull(Paint.Cloud, 6, Vector3.zero, new Vector2(0, -0.2f), new Vector2(0.045f, -0.08f), new Vector2(0.055f, 0.06f), new Vector2(0.035f, 0.17f), new Vector2(0, 0.22f))
            .Block(Paint.Cloud, V(0, 0.01f, -0.23f), V(0.1f, 0.012f, 0.14f))
            .Block(Paint.Beak, V(0, -0.005f, 0.235f), V(0.016f, 0.02f, 0.05f))
            .Shape();
    }

    // Side -1 is the left wing, 1 the right. The arm rises from the shoulder, the hand falls a little and points back.
    static Mesh Wing(Material material, string name, int side)
    {
        return new Model(name, material)
            .Block(Paint.Cloud, V(side * 0.156f, 0.033f, 0), V(0.014f, 0.32f, 0.18f), 1f, 0.8f, -0.02f, V(0, 0, side * -78f))
            .Block(Paint.Smoke, V(side * 0.48f, 0.043f, -0.02f), V(0.012f, 0.34f, 0.144f), 1f, 0.3f, -0.08f, V(0, 0, side * -98f))
            .Shape();
    }

    // A twin-engined airliner in its real size, 37.6 m long. It flies toward +Z.
    static GameObject Airliner(Material material)
    {
        var plane = new Model("Airliner", material);
        plane.Hull(Paint.White, 12, Vector3.zero, new Vector2(0, -18.8f), new Vector2(0.4f, -18.2f), new Vector2(1.3f, -14f), new Vector2(1.97f, -8f),
            new Vector2(1.97f, 13.5f), new Vector2(1.65f, 16.4f), new Vector2(0.9f, 18.1f), new Vector2(0, 18.8f));
        plane.Block(Paint.Window, V(0, 0.4f, 1f), V(3.94f, 0.32f, 25f));
        plane.Block(Paint.Blue, V(0, 4.7f, -15f), V(0.36f, 6.2f, 5.2f), 0.6f, 0.42f, -2.6f);
        foreach (var side in new[] { -1, 1 })
        {
            plane.Block(Paint.Silver, V(side * 9.4f, -0.4f, 1.5f), V(0.55f, 16.8f, 6.2f), 0.4f, 0.28f, -6f, V(0, 0, side * -85f));
            plane.Block(Paint.White, V(side * 3.4f, 0.9f, -16f), V(0.3f, 5.8f, 3.4f), 0.5f, 0.42f, -1.9f, V(0, 0, side * -84f));
            plane.Hull(Paint.Blue, 10, V(side * 5.75f, -2.3f, 4.2f), new Vector2(0, -2.4f), new Vector2(0.55f, -2.2f), new Vector2(1.1f, -0.3f), new Vector2(1.1f, 2f), new Vector2(0, 2f));
        }
        return plane.Save();
    }

    // A light helicopter, 10 m long. The two rotors are apart, so they can turn.
    static GameObject Helicopter(Material material)
    {
        var body = new Model("Helicopter", material);
        body.Hull(Paint.White, 12, Vector3.zero, new Vector2(0, -2f), new Vector2(0.5f, -1.75f), new Vector2(0.92f, -0.9f), new Vector2(1f, 0.2f),
            new Vector2(0.9f, 1.1f), new Vector2(0.5f, 1.75f), new Vector2(0, 1.95f));
        body.Hull(Paint.Window, 12, V(0, 0.03f, 0), new Vector2(1f, 0.45f), new Vector2(0.92f, 1.12f), new Vector2(0.52f, 1.78f), new Vector2(0, 1.99f));
        body.Block(Paint.Window, V(0, 0.3f, -0.35f), V(2.02f, 0.46f, 1.1f), 0.88f, 0.9f);
        body.Block(Paint.Blue, V(0, 1.05f, -0.5f), V(1f, 0.5f, 2.6f), 0.7f, 0.75f);
        body.Block(Paint.Grey, V(0, 1.45f, 0), V(0.14f, 0.5f, 0.14f));
        body.Hull(Paint.White, 8, V(0, 0.45f, 0), new Vector2(0, -6.3f), new Vector2(0.13f, -6.3f), new Vector2(0.36f, -1.1f));
        body.Block(Paint.Blue, V(0, 1.1f, -6.1f), V(0.12f, 1.6f, 0.95f), 0.8f, 0.6f, -0.3f);
        body.Block(Paint.White, V(0, 0.45f, -5f), V(2.2f, 0.06f, 0.5f));
        foreach (var side in new[] { -1, 1 })
        {
            body.Block(Paint.Grey, V(side * 0.98f, -1.4f, 0.1f), V(0.07f, 0.07f, 2.9f));
            foreach (var z in new[] { -0.7f, 0.8f })
            {
                body.Block(Paint.Grey, V(side * 0.8f, -1.08f, z), V(0.06f, 0.72f, 0.06f), 1f, 1f, 0f, V(0, 0, side * 28f));
            }
        }
        return body.Save();
    }

    static GameObject MainRotor(Material material)
    {
        var rotor = new Model("HelicopterRotor", material).Block(Paint.Grey, Vector3.zero, V(0.4f, 0.16f, 0.4f));
        for (var i = 0; i < 4; i++)
        {
            rotor.Block(Paint.Smoke, Quaternion.Euler(0, i * 90f, 0) * V(0, 0.03f, 2.6f), V(0.28f, 0.03f, 4.9f), 1f, 1f, 0f, V(0, i * 90f, 0));
        }
        return rotor.Save();
    }

    static GameObject TailRotor(Material material)
    {
        return new Model("HelicopterTailRotor", material)
            .Block(Paint.Smoke, Vector3.zero, V(0.03f, 1.9f, 0.16f))
            .Block(Paint.Smoke, Vector3.zero, V(0.03f, 0.16f, 1.9f))
            .Save();
    }

    // The faint disc that a fast rotor makes. Its material is the office glass, only darker.
    static GameObject RotorBlur()
    {
        const string path = "Assets/Office/Materials/RotorBlur.mat";
        var blur = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (blur == null)
        {
            blur = new Material(Mats.Glass);
            AssetDatabase.CreateAsset(blur, path);
        }
        blur.SetColor("_BaseColor", new Color(0.1f, 0.1f, 0.11f, 0.16f));
        blur.SetFloat("_Smoothness", 0.1f);
        EditorUtility.SetDirty(blur);
        return new Piece("HelicopterBlur").Add(Shapes.Cylinder(5.05f, 0.01f, 40), blur, Vector3.zero).Save(false, false);
    }

    // Rotor blades heard through the window: a soft, low beat that loops without a seam.
    static void RotorSound()
    {
        const int rate = 22050;
        const int blend = rate / 2;
        var random = new System.Random(31);
        var raw = new float[rate * 4 + blend];
        var low = 0f;
        for (var i = 0; i < raw.Length; i++)
        {
            low += ((float)random.NextDouble() * 2f - 1f - low) * 0.06f;
            raw[i] = low;
        }
        var sound = new float[rate * 4];
        var peak = 0.001f;
        for (var i = 0; i < sound.Length; i++)
        {
            var mix = i < blend ? i / (float)blend : 1f;
            var air = raw[i] * mix + (i < blend ? raw[i + sound.Length] * (1f - mix) : 0f);
            var t = i / (float)rate;
            var beat = Mathf.Pow(0.5f + 0.5f * Mathf.Sin(t * 18f * Mathf.PI * 2f), 3f);
            sound[i] = air * (0.3f + beat) + 0.12f * beat * Mathf.Sin(t * 54f * Mathf.PI * 2f);
            peak = Mathf.Max(peak, Mathf.Abs(sound[i]));
        }

        Directory.CreateDirectory(Sounds.Folder);
        var path = $"{Sounds.Folder}/Helicopter.wav";
        using (var file = new BinaryWriter(File.Create(path)))
        {
            file.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
            file.Write(36 + sound.Length * 2);
            file.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
            file.Write(16);
            file.Write((short)1);
            file.Write((short)1);
            file.Write(rate);
            file.Write(rate * 2);
            file.Write((short)2);
            file.Write((short)16);
            file.Write(System.Text.Encoding.ASCII.GetBytes("data"));
            file.Write(sound.Length * 2);
            foreach (var sample in sound)
            {
                file.Write((short)(sample / peak * 0.8f * short.MaxValue));
            }
        }
        AssetDatabase.ImportAsset(path);
    }

    static Transform Child(Transform parent, string name)
    {
        var child = new GameObject(name).transform;
        child.SetParent(parent, false);
        return child;
    }

    // An aircraft part. It moves, so it is not static, and only the sky lights it.
    static GameObject Moving(GameObject prefab, Transform parent, Vector3 at)
    {
        var item = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        GameObjectUtility.SetStaticEditorFlags(item, 0);
        item.transform.localPosition = at;
        var renderer = item.GetComponent<MeshRenderer>();
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.lightProbeUsage = LightProbeUsage.Off;
        renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
        return item;
    }

    // A closed, round way through the corners, cut into steps of the same length.
    static Vector3[] Loop(Vector3[] corners, int steps)
    {
        const int fine = 4000;
        var line = new Vector3[fine + 1];
        var walked = new float[fine + 1];
        for (var i = 0; i <= fine; i++)
        {
            line[i] = Curve(corners, i / (float)fine * corners.Length);
            walked[i] = i == 0 ? 0f : walked[i - 1] + Vector3.Distance(line[i - 1], line[i]);
        }
        var loop = new Vector3[steps];
        var at = 0;
        for (var i = 0; i < steps; i++)
        {
            var want = walked[fine] * i / steps;
            while (walked[at + 1] < want)
            {
                at++;
            }
            loop[i] = Vector3.Lerp(line[at], line[at + 1], Mathf.InverseLerp(walked[at], walked[at + 1], want));
        }
        return loop;
    }

    static Vector3 Curve(Vector3[] corners, float t)
    {
        var n = corners.Length;
        var i = Mathf.FloorToInt(t);
        var f = t - i;
        Vector3 a = corners[(i + n - 1) % n], b = corners[i % n], c = corners[(i + 1) % n], d = corners[(i + 2) % n];
        return b + 0.5f * f * (c - a + f * (2f * a - 5f * b + 4f * c - d + f * (3f * b - a - 3f * c + d)));
    }
}
