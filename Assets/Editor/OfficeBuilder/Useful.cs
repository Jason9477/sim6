using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Everything the boss can use with F: doors, chairs, taps, light switches, the coffee
// machine, and places to put a mug down.
public static class Useful
{
    // Not seen by the F ray, but the camera blends its look when inside.
    public const int LookLayer = 1;

    static readonly Dictionary<string, string> DoorNames = new Dictionary<string, string>
    {
        ["Door Work Room A"] = "Studio A", ["Door Work Room B"] = "Studio B", ["Door Boss Office"] = "Boss Office",
        ["Door Meeting Room"] = "Meeting Room", ["Door Bathroom"] = "Restrooms", ["Door Storage"] = "Print & Storage"
    };

    public static void Doors(Transform office, LayerMask people, int glassLayer, List<Transform> ignore)
    {
        foreach (var door in office.GetComponentsInChildren<Transform>().Where(t => DoorNames.ContainsKey(t.name)).ToArray())
        {
            if (door.name != "Door Bathroom" && door.name != "Door Storage")
            {
                door.gameObject.layer = glassLayer;
            }
            Wire.Set(door.gameObject.AddComponent<Door>(), ("title", DoorNames[door.name]), ("people", people), ("sound", Life.Sound(door.gameObject, "Door", 0.35f, 9f)));
            ignore.Add(door);
        }
        foreach (var door in office.GetComponentsInChildren<Transform>().Where(t => t.name == "StallDoor").ToArray())
        {
            GameObjectUtility.SetStaticEditorFlags(door.gameObject, 0);
            Wire.Set(door.gameObject.AddComponent<Door>(), ("title", "Stall"), ("people", people), ("width", 0.83f), ("sound", Life.Sound(door.gameObject, "Door", 0.25f, 7f)));
        }
    }

    static readonly Vector3[] SofaSeats = { new Vector3(-0.5f, 0, -0.12f), new Vector3(0.5f, 0, -0.12f) };

    // seat: height of the cushion. The place faces along the given yaw, from the furniture's own.
    static readonly (string piece, string title, float seat, float yaw, Vector3[] at)[] Chairs =
    {
        ("BossChair", "Your Chair", 0.5f, 0f, new[] { new Vector3(0, 0, 0.02f) }),
        ("Head Chair", "Head of the Table", 0.5f, 0f, new[] { new Vector3(0, 0, 0.02f) }),
        ("Sofa", "Sofa", 0.44f, 180f, SofaSeats),
        ("Waiting Sofa", "Sofa", 0.44f, 180f, SofaSeats),
        ("LoungeChair", "Armchair", 0.44f, 180f, new[] { new Vector3(0, 0, -0.06f) }),
        ("Front Chair", "Armchair", 0.44f, 180f, new[] { new Vector3(0, 0, -0.06f) }),
        ("CafeChair", "Chair", 0.46f, 0f, new[] { new Vector3(0, 0, 0.03f) }),
        ("Bench", "Bench", 0.47f, 180f, new[] { new Vector3(-0.4f, 0, 0), new Vector3(0.4f, 0, 0) }),
        ("Toilet", "Toilet", 0.42f, 180f, new[] { new Vector3(0, 0, -0.08f) })
    };

    public static void Seats(Transform office)
    {
        foreach (var piece in office.GetComponentsInChildren<Transform>().ToArray())
        {
            if (piece.name == "BarStool")
            {
                // Round, so it has no front of its own: face the island.
                var stool = Life.Point(piece, "Sit", new Vector3(piece.position.x, 0, piece.position.z), 90f);
                Wire.Set(stool.gameObject.AddComponent<SitPlace>(), ("title", "Bar Stool"), ("seatHeight", 0.74f), ("eyeAbove", 0.72f));
                continue;
            }
            foreach (var (name, title, seat, yaw, places) in Chairs)
            {
                if (piece.name != name)
                {
                    continue;
                }
                foreach (var at in places)
                {
                    var sit = Life.Point(piece, "Sit", piece.TransformPoint(at), piece.eulerAngles.y + yaw);
                    Wire.Set(sit.gameObject.AddComponent<SitPlace>(), ("title", title), ("seatHeight", seat));
                }
            }
        }
    }

    // Where people wait in the boss's office until they are called: the sofa beside the desk
    // first, then the other one. The boss can sit there too, while it is free.
    public static Seat[] Waiting(Transform office)
    {
        var room = Life.Find(office, "Boss Office");
        return new[] { "Waiting Sofa", "Sofa" }.Select(name => Life.Find(room, name)).SelectMany(sofa => sofa.GetComponentsInChildren<SitPlace>().Select(sit => Guest(sofa, sit))).ToArray();
    }

    // The chair right in front of the boss's desk.
    public static Seat Front(Transform office)
    {
        var chair = Life.Find(office, "Front Chair");
        return Guest(chair, chair.GetComponentInChildren<SitPlace>());
    }

    // The chairs in the snack room roll back a little when somebody sits down.
    public static Seat[] Cafe(Transform office)
    {
        return office.GetComponentsInChildren<Transform>().Where(t => t.name == "CafeChair").ToArray().Select(chair =>
        {
            foreach (var part in chair.GetComponentsInChildren<Transform>())
            {
                GameObjectUtility.SetStaticEditorFlags(part.gameObject, 0);
            }
            var place = Life.Point(chair.parent, "Cafe Seat", chair.position, chair.eulerAngles.y);
            var seat = Wire.Set(place.gameObject.AddComponent<Seat>(), ("label", "Snack Room"), ("isDesk", false), ("chair", chair),
                ("pulledIn", 0f), ("pushedOut", -0.3f), ("approach", new Vector3(0.6f, 0, 0.05f)));
            Wire.Set(chair.GetComponentInChildren<SitPlace>(), ("shared", seat));
            return seat;
        }).ToArray();
    }

    static Seat Guest(Transform piece, SitPlace sit)
    {
        var place = Life.Point(piece, "Seat", new Vector3(sit.transform.position.x, 0, sit.transform.position.z), piece.eulerAngles.y + 180f);
        var seat = Wire.Set(place.gameObject.AddComponent<Seat>(), ("label", "Boss Office"), ("isDesk", false),
            ("pulledIn", 0.02f), ("pushedOut", 0.02f), ("approach", new Vector3(0, 0, 0.82f)));
        Wire.Set(sit, ("shared", seat));
        return seat;
    }

    // The printer in the storage room, with a sheet inside that slides out.
    public static void Print(Transform office)
    {
        var printer = Life.Find(office, "Printer");
        Box(printer.gameObject, new Vector3(0, 0.5f, 0), new Vector3(0.62f, 1.1f, 0.62f), false);
        var piece = new Piece("PrinterSheet");
        piece.Box(Mats.Paper, Vector3.zero, new Vector3(0.21f, 0.002f, 0.297f), 0f);
        var sheet = (GameObject)PrefabUtility.InstantiatePrefab(piece.Save(false, false), printer);
        sheet.transform.SetLocalPositionAndRotation(new Vector3(0, 0.888f, 0.02f), Quaternion.identity);
        GameObjectUtility.SetStaticEditorFlags(sheet, 0);
        Wire.Set(printer.gameObject.AddComponent<Printer>(), ("title", "Printer"), ("sheet", sheet.transform), ("sheetOut", new Vector3(0, 0, -0.3f)),
            ("hum", Life.Sound(printer.gameObject, "Printer", 0.5f, 8f)));
    }

    // A crumpled sheet, for the boss to throw.
    public static void Paper(BossController boss, OfficeServer server, OfficeFloor floor, Transform eyes, LayerMask people, LayerMask blocks)
    {
        var mesh = Object.Instantiate(Shapes.Ball(PaperBall.Radius, 9));
        var points = mesh.vertices;
        for (var i = 0; i < points.Length; i++)
        {
            var p = points[i] * 1000f;
            points[i] *= 0.72f + 0.5f * Mathf.PerlinNoise(p.x * 0.09f + p.y * 0.05f + 40f, p.z * 0.09f - p.y * 0.07f + 40f);
        }
        mesh.vertices = points;
        mesh.RecalculateNormals();
        var piece = new Piece("PaperBall");
        piece.Add(mesh, Mats.Paper, Vector3.zero);
        var ball = (GameObject)PrefabUtility.InstantiatePrefab(piece.Save(false, false), boss.transform);
        GameObjectUtility.SetStaticEditorFlags(ball, 0);
        ball.SetActive(false);
        var part = Wire.Set(ball.AddComponent<PaperBall>(), ("people", people), ("blocks", blocks), ("sound", Life.Sound(ball, "PaperRustle", 0.5f, 8f)), ("bounce", Sounds.Load("PaperRustle")));
        Wire.Set(eyes.gameObject.AddComponent<BossPaper>(), ("boss", boss), ("server", server), ("ball", part), ("people", people), ("blocks", blocks), ("floor", floor),
            ("sound", Life.Sound(boss.gameObject, "BinDrop", 0.6f, 9f)), ("drop", Sounds.Load("BinDrop")));
    }

    public static CoffeeMachine Coffee(Transform office)
    {
        var machine = Life.Find(office, "CoffeeMachine");
        Box(machine.gameObject, new Vector3(0, 0.27f, -0.02f), new Vector3(0.34f, 0.56f, 0.44f), false);
        var tray = Life.Point(machine, "Tray", machine.TransformPoint(new Vector3(0, 0.03f, -0.2f)), machine.eulerAngles.y);
        var button = Life.Point(machine, "Button", machine.TransformPoint(new Vector3(0, 0.355f, -0.18f)), machine.eulerAngles.y);
        var stand = Life.Point(machine, "Stand", new Vector3(16.92f, 0, 4.15f), 90f);
        var cup = Loose("MugWhite", tray);
        var stream = Loose("CoffeeStream", tray);
        return Wire.Set(machine.gameObject.AddComponent<CoffeeMachine>(), ("title", "Coffee Machine"), ("stand", stand), ("button", button), ("tray", tray),
            ("cup", cup), ("stream", stream), ("sound", Life.Sound(machine.gameObject, "Coffee", 0.6f, 9f)));
    }

    // The first one is on the boss's desk, where employees bring coffee.
    public static CupPlace[] Cups(Transform office, List<Transform> ignore)
    {
        var parent = new GameObject("Cup Places").transform;
        parent.SetParent(office, false);
        var places = new (string name, string title, Vector3 at, Vector3 stand, float yaw)[]
        {
            ("Boss Desk", "Desk", new Vector3(34.12f, 0.77f, 17.5f), new Vector3(34.78f, 0, 17.5f), 270f),
            ("Boss Table", "Coffee Table", new Vector3(29.4f, 0.375f, 14.78f), new Vector3(29.15f, 0, 16.2f), 180f),
            ("Meeting Table", "Meeting Table", new Vector3(2.9f, 0.75f, 4.15f), new Vector3(2f, 0, 5.6f), 150f),
            ("Island", "Kitchen Island", new Vector3(14.62f, 0.93f, 4.25f), new Vector3(14.05f, 0, 4.25f), 90f),
            ("Kitchen Counter", "Kitchen Counter", new Vector3(17.44f, 0.92f, 5.35f), new Vector3(16.92f, 0, 5.35f), 90f)
        };
        return places.Select(p =>
        {
            var place = Life.Point(parent, p.name, p.at, 0f);
            Box(place.gameObject, new Vector3(0, 0.08f, 0), new Vector3(0.26f, 0.2f, 0.26f), true);
            ignore.Add(place);
            var mug = Loose("MugWhite", place);
            return Wire.Set(place.gameObject.AddComponent<CupPlace>(), ("title", p.title), ("mug", mug), ("stand", Life.Point(place, "Stand", p.stand, p.yaw)));
        }).ToArray();
    }

    public static void Taps(Transform office)
    {
        var sinks = Life.Find(office, "SinkCounter");
        foreach (var x in new[] { -1.5f, 0f, 1.5f })
        {
            var tap = Life.Point(sinks, "Tap", sinks.TransformPoint(new Vector3(x, 1f, 0f)), sinks.eulerAngles.y);
            var water = Loose("WaterStream", tap);
            water.transform.position = sinks.TransformPoint(new Vector3(x, 0.885f, 0.035f));
            var flow = Life.Sound(tap.gameObject, "WaterTap", 0.4f, 6f);
            flow.loop = true;
            Wire.Set(tap.gameObject.AddComponent<Appliance>(), ("title", "Tap"), ("turnOn", "Turn on"), ("turnOff", "Turn off"),
                ("whileOn", new[] { water }), ("running", flow), ("seconds", 8f));
        }
    }

    // The two rooms without windows. Their light is baked in, so with the switch off the
    // panels disappear and the camera's view darkens while it is inside.
    public static void LightSwitches(Transform office)
    {
        var rooms = new (string title, float x, Bounds room)[]
        {
            ("Restroom Lights", 18.5f, new Bounds(new Vector3(21f, 1.8f, 4.5f), new Vector3(5.8f, 3.7f, 8.95f))),
            ("Storage Lights", 24.85f, new Bounds(new Vector3(25.5f, 1.8f, 4.5f), new Vector3(2.8f, 3.7f, 8.95f)))
        };
        var switches = office.GetComponentsInChildren<Transform>().Where(t => t.name == "LightSwitch").ToArray();
        foreach (var (title, x, room) in rooms)
        {
            var lights = Life.Find(office, "Lighting").GetComponentsInChildren<Transform>()
                .Where(t => (t.name.StartsWith("LightPanel") || t.name == "Shadow Light") && room.Contains(new Vector3(t.position.x, 1.8f, t.position.z))).Select(t => t.gameObject).ToArray();
            var dark = new GameObject("Lights Off - " + title) { layer = LookLayer };
            dark.transform.SetParent(office, false);
            dark.transform.position = room.center;
            Box(dark, Vector3.zero, room.size, true);
            var look = dark.AddComponent<Volume>();
            look.isGlobal = false;
            look.priority = 10f;
            look.sharedProfile = Dark();
            dark.SetActive(false);
            var item = switches.OrderBy(t => Mathf.Abs(t.position.x - x)).First().gameObject;
            Box(item, Vector3.zero, new Vector3(0.16f, 0.16f, 0.05f), false);
            Wire.Set(item.AddComponent<Appliance>(), ("title", title), ("turnOn", "Turn on"), ("turnOff", "Turn off"), ("on", true),
                ("whileOn", lights), ("whileOff", new[] { dark }), ("click", Life.Sound(item, "Click", 0.6f, 5f)));
        }
    }

    static VolumeProfile Dark()
    {
        const string path = "Assets/Office/LightsOff.asset";
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);
            var color = profile.Add<ColorAdjustments>();
            color.postExposure.Override(-4.2f);
            color.saturation.Override(-35f);
            AssetDatabase.AddObjectToAsset(color, profile);
            AssetDatabase.SaveAssets();
        }
        return profile;
    }

    static GameObject Loose(string piece, Transform parent)
    {
        var item = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"{Piece.PrefabFolder}/{piece}.prefab"), parent);
        GameObjectUtility.SetStaticEditorFlags(item, 0);
        return item;
    }

    static void Box(GameObject on, Vector3 center, Vector3 size, bool trigger)
    {
        var box = on.AddComponent<BoxCollider>();
        box.center = center;
        box.size = size;
        box.isTrigger = trigger;
    }
}
