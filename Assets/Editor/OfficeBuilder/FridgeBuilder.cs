using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// The drinks fridge of the snack room: a built-in cupboard with a glass door, and rows of
// bottles and cans. It is as wide and deep as the closed one it replaces. The front row can be
// taken; the rows behind it are one joined piece.
public static class FridgeBuilder
{
    const int GlassLayer = 2;       // as in Life: people can be seen and talked to through it
    const int Columns = 8;
    const float Spacing = 0.1f;
    const float Front = -0.195f;    // the row that can be taken
    const float Bottom = 0.35f, Top = 2.21f;

    static readonly float[] Shelves = { 0.38f, 0.73f, 1.08f, 1.43f, 1.78f };

    // What stands on the left and on the right half of each shelf, from the lowest up.
    static readonly (string left, string right)[] Stock =
    {
        ("CanSage", "CanSand"), ("Water", "Water"), ("Berry", "Berry"), ("Orange", "Orange"), ("Water", "Water")
    };

    static readonly Dictionary<string, string> Titles = new Dictionary<string, string>
    {
        ["Water"] = "Water", ["Orange"] = "Orange Juice", ["Berry"] = "Berry Juice", ["CanSage"] = "Iced Tea", ["CanSand"] = "Ginger Ale"
    };

    // How high the drink stands in a bottle: full, and after each sip.
    static readonly float[] Levels = { 0.178f, 0.13f, 0.09f, 0.05f, 0.007f };

    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    // Makes the pieces. Call it from OfficeBuild.Pieces.
    public static void Build()
    {
        Cabinet();
        Inside();
        Door();
        foreach (var kind in Titles.Keys)
        {
            for (var stage = 0; stage < Stages(kind); stage++)
            {
                var drink = new Piece($"Drink{kind}{stage}");
                Drink(drink, kind, Vector3.zero, stage, 20);
                drink.Save(false, false);
            }
        }

        var rows = new Piece("SnackFridgeStock");
        for (var shelf = 0; shelf < Shelves.Length; shelf++)
        {
            for (var column = 0; column < Columns; column++)
            {
                for (var row = 1; row <= 2; row++)
                {
                    Drink(rows, Kind(shelf, column), Place(shelf, column) + V(0, 0, row * 0.095f), 0, 12);
                }
            }
        }
        rows.Save(false, false);
    }

    // Brings the fridge to life, and gives the boss a hand for snacks. Call it from Life.Build.
    public static void Install(Transform office, BossController boss)
    {
        var cabinet = Life.Find(office, "SnackFridge");
        var height = Building.Height - 0.01f;
        Box(cabinet.gameObject, V(-0.435f, height / 2f, 0.01f), V(0.03f, height, 0.62f), false);
        Box(cabinet.gameObject, V(0.435f, height / 2f, 0.01f), V(0.03f, height, 0.62f), false);
        Box(cabinet.gameObject, V(0, (Bottom + Top) / 2f, 0.3f), V(0.84f, Top - Bottom, 0.04f), false);
        // These two reach as far out as the closed door, so nobody can stand where it shuts.
        Box(cabinet.gameObject, V(0, (Top + height) / 2f, -0.015f), V(0.84f, height - Top, 0.67f), false);
        Box(cabinet.gameObject, V(0, Bottom / 2f, -0.015f), V(0.84f, Bottom, 0.67f), false);
        foreach (var y in Shelves)
        {
            Box(cabinet.gameObject, V(0, y, 0), V(0.83f, 0.01f, 0.5f), false);
        }

        PrefabUtility.InstantiatePrefab(Prefab("SnackFridgeStock"), cabinet);
        var inside = Loose("SnackFridgeInside", cabinet, Vector3.zero);
        var door = Loose("SnackFridgeDoor", cabinet, V(-0.42f, 0, -0.3f));
        door.layer = GlassLayer;
        var shape = Box(door, V(0.42f, (Bottom + Top) / 2f, -0.02f), V(0.84f, Top - Bottom, 0.04f), false);
        var fridge = Wire.Set(cabinet.gameObject.AddComponent<Fridge>(), ("title", "Fridge"), ("door", door.transform), ("doorShape", shape),
            ("inside", inside.GetComponent<MeshRenderer>()), ("lamp", Lamp(cabinet)), ("sound", Life.Sound(cabinet.gameObject, "Door", 0.22f, 7f)));

        for (var shelf = 0; shelf < Shelves.Length; shelf++)
        {
            for (var column = 0; column < Columns; column++)
            {
                Offer(Kind(shelf, column), cabinet, fridge, Place(shelf, column));
            }
        }
        Hand(boss);
    }

    static void Cabinet()
    {
        var height = Building.Height - 0.01f;
        var cabinet = new Piece("SnackFridge");
        foreach (var x in new[] { -0.435f, 0.435f })
        {
            cabinet.Box(Mats.White, V(x, height / 2f + 0.005f, 0.005f), V(0.03f, height - 0.01f, 0.61f), 0.002f);
        }
        cabinet.Box(Mats.White, V(0, (Top + height) / 2f, 0.005f), V(0.84f, height - Top, 0.61f), 0.002f);
        cabinet.Box(Mats.White, V(0, (Bottom + 0.06f) / 2f, 0.005f), V(0.84f, Bottom - 0.06f, 0.61f), 0.002f);
        cabinet.Box(Mats.Charcoal, V(0, 0.03f, 0.03f), V(0.84f, 0.06f, 0.56f), 0.001f);
        cabinet.Box(Mats.White, V(0, (Bottom + Top) / 2f, 0.3f), V(0.84f, Top - Bottom, 0.02f), 0.001f);
        foreach (var y in Shelves)
        {
            cabinet.Box(Mats.Aluminium, V(0, y, 0), V(0.82f, 0.01f, 0.5f), 0.002f);
        }
        cabinet.Save(true, false);
    }

    // Everything that shines when the door opens: a pale lining, and light strips along the front.
    static void Inside()
    {
        var lining = Mats.Glow("FridgeLining", new Color(0.92f, 0.95f, 0.97f), 0.45f);
        var middle = (Bottom + Top) / 2f;
        var tall = Top - Bottom;
        var inside = new Piece("SnackFridgeInside");
        inside.Box(lining, V(0, middle, 0.286f), V(0.83f, tall - 0.004f, 0.006f), 0.001f);
        inside.Box(lining, V(0, Top - 0.004f, 0), V(0.83f, 0.006f, 0.58f), 0.001f);
        inside.Box(lining, V(0, Bottom + 0.004f, 0), V(0.83f, 0.006f, 0.58f), 0.001f);
        foreach (var x in new[] { -1f, 1f })
        {
            inside.Box(lining, V(x * 0.416f, middle, 0), V(0.006f, tall - 0.004f, 0.58f), 0.001f);
            inside.Box(Mats.LightPanel, V(x * 0.405f, middle, -0.275f), V(0.014f, tall - 0.04f, 0.014f), 0.003f);
        }
        inside.Box(Mats.LightPanel, V(0, Top - 0.014f, -0.275f), V(0.78f, 0.012f, 0.014f), 0.003f);
        inside.Save(false, false);
    }

    // Hangs on its left edge, where its own zero point is. The handle is on the right.
    static void Door()
    {
        var middle = (Bottom + Top) / 2f;
        var door = new Piece("SnackFridgeDoor");
        foreach (var x in new[] { 0.016f, 0.824f })
        {
            door.Box(Mats.Aluminium, V(x, middle, -0.02f), V(0.026f, Top - Bottom, 0.03f), 0.004f);
        }
        foreach (var y in new[] { Bottom + 0.013f, Top - 0.013f })
        {
            door.Box(Mats.Aluminium, V(0.42f, y, -0.02f), V(0.786f, 0.026f, 0.03f), 0.004f);
        }
        door.Box(Mats.Glass, V(0.42f, middle, -0.02f), V(0.786f, Top - Bottom - 0.05f, 0.012f), 0.002f);
        door.Rod(Mats.Aluminium, V(0.822f, 0.95f, -0.075f), V(0.822f, 1.65f, -0.075f), 0.01f, 20);
        foreach (var y in new[] { 1.05f, 1.55f })
        {
            door.Rod(Mats.Aluminium, V(0.822f, y, -0.03f), V(0.822f, y, -0.075f), 0.006f);
        }
        door.Save(false, false);
    }

    static int Stages(string kind) => kind.StartsWith("Can") ? 1 : Levels.Length;

    static string Kind(int shelf, int column) => column < Columns / 2 ? Stock[shelf].left : Stock[shelf].right;

    static Vector3 Place(int shelf, int column) => V((column - (Columns - 1) / 2f) * Spacing, Shelves[shelf] + 0.0055f, Front);

    static void Drink(Piece piece, string kind, Vector3 at, int stage, int sides)
    {
        switch (kind)
        {
            case "Water": Bottle(piece, Mats.Water, Mats.Water, false, at, stage, sides); break;
            case "Orange": Bottle(piece, Mats.Amber, Mats.Glass, true, at, stage, sides); break;
            case "Berry": Bottle(piece, Mats.Red, Mats.Glass, true, at, stage, sides); break;
            case "CanSage": Can(piece, Mats.Sage, at, sides); break;
            default: Can(piece, Mats.Sand, at, sides); break;
        }
    }

    // Half a litre, 22 cm tall. Every stage adds its materials in the same order, because the
    // stages take turns on one renderer.
    static void Bottle(Piece piece, Material drink, Material shell, bool label, Vector3 at, int stage, int sides)
    {
        var level = Levels[stage];
        var filling = stage == 0
            ? new[] { P(0, 0.004f), P(0.0305f, 0.004f), P(0.0305f, 0.134f), P(0.0235f, 0.16f), P(0.0165f, level), P(0, level) }
            : new[] { P(0, 0.004f), P(0.0305f, 0.004f), P(0.0305f, level), P(0, level) };
        piece.Add(Shapes.Lathe(sides, filling), drink, at);
        piece.Add(Shapes.Cylinder(0.0155f, 0.004f, sides), Mats.White, at + V(0, 0.199f, 0));
        if (stage == 0)
        {
            piece.Add(Shapes.Cylinder(0.0158f, 0.017f, sides), Mats.White, at + V(0, 0.2125f, 0));
        }
        if (label)
        {
            piece.Add(Shapes.Lathe(sides, P(0.0334f, 0.045f), P(0.0334f, 0.112f)), Mats.White, at);
        }
        piece.Add(Shapes.Lathe(sides, P(0, 0), P(0.029f, 0), P(0.033f, 0.005f), P(0.033f, 0.135f), P(0.026f, 0.162f), P(0.0135f, 0.187f), P(0.0135f, 0.213f)), shell, at);
    }

    static void Can(Piece piece, Material color, Vector3 at, int sides)
    {
        piece.Add(Shapes.Lathe(sides, P(0.032f, 0.009f), P(0.033f, 0.013f), P(0.033f, 0.106f), P(0.0322f, 0.11f)), color, at);
        piece.Add(Shapes.Lathe(sides, P(0, 0.006f), P(0.022f, 0.003f), P(0.026f, 0), P(0.032f, 0.009f)), Mats.Aluminium, at);
        piece.Add(Shapes.Lathe(sides, P(0.0322f, 0.11f), P(0.0275f, 0.119f), P(0.0275f, 0.122f), P(0.026f, 0.122f), P(0.0255f, 0.117f), P(0, 0.117f)), Mats.Aluminium, at);
        piece.Box(Mats.Aluminium, at + V(0, 0.1185f, -0.006f), V(0.012f, 0.0015f, 0.022f), 0.0006f);
    }

    static Vector2 P(float radius, float height) => new Vector2(radius, height);

    // One drink of the front row.
    static void Offer(string kind, Transform cabinet, Fridge fridge, Vector3 at)
    {
        var can = Stages(kind) == 1;
        var item = Loose($"Drink{kind}0", cabinet, at);
        var tall = can ? 0.122f : 0.22f;
        Box(item, V(0, tall / 2f, 0), V(0.075f, tall, 0.075f), true);
        Wire.Set(item.AddComponent<Snack>(), ("title", Titles[kind]), ("fridge", fridge), ("sound", Sounds.Load("Sip")),
            ("stages", Shown($"Drink{kind}", Stages(kind))), ("tastes", 4), ("tip", can ? 62f : 68f),
            ("held", can ? V(0.19f, -0.25f, 0.4f) : V(0.19f, -0.3f, 0.4f)),
            ("lip", can ? V(0, 0.121f, -0.026f) : V(0, 0.213f, 0)),
            ("grip", can ? V(0.05f, 0.055f, -0.05f) : V(0.05f, 0.08f, -0.05f)));
    }

    // Above the door opening, shining down and a little inward: it lights the bottles, the hand
    // that takes one, and a patch of floor. Fridge turns it on.
    static Light Lamp(Transform cabinet)
    {
        var lamp = new GameObject("Fridge Light").AddComponent<Light>();
        lamp.gameObject.AddComponent<UniversalAdditionalLightData>();
        lamp.transform.SetParent(cabinet, false);
        lamp.transform.SetLocalPositionAndRotation(V(0, Top + 0.05f, -0.42f), Quaternion.Euler(76f, 0, 0));
        lamp.type = LightType.Spot;
        lamp.color = new Color(0.97f, 0.985f, 1f);
        lamp.intensity = 0.8f;
        lamp.range = 3f;
        lamp.spotAngle = 110f;
        lamp.innerSpotAngle = 45f;
        lamp.shadows = LightShadows.None;
        lamp.lightmapBakeType = LightmapBakeType.Realtime;
        lamp.enabled = false;
        return lamp;
    }

    static void Hand(BossController boss)
    {
        var body = boss.GetComponentInChildren<BossBody>().gameObject;
        var fingers = body.GetComponentsInChildren<Transform>().Where(b => Regex.IsMatch(b.name, "^Bip01 R Finger[1-4]1?$")).ToArray();
        var sound = body.AddComponent<AudioSource>();
        sound.playOnAwake = false;
        sound.volume = 0.22f;
        Wire.Set(body.AddComponent<SnackHand>(), ("boss", boss), ("view", boss.GetComponentInChildren<Camera>().transform), ("fingers", fingers), ("sound", sound));
    }

    // The shapes a snack goes through, from whole to finished.
    public static Mesh[] Shown(string piece, int stages)
    {
        return Enumerable.Range(0, stages).Select(i => AssetDatabase.LoadAssetAtPath<Mesh>($"{Piece.MeshFolder}/{piece}{i}.asset")).ToArray();
    }

    // A piece that moves, so it is not part of the fixed scene.
    public static GameObject Loose(string piece, Transform parent, Vector3 at)
    {
        var item = (GameObject)PrefabUtility.InstantiatePrefab(Prefab(piece), parent);
        item.transform.localPosition = at;
        item.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
        GameObjectUtility.SetStaticEditorFlags(item, 0);
        return item;
    }

    static GameObject Prefab(string piece) => AssetDatabase.LoadAssetAtPath<GameObject>($"{Piece.PrefabFolder}/{piece}.prefab");

    static BoxCollider Box(GameObject on, Vector3 center, Vector3 size, bool trigger)
    {
        var box = on.AddComponent<BoxCollider>();
        box.center = center;
        box.size = size;
        box.isTrigger = trigger;
        return box;
    }
}
