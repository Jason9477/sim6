using UnityEditor;
using UnityEngine;
using static Mats;

// The empty building: floors, walls, floor-to-ceiling windows, glass partitions,
// ceiling, and the city outside. North is +Z. All sizes are in metres, and every
// joint sits on the same 1.5 m module.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class Building
{
    public const float Width = 37.5f, Depth = 21f, Height = 3.6f, Module = 1.5f;
    public const float CorridorSouth = 9f, CorridorNorth = 12f;
    public const float DoorTop = 2.5f, StallFront = 1.8f;
    const float WallThickness = 0.15f;

    // A gap in a wall: where it starts and ends along the wall, and how tall it is.
    public struct Gap
    {
        public float From, To, Top;
        public Gap(float from, float to, float top = DoorTop)
        {
            From = from;
            To = to;
            Top = top;
        }
    }

    static Transform parent;

    public static void Build(Transform root)
    {
        parent = root;
        Floors();
        Walls();
        Partitions();
        Facades();
        ElevatorCar();
    }

    static void Floors()
    {
        Slab("Floor Work Room A", Terrazzo, 0, 12, 13.5f, 21);
        Slab("Floor Work Room B", Terrazzo, 13.5f, 12, 27, 21);
        Slab("Floor Boss Office", OakFloor, 27, 12, 37.5f, 21);
        Slab("Floor Corridor", Terrazzo, 0, 9, 37.5f, 12);
        Slab("Floor Meeting", Carpet, 0, 0, 12, 9);
        Slab("Floor Snack Room", Terrazzo, 12, 0, 18, 9);
        Slab("Floor Bathroom", Marble, 18, 0, 24, 9);
        Slab("Floor Storage", Terrazzo, 24, 0, 27, 9);
        Slab("Floor Reception", Terrazzo, 27, 0, 37.5f, 9);

        var ceiling = new Piece("CeilingSlab");
        Block(ceiling, Ceiling, 0, Height, 0, Width, Height + 0.15f, Depth);
        Place(ceiling, "Ceiling");
    }

    static void Slab(string name, Material material, float x0, float z0, float x1, float z1)
    {
        var piece = new Piece(name.Replace(" ", ""));
        Block(piece, material, x0, -0.15f, z0, x1, 0, z1);
        Place(piece, name);
    }

    static void Walls()
    {
        Solid("Wall A-B", false, 13.5f, CorridorNorth, Depth);
        Solid("Wall B-Boss", false, 27f, CorridorNorth, Depth);
        Solid("Wall Meeting-Snack", false, 12f, 0, CorridorSouth);
        Solid("Wall Snack-Bathroom", false, 18f, 0, CorridorSouth);
        Solid("Wall Bathroom-Storage", false, 24f, 0, CorridorSouth);
        Solid("Wall Storage-Reception", false, 27f, 0, CorridorSouth);
        Solid("Wall Corridor South", true, CorridorSouth, 17.925f, 27.075f, new Gap(18.75f, 19.69f), new Gap(25.05f, 25.99f));

        Cladding("Oak Boss", Oak, false, 27f, 1, CorridorNorth + 0.03f, Depth);
        Cladding("Oak Reception", Oak, false, 27f, 1, 0, CorridorSouth + 0.075f);
        Cladding("Panels Meeting", WallAccent, false, 12f, -1, 0, CorridorSouth - 0.03f);
        Cladding("Panels Snack Room", White, false, 18f, -1, 0, CorridorSouth + 0.075f);

        // The bathroom: stone slabs on every wall, and four rooms closed to the ceiling.
        Cladding("Stone West", Marble, false, 18f, 1, 0, CorridorSouth - 0.075f);
        Cladding("Stone East", Marble, false, 24f, -1, 0, CorridorSouth - 0.075f);
        Cladding("Stone North", Marble, true, CorridorSouth, -1, 18.095f, 23.905f, new Gap(18.75f, 19.69f));
        Cladding("Stone South", Marble, true, -WallThickness / 2, 1, 18.095f, 23.905f);
        var stalls = new Piece("StallWalls");
        var doors = new Gap[4];
        for (var i = 0; i < 4; i++)
        {
            doors[i] = new Gap(18.33f + i * Module, 19.17f + i * Module, 2.4f);
            if (i > 0)
            {
                Block(stalls, Marble, 18f + i * Module - 0.05f, 0, 0.02f, 18f + i * Module + 0.05f, Height, StallFront - 0.05f);
            }
        }
        Run(18.095f, 23.905f, doors, (a, b, bottom, top) => Along(stalls, Marble, true, a, b, bottom, top, StallFront - 0.05f, StallFront + 0.05f));
        // A ledge behind the toilets hides the cisterns.
        Block(stalls, Marble, 18.095f, 0, 0.02f, 23.905f, 1.12f, 0.2f);
        Place(stalls, "Stall Walls");

        var casings = new Piece("DoorCasings");
        Casing(casings, CorridorSouth, 18.75f, 19.69f, DoorTop);
        Casing(casings, CorridorSouth, 25.05f, 25.99f, DoorTop);
        Place(casings, "Door Casings", false);
    }

    static void Casing(Piece piece, float z, float x0, float x1, float top)
    {
        const float d = 0.098f;
        Block(piece, Aluminium, x0 - 0.006f, 0, z - d, x0 + 0.012f, top + 0.006f, z + d);
        Block(piece, Aluminium, x1 - 0.012f, 0, z - d, x1 + 0.006f, top + 0.006f, z + d);
        Block(piece, Aluminium, x0 - 0.006f, top - 0.012f, z - d, x1 + 0.006f, top + 0.006f, z + d);
    }

    static void Solid(string name, bool alongX, float line, float from, float to, params Gap[] gaps)
    {
        var piece = new Piece(name.Replace(" ", "").Replace("-", ""));
        var t = WallThickness / 2;
        Run(from, to, gaps, (a, b, bottom, top) =>
        {
            Along(piece, Wall, alongX, a, b, bottom, top, line - t, line + t);
            if (bottom < 0.01f)
            {
                Along(piece, Skirting, alongX, a, b, 0, 0.05f, line - t - 0.003f, line + t + 0.003f);
            }
        });
        Place(piece, name);
    }

    // A finish over one side of a wall: panels one module wide with fine dark joints.
    static void Cladding(string name, Material material, bool alongX, float line, int side, float from, float to, params Gap[] gaps)
    {
        // Reception gets sheets twice as wide, so no joint runs through the name.
        var sheet = name == "Oak Reception" ? Module * 2 : Module;
        var piece = new Piece(name.Replace(" ", ""));
        var face = line + side * WallThickness / 2;
        const float joint = 0.004f;
        Run(from, to, gaps, (a, b, bottom, top) =>
        {
            Along(piece, Charcoal, alongX, a, b, bottom, top, Mathf.Min(face, face + side * 0.005f), Mathf.Max(face, face + side * 0.005f));
            for (var i = Mathf.Floor(a / sheet); i * sheet < b - 0.01f; i++)
            {
                var left = Mathf.Max(a, i * sheet + joint);
                var right = Mathf.Min(b, (i + 1) * sheet - joint);
                Along(piece, material, alongX, left, right, bottom, top, Mathf.Min(face, face + side * 0.02f), Mathf.Max(face, face + side * 0.02f));
            }
        });
        // A recessed metal skirting and a fine upper reveal finish the oak panels.
        if (name == "Oak Boss" || name == "Oak Reception")
        {
            var low = Mathf.Min(face + side * 0.021f, face + side * 0.026f);
            var high = Mathf.Max(face + side * 0.021f, face + side * 0.026f);
            Along(piece, Aluminium, alongX, from, to, 0.025f, 0.065f, low, high);
            Along(piece, Charcoal, alongX, from, to, Height - 0.045f, Height - 0.032f, low, high);
        }
        Place(piece, name);
    }

    static void Run(float from, float to, Gap[] gaps, System.Action<float, float, float, float> add)
    {
        var at = from;
        foreach (var gap in gaps)
        {
            add(at, gap.From, 0, Height);
            add(gap.From, gap.To, gap.Top, Height);
            at = gap.To;
        }
        add(at, to, 0, Height);
    }

    static void Partitions()
    {
        GlassWall("Glass Work Room A", CorridorNorth, 0, 13.425f, new Gap(10.5f, 11.44f));
        GlassWall("Glass Work Room B", CorridorNorth, 13.575f, 26.925f, new Gap(15.56f, 16.5f));
        GlassWall("Glass Boss Office", CorridorNorth, 27.095f, 37.5f, new Gap(31.5f, 32.44f));
        GlassWall("Glass Meeting", CorridorSouth, 0, 11.905f, new Gap(9f, 9.94f));
    }

    // Frameless: full-height sheets held by slim channels in the floor and ceiling.
    static void GlassWall(string name, float z, float from, float to, Gap door)
    {
        const float d = 0.02f;
        var frame = new Piece(name.Replace(" ", "") + "Frame");
        var glass = new Piece(name.Replace(" ", "") + "Pane");
        Block(frame, White, from, Height - 0.03f, z - d, to, Height, z + d);
        Block(frame, White, from, 0, z - d, door.From, 0.02f, z + d);
        Block(frame, White, door.To, 0, z - d, to, 0.02f, z + d);
        foreach (var section in new[] { new Vector2(from, door.From), new Vector2(door.To, to) })
        {
            Block(glass, Glass, section.x, 0.02f, z - 0.006f, section.y, Height - 0.03f, z + 0.006f);
            for (var x = (Mathf.Floor(section.x / Module) + 1) * Module; x < section.y - 0.05f; x += Module)
            {
                Block(glass, GlassFrost, x - 0.004f, 0.02f, z - 0.0066f, x + 0.004f, Height - 0.03f, z + 0.0066f);
            }
            // One fine frosted line, so nobody walks into the glass.
            Block(glass, GlassFrost, section.x, 1.05f, z - 0.0068f, section.y, 1.065f, z + 0.0068f);
        }
        Block(glass, Glass, door.From, door.Top + 0.01f, z - 0.006f, door.To, Height - 0.03f, z + 0.006f);
        Place(frame, name + " Frame", false);
        PlaceGlass(glass, name);
    }

    static void Facades()
    {
        Window("Window North", true, Depth, 1, 0, Width);
        Window("Window West", false, 0, -1, 0, Depth);
        Window("Window East Boss", false, Width, 1, 6, Depth);
        Window("Window East Reception", false, Width, 1, 0, 3);
        Window("Window South", true, 0, -1, 0, 18);
        Window("Window South Reception", true, 0, -1, 27, Width);
        Core("Facade South Core", true, 0, -1, 18, 27);
        Core("Facade East Core", false, Width, 1, 3, 6, new Gap(3.9f, 5.1f, 2.4f));

        // White fins run around the building at floor and ceiling level.
        var fins = new Piece("Fins");
        foreach (var (bottom, top, reach) in new[] { (-0.55f, -0.02f, 0.42f), (Height + 0.02f, Height + 0.14f, 1.5f) })
        {
            Block(fins, White, -reach, bottom, Depth + 0.02f, Width + reach, top, Depth + reach);
            Block(fins, White, -reach, bottom, -reach, Width + reach, top, -0.02f);
            Block(fins, White, -reach, bottom, -0.02f, -0.02f, top, Depth + 0.02f);
            if (bottom > 0)
            {
                Block(fins, White, Width + 0.02f, bottom, -0.02f, Width + reach, top, Depth + 0.02f);
            }
            else
            {
                Block(fins, White, Width + 0.02f, bottom, -0.02f, Width + reach, top, 3f);
                Block(fins, White, Width + 0.02f, bottom, 6f, Width + reach, top, Depth + 0.02f);
            }
        }
        Place(fins, "Outside Fins", false, false);
    }

    static void Core(string name, bool alongX, float line, int outward, float from, float to, params Gap[] gaps)
    {
        var wall = new Piece(name.Replace(" ", ""));
        Run(from, to, gaps, (a, b, bottom, top) =>
            Along(wall, Wall, alongX, a, b, bottom, top, Mathf.Min(line, line + outward * 0.22f), Mathf.Max(line, line + outward * 0.22f)));
        Place(wall, name);
    }

    // Glass from floor to ceiling: sheets three metres wide between slim white posts.
    static void Window(string name, bool alongX, float line, int outward, float from, float to)
    {
        var id = name.Replace(" ", "");
        var frame = new Piece(id + "Frame");
        var glass = new Piece(id + "Glass");
        var near = Mathf.Min(line + outward * 0.02f, line + outward * 0.14f);
        var far = Mathf.Max(line + outward * 0.02f, line + outward * 0.14f);
        var middle = line + outward * 0.08f;
        Along(frame, White, alongX, from, to, 0, 0.035f, near, far);
        Along(frame, White, alongX, from, to, Height - 0.035f, Height, near, far);
        var panes = Mathf.Max(1, Mathf.RoundToInt((to - from) / 3f));
        for (var i = 0; i <= panes; i++)
        {
            var at = Mathf.Clamp(Mathf.Round(Mathf.Lerp(from, to, i / (float)panes) / Module) * Module, from + 0.022f, to - 0.022f);
            Along(frame, White, alongX, at - 0.022f, at + 0.022f, 0, Height, near, far);
        }
        Along(glass, Glass, alongX, from, to, 0.035f, Height - 0.035f, middle - 0.006f, middle + 0.006f);
        Place(frame, name + " Frame", false);
        PlaceGlass(glass, name + " Glass");
    }

    static void ElevatorCar()
    {
        var car = new Piece("ElevatorCar");
        Block(car, Marble, 37.5f, -0.1f, 3.6f, 39.6f, 0f, 5.4f);
        Block(car, Steel, 39.5f, 0, 3.6f, 39.6f, 2.6f, 5.4f);
        Block(car, Steel, 37.72f, 0, 3.5f, 39.6f, 2.6f, 3.6f);
        Block(car, Steel, 37.72f, 0, 5.4f, 39.6f, 2.6f, 5.5f);
        Block(car, White, 37.72f, 2.6f, 3.5f, 39.6f, 2.7f, 5.5f);
        Block(car, Chrome, 39.42f, 0.95f, 3.7f, 39.45f, 0.99f, 5.3f);
        Block(car, LightPanel, 38f, 2.585f, 3.9f, 39.3f, 2.6f, 5.1f);
        // The shaft, seen from the windows beside it.
        Block(car, Wall, 37.72f, -40f, 3f, 39.8f, Height + 1.2f, 3.4f);
        Block(car, Wall, 37.72f, -40f, 5.6f, 39.8f, Height + 1.2f, 6f);
        Block(car, Wall, 39.65f, -40f, 3.4f, 39.8f, Height + 1.2f, 5.6f);
        Place(car, "Elevator Car", false);
    }

    // A park around the building and the city beyond, seen from high up.
    public static void City(Transform root)
    {
        const float street = -42f;
        var random = new System.Random(21);
        var groups = new Piece[4];
        var facades = new Material[4];
        for (var i = 0; i < 4; i++)
        {
            groups[i] = new Piece("CityBlock" + i);
            facades[i] = OfficeArt.Facade(i);
        }
        for (var gx = -8; gx <= 8; gx++)
        {
            for (var gz = -8; gz <= 8; gz++)
            {
                var ring = Mathf.Max(Mathf.Abs(gx), Mathf.Abs(gz));
                if (ring <= 2)
                {
                    continue;
                }
                var x = 19 + gx * 38f + (float)random.NextDouble() * 8f;
                var z = 10 + gz * 38f + (float)random.NextDouble() * 8f;
                var rise = (float)random.NextDouble();
                var top = street + 12f + rise * rise * (ring - 1.6f) * 15f + ring * 2f;
                var w = 17f + (float)random.NextDouble() * 12f;
                var d = 17f + (float)random.NextDouble() * 12f;
                var pick = random.Next(4);
                Block(groups[pick], facades[pick], x - w / 2, street, z - d / 2, x + w / 2, top, z + d / 2);
                Block(groups[pick], White, x - w / 2 - 0.3f, top, z - d / 2 - 0.3f, x + w / 2 + 0.3f, top + 0.8f, z + d / 2 + 0.3f);
                Block(groups[pick], LightGrey, x - 3, top + 0.8f, z - 2, x + 2, top + 3.4f, z + 3);
            }
        }
        var ground = new Piece("CityGround");
        Block(ground, LightGrey, -340, street - 1, -340, 380, street, 360);
        Block(ground, Grass, -72, street, -78, 110, street + 0.15f, 98);
        foreach (var (x0, z0, x1, z1) in new[] { (-72f, -34f, 110f, -29f), (-72f, 50f, 110f, 55f), (-38f, -78f, -33f, 98f), (72f, -78f, 77f, 98f) })
        {
            Block(ground, Paper, x0, street + 0.15f, z0, x1, street + 0.2f, z1);
        }
        var trees = new Piece("CityTrees");
        for (var i = 0; i < 420; i++)
        {
            var x = -70f + (float)random.NextDouble() * 178f;
            var z = -76f + (float)random.NextDouble() * 172f;
            if (x > -8 && x < 46 && z > -8 && z < 29)
            {
                continue;
            }
            var size = 2.2f + (float)random.NextDouble() * 2.4f;
            trees.AddScaled(Shapes.Ball(size, 9), i % 3 == 0 ? Leaves : LeavesDark, new Vector3(x, street + size * 1.25f, z), new Vector3(1f, 0.9f + 0.4f * (float)random.NextDouble(), 1f), new Vector3(0, i * 37f, 0));
        }
        foreach (var piece in new[] { groups[0], groups[1], groups[2], groups[3], ground, trees })
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(piece.Save(false, false), root);
            GameObjectUtility.SetStaticEditorFlags(instance, StaticEditorFlags.BatchingStatic | StaticEditorFlags.ReflectionProbeStatic);
        }
    }

    static void Along(Piece piece, Material material, bool alongX, float a0, float a1, float y0, float y1, float t0, float t1)
    {
        if (a1 - a0 < 0.002f || y1 - y0 < 0.002f)
        {
            return;
        }
        if (alongX)
        {
            Block(piece, material, a0, y0, t0, a1, y1, t1);
        }
        else
        {
            Block(piece, material, t0, y0, a0, t1, y1, a1);
        }
    }

    // A sharp box given by two corners. Its texture lines up with world metres, so
    // ceiling and floor tiles run on across rooms.
    public static void Block(Piece piece, Material material, float x0, float y0, float z0, float x1, float y1, float z1)
    {
        var center = new Vector3((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2);
        var mesh = Shapes.Box(new Vector3(x1 - x0, y1 - y0, z1 - z0));
        var normals = mesh.normals;
        var uvs = mesh.uv;
        for (var i = 0; i < uvs.Length; i++)
        {
            uvs[i] += Mathf.Abs(normals[i].x) > 0.5f ? new Vector2(center.z, center.y)
                : Mathf.Abs(normals[i].y) > 0.5f ? new Vector2(center.x, center.z)
                : new Vector2(center.x, center.y);
        }
        mesh.uv = uvs;
        piece.Add(mesh, material, center);
    }

    static GameObject Place(Piece piece, string name, bool lightmapped = true, bool solid = true)
    {
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(piece.Save(lightmapped, false), parent);
        instance.name = name;
        if (solid)
        {
            instance.AddComponent<MeshCollider>();
        }
        return instance;
    }

    static void PlaceGlass(Piece piece, string name)
    {
        var instance = Place(piece, name, false);
        GameObjectUtility.SetStaticEditorFlags(instance, StaticEditorFlags.BatchingStatic);
        instance.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }
}
