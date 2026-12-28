using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// The moving parts of the city: cars, buses and taxis on the streets, people on the pavements, and two
// aircraft. Their scripts read the same street map as the buildings. Their shapes are saved as assets.
public static class CityMotion
{
    const string Vehicles = "Assets/Resources/City/Vehicles/";

    // The 16 paints of the vehicle palette, read by the uv of each vertex.
    static readonly Color[] Paint = {
        new Color(.20f,.23f,.25f), new Color(.62f,.64f,.63f), new Color(.82f,.80f,.73f),
        new Color(.95f,.94f,.88f), new Color(.22f,.37f,.49f), new Color(.58f,.17f,.12f),
        new Color(.95f,.68f,.12f), new Color(.09f,.13f,.17f), new Color(.20f,.36f,.16f),
        new Color(.34f,.49f,.24f), new Color(.39f,.28f,.19f), new Color(.70f,.51f,.34f),
        new Color(.22f,.26f,.36f), new Color(.58f,.34f,.24f), new Color(.49f,.62f,.66f),
        new Color(.12f,.16f,.18f)
    };

    public static void Build(Transform city)
    {
        if (AssetDatabase.LoadAssetAtPath<Mesh>(Vehicles + "hatchback_0.asset") == null)
        {
            VehicleBuilder.BuildAll();
        }
        var map = Mats.SavePng(Paint, Paint.Length, 1, "Assets/Office/Textures/city_cars.png", true);
        var palette = Mats.Lit("CityCars", Color.white, 0.36f, 0f, map);

        var moving = new GameObject("Street activity");
        moving.transform.SetParent(city, false);
        // Configure while inactive, so that each script's Awake sees its routes.
        moving.SetActive(false);

        var middles = new List<Vector3>();
        var halves = new List<Vector3>();
        for (var ix = -CityBlocks.Edge; ix <= CityBlocks.Edge + 1; ix++)
        {
            for (var iz = -CityBlocks.Edge; iz <= CityBlocks.Edge + 1; iz++)
            {
                middles.Add(new Vector3(CityMap.StreetX(ix), CityMap.Ground, CityMap.StreetZ(iz)));
                halves.Add(new Vector3(CityMap.Road / 2f, 0f, CityMap.Road / 2f));
            }
        }
        var signals = moving.AddComponent<Crossings>();
        signals.middles = middles.ToArray();
        signals.halves = halves.ToArray();
        signals.sidewalk = CityMap.Sidewalk;

        var traffic = moving.AddComponent<Traffic>();
        traffic.crossings = signals;
        traffic.material = palette;
        traffic.lamps = Mats.Glow("CityCarLamps", new Color(1f, .86f, .6f), 1.5f, map);
        traffic.models = new[]
        {
            Vehicle("hatchback_0"), Vehicle("hatchback_1"), Vehicle("saloon_0"), Vehicle("saloon_1"),
            Vehicle("suv_0"), Vehicle("suv_1"), Vehicle("van_0"), Vehicle("van_1"), Vehicle("taxi_0"), Vehicle("taxi_1"),
            Vehicle("bus_0"), Vehicle("bus_1")
        };
        traffic.counts = new[] { 38, 38, 34, 34, 26, 26, 17, 17, 21, 21, 7, 7 };
        traffic.shadow = Figure("CityShadow", palette, j => Block(j, palette, new Vector3(0f, 0.012f, 0f), new Vector3(1.95f, 0.01f, 4.7f), 7));
        traffic.lanes = Ends(CityMap.Lanes(CityMap.Reach));

        var walkers = moving.AddComponent<Pedestrians>();
        walkers.crossings = signals;
        walkers.material = palette;
        walkers.bodies = new[] { Person(palette, 4), Person(palette, 5), Person(palette, 12), Person(palette, 11) };
        walkers.legs = new[]
        {
            Figure("CityLegs", palette, j =>
            {
                Block(j, palette, new Vector3(0f, -0.4f, 0f), new Vector3(0.13f, 0.8f, 0.15f), 12);
                Block(j, palette, new Vector3(0f, -0.82f, 0.04f), new Vector3(0.14f, 0.08f, 0.27f), 7);
            })
        };
        walkers.sidewalks = Ends(CityMap.Sidewalks(CityMap.Reach));

        MakeAircraft(moving.transform, palette, false);
        MakeAircraft(moving.transform, palette, true);
        moving.SetActive(true);
    }

    static Mesh Vehicle(string name) => AssetDatabase.LoadAssetAtPath<Mesh>(Vehicles + name + ".asset");

    // A shape made of coloured boxes, saved as an asset so that the scene can refer to it.
    static Mesh Figure(string name, Material palette, System.Action<CityJoin> draw)
    {
        var join = new CityJoin();
        draw(join);
        return CityJoin.Save(join.ToMesh(name, palette), CityJoin.Folder + "/" + name + ".asset");
    }

    static void Block(CityJoin join, Material material, Vector3 at, Vector3 size, int colour)
    {
        join.Solid(material, at - size / 2f, at + size / 2f, colour);
    }

    static Mesh Person(Material palette, int coat)
    {
        return Figure("CityPerson" + coat, palette, j =>
        {
            Block(j, palette, new Vector3(0f, 1.15f, 0f), new Vector3(0.38f, 0.58f, 0.23f), coat);
            Block(j, palette, new Vector3(-0.24f, 1.12f, 0f), new Vector3(0.1f, 0.57f, 0.13f), coat);
            Block(j, palette, new Vector3(0.24f, 1.12f, 0f), new Vector3(0.1f, 0.57f, 0.13f), coat);
            Block(j, palette, new Vector3(0f, 1.58f, 0f), new Vector3(0.21f, 0.29f, 0.22f), 11);
            Block(j, palette, new Vector3(0f, 1.70f, -0.025f), new Vector3(0.22f, 0.13f, 0.23f), 10);
            Block(j, palette, new Vector3(-0.24f, 0.81f, 0f), new Vector3(0.095f, 0.16f, 0.105f), 11);
            Block(j, palette, new Vector3(0.24f, 0.81f, 0f), new Vector3(0.095f, 0.16f, 0.105f), 11);
        });
    }

    static Vector3[] Ends(CityMap.Line[] lines)
    {
        var ends = new Vector3[lines.Length * 2];
        for (var i = 0; i < lines.Length; i++)
        {
            ends[i * 2] = lines[i].From;
            ends[i * 2 + 1] = lines[i].To;
        }
        return ends;
    }

    // A loop round four streets, with a rounded turn at each crossing.
    static Vector3[] Loop(float height)
    {
        var corner = new[]
        {
            new Vector3(CityMap.StreetX(-1), height, CityMap.StreetZ(-1)), new Vector3(CityMap.StreetX(2), height, CityMap.StreetZ(-1)),
            new Vector3(CityMap.StreetX(2), height, CityMap.StreetZ(2)), new Vector3(CityMap.StreetX(-1), height, CityMap.StreetZ(2))
        };
        var points = new Vector3[16];
        for (var i = 0; i < 4; i++)
        {
            points[i * 4] = (corner[(i + 3) % 4] + corner[i]) / 2f;
            points[i * 4 + 1] = corner[i];
            points[i * 4 + 2] = corner[i];
            points[i * 4 + 3] = (corner[i] + corner[(i + 1) % 4]) / 2f;
        }
        return points;
    }

    static void MakeAircraft(Transform parent, Material palette, bool helicopter)
    {
        var path = Child(parent, helicopter ? "Helicopter route" : "Airliner route");
        path.gameObject.SetActive(false);
        var model = Child(path, "Aircraft model").gameObject;
        if (helicopter)
        {
            model.AddComponent<MeshFilter>().sharedMesh = Figure("CityHelicopter", palette, j =>
            {
                Block(j, palette, Vector3.zero, new Vector3(1.8f, 1.6f, 3.7f), 3);
                Block(j, palette, new Vector3(0f, 0.2f, 1.2f), new Vector3(1.65f, 1.1f, 1.5f), 4);
                Block(j, palette, new Vector3(0f, 0.3f, -3.4f), new Vector3(0.38f, 0.45f, 4.2f), 3);
                Block(j, palette, new Vector3(0f, 0.85f, -5.2f), new Vector3(0.14f, 1.3f, 0.8f), 4);
                foreach (var side in new[] { -1f, 1f })
                {
                    Block(j, palette, new Vector3(side * 0.9f, -1f, 0f), new Vector3(0.08f, 0.08f, 3.2f), 1);
                    Block(j, palette, new Vector3(side * 0.8f, -0.7f, 0f), new Vector3(0.08f, 0.6f, 0.1f), 1);
                }
            });
        }
        else
        {
            model.AddComponent<MeshFilter>().sharedMesh = Figure("CityAirliner", palette, j =>
            {
                Block(j, palette, Vector3.zero, new Vector3(3.1f, 3.1f, 34f), 3);
                Block(j, palette, new Vector3(0f, 0.45f, 1f), new Vector3(3.16f, 0.35f, 25f), 4);
                Block(j, palette, new Vector3(0f, -0.3f, 0f), new Vector3(32f, 0.42f, 5.8f), 1);
                Block(j, palette, new Vector3(0f, 3f, -14f), new Vector3(0.4f, 5f, 4f), 4);
                Block(j, palette, new Vector3(0f, 0.2f, -14f), new Vector3(10f, 0.3f, 3f), 3);
                foreach (var side in new[] { -1f, 1f })
                {
                    Block(j, palette, new Vector3(side * 6f, -1.5f, 2f), new Vector3(1.6f, 1.6f, 4f), 4);
                }
            });
        }
        model.AddComponent<MeshRenderer>().sharedMaterial = palette;
        if (!helicopter)
        {
            var trail = model.AddComponent<TrailRenderer>();
            trail.time = 12f;
            trail.startWidth = 0.5f;
            trail.endWidth = 0.05f;
            trail.startColor = new Color(1f, 1f, 1f, 0.35f);
            trail.endColor = new Color(1f, 1f, 1f, 0f);
            trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            trail.sharedMaterial = TrailMaterial();
        }
        var flight = path.gameObject.AddComponent<Aircraft>();
        flight.model = model;
        flight.speed = helicopter ? 18f : 52f;
        flight.firstPause = helicopter ? 25f : 50f;
        flight.loop = helicopter;
        flight.routes = helicopter
            ? Loop(16f)
            : new[] { new Vector3(-250f, 85f, -65f), new Vector3(-100f, 92f, -45f), new Vector3(120f, 96f, -25f), new Vector3(260f, 88f, -5f) };
        if (helicopter)
        {
            var rotor = Child(model.transform, "Main rotor");
            rotor.localPosition = new Vector3(0f, 1f, 0f);
            rotor.gameObject.AddComponent<MeshFilter>().sharedMesh = Figure("CityMainRotor", palette, j =>
            {
                Block(j, palette, Vector3.zero, new Vector3(9f, 0.025f, 0.19f), 0);
                Block(j, palette, Vector3.zero, new Vector3(0.19f, 0.025f, 9f), 0);
            });
            rotor.gameObject.AddComponent<MeshRenderer>().sharedMaterial = palette;
            var tail = Child(model.transform, "Tail rotor");
            tail.localPosition = new Vector3(0.2f, 0.7f, -5.3f);
            tail.gameObject.AddComponent<MeshFilter>().sharedMesh = Figure("CityTailRotor", palette, j =>
            {
                Block(j, palette, Vector3.zero, new Vector3(0.025f, 1.3f, 0.12f), 0);
                Block(j, palette, Vector3.zero, new Vector3(0.025f, 0.12f, 1.3f), 0);
            });
            tail.gameObject.AddComponent<MeshRenderer>().sharedMaterial = palette;
            flight.mainRotor = rotor;
            flight.tailRotor = tail;
        }
        path.gameObject.SetActive(true);
    }

    // A plain material for the contrails, saved as an asset.
    static Material TrailMaterial()
    {
        const string path = "Assets/Office/Materials/CityTrail.mat";
        Directory.CreateDirectory("Assets/Office/Materials");
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Sprites/Default"));
            AssetDatabase.CreateAsset(material, path);
        }
        return material;
    }

    static Transform Child(Transform parent, string name)
    {
        var child = new GameObject(name).transform;
        child.SetParent(parent, false);
        return child;
    }
}
