using UnityEditor;
using UnityEngine;
using static Mats;

// The small things that make the rooms look used: cables, stationery, glasses, books, sockets.
// Everything that stands together is one piece with one renderer, so the many small shapes cost little.
// Small things have no collider: nobody bumps into a pen, and the paths stay as they are.
// Kept free on purpose: the places in Useful.Cups, and (0.42, 0) on every desk, where coffee is put down.
public static class Details
{
    const float DeskTop = 0.74f;

    static Transform root;

    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    public static void Build(Transform parent)
    {
        root = parent;
        Desks();
        Boss();
        Meeting();
        Kitchen();
        Bathroom();
        Storage();
        Reception();
        Corridor();
        Studios();
    }

    // An open box with twelve biscuits, for whoever comes for a coffee.
    static void Biscuits(Vector3 at)
    {
        var tray = new Piece("BiscuitBox");
        tray.Box(Oak, V(0, 0.004f, 0), V(0.2f, 0.008f, 0.27f), 0.003f);
        tray.Box(Oak, V(0.098f, 0.018f, 0), V(0.006f, 0.036f, 0.27f), 0.002f);
        tray.Box(Oak, V(-0.098f, 0.018f, 0), V(0.006f, 0.036f, 0.27f), 0.002f);
        tray.Box(Oak, V(0, 0.018f, 0.132f), V(0.19f, 0.036f, 0.006f), 0.002f);
        tray.Box(Oak, V(0, 0.018f, -0.132f), V(0.19f, 0.036f, 0.006f), 0.002f);
        tray.Box(Paper, V(0, 0.0095f, 0), V(0.186f, 0.002f, 0.254f), 0.0005f);
        var box = Place(tray, "Biscuit Box", at);
        var one = new Piece("Biscuit");
        one.Add(Shapes.Cylinder(0.026f, 0.009f, 24), Sand, V(0, 0, 0));
        var prefab = one.Save(false);
        var biscuits = new Transform[12];
        for (var i = 0; i < biscuits.Length; i++)
        {
            var biscuit = Stand(prefab, "Biscuit " + (i + 1), at + V((i % 3 - 1) * 0.059f, 0.0115f, (i / 3 - 1.5f) * 0.06f), i * 47f).transform;
            GameObjectUtility.SetStaticEditorFlags(biscuit.gameObject, 0);
            biscuit.SetParent(box.transform, true);
            biscuits[i] = biscuit;
        }
        var stand = new GameObject("Stand").transform;
        stand.SetParent(box.transform, false);
        stand.SetLocalPositionAndRotation(V(0.72f, -at.y, 0), Quaternion.Euler(0, 270, 0));
        Wire.Set(box.AddComponent<SnackRound>(), ("biscuits", biscuits), ("stand", stand));
    }

    static GameObject Place(Piece piece, string name, Vector3 at, float yaw = 0f, bool collider = false, bool lightmapped = false)
    {
        return Stand(piece.Save(lightmapped, collider), name, at, yaw);
    }

    static GameObject Stand(GameObject prefab, string name, Vector3 at, float yaw)
    {
        var item = (GameObject)PrefabUtility.InstantiatePrefab(prefab, root);
        item.name = name;
        item.transform.SetLocalPositionAndRotation(at, Quaternion.Euler(0, yaw, 0));
        return item;
    }

    // A piece that was modelled with the furniture.
    static GameObject Ready(string prefab, Vector3 at, float yaw = 0f) =>
        Stand(AssetDatabase.LoadAssetAtPath<GameObject>($"{Piece.PrefabFolder}/{prefab}.prefab"), prefab, at, yaw);

    // ---- Things that are used more than once. at: where they stand.

    static void PenCup(Piece piece, Vector3 at, Material cup)
    {
        piece.Add(Shapes.Lathe(28, new Vector2(0, 0), new Vector2(0.037f, 0), new Vector2(0.039f, 0.003f), new Vector2(0.039f, 0.098f),
            new Vector2(0.036f, 0.098f), new Vector2(0.036f, 0.006f), new Vector2(0, 0.006f)), cup, at);
        var pens = new[] { (Charcoal, 0.014f, 0.01f, 0.165f), (Blue, -0.016f, 0.012f, 0.155f), (Oak, 0.004f, -0.018f, 0.175f), (White, -0.01f, -0.012f, 0.15f) };
        foreach (var (color, x, z, high) in pens)
        {
            piece.Rod(color, at + V(x * 0.4f, 0.008f, z * 0.4f), at + V(x * 1.9f, high, z * 1.9f), 0.0038f, 10);
        }
    }

    static void NotePad(Piece piece, Vector3 at, float yaw, Material cover)
    {
        var turn = Quaternion.Euler(0, yaw, 0);
        piece.Box(cover, at + V(0, 0.004f, 0), V(0.148f, 0.008f, 0.21f), 0.002f, V(0, yaw, 0));
        piece.Box(Paper, at + V(0, 0.0088f, 0), V(0.142f, 0.0022f, 0.204f), 0.0008f, V(0, yaw, 0));
        piece.Rod(Charcoal, at + turn * V(0.045f, 0.0138f, -0.06f), at + turn * V(0.062f, 0.0138f, 0.075f), 0.0036f, 10);
    }

    static void Books(Piece piece, Vector3 at, float yaw, int first, int count)
    {
        var colors = new[] { White, Sage, Sand, Charcoal, LightGrey, Linen, Oak };
        var along = 0f;
        for (var i = 0; i < count; i++)
        {
            var pick = first + i * 3;
            float thick = 0.018f + pick % 4 * 0.007f, high = 0.2f + pick % 5 * 0.014f, deep = 0.14f + pick % 3 * 0.012f;
            var middle = Quaternion.Euler(0, yaw, 0) * V(along + thick * 0.5f, high * 0.5f, 0);
            piece.Box(colors[pick % colors.Length], at + middle, V(thick, high, deep), 0.002f, V(0, yaw, 0));
            piece.Box(Paper, at + middle + V(0, 0.0015f, 0), V(thick - 0.005f, high, deep - 0.006f), 0.0008f, V(0, yaw, 0));
            along += thick + 0.0015f;
        }
    }

    static void Tumbler(Piece piece, Vector3 at)
    {
        piece.Add(Shapes.Lathe(28, new Vector2(0, 0), new Vector2(0.03f, 0), new Vector2(0.036f, 0.1f), new Vector2(0.034f, 0.1f),
            new Vector2(0.0285f, 0.008f), new Vector2(0, 0.008f)), Glass, at);
    }

    static void Carafe(Piece piece, Vector3 at)
    {
        piece.Add(Shapes.Lathe(36, new Vector2(0, 0), new Vector2(0.05f, 0), new Vector2(0.056f, 0.02f), new Vector2(0.05f, 0.14f),
            new Vector2(0.026f, 0.2f), new Vector2(0.03f, 0.25f), new Vector2(0.028f, 0.25f), new Vector2(0.024f, 0.2f), new Vector2(0, 0.19f)), Glass, at);
        piece.Add(Shapes.Cylinder(0.046f, 0.12f, 28), Water, at + V(0, 0.066f, 0));
        piece.Add(Shapes.Cylinder(0.021f, 0.03f, 24), Oak, at + V(0, 0.258f, 0));
    }

    static void Phone(Piece piece, Vector3 at, float yaw)
    {
        piece.Add(Shapes.Cylinder(0.05f, 0.007f, 36), White, at + V(0, 0.0035f, 0));
        piece.Box(Charcoal, at + V(0, 0.0112f, 0), V(0.072f, 0.0078f, 0.15f), 0.0035f, V(0, yaw, 0));
        piece.Box(ScreenOff, at + V(0, 0.0154f, 0), V(0.068f, 0.0008f, 0.145f), 0.0003f, V(0, yaw, 0));
    }

    static void PhotoFrame(Piece piece, Vector3 at, float yaw, Material edge, Material picture)
    {
        var turn = Quaternion.Euler(0, yaw, 0);
        piece.Box(edge, at + V(0, 0.082f, 0), V(0.125f, 0.165f, 0.012f), 0.002f, V(12, yaw, 0));
        piece.Box(Paper, at + turn * V(0, 0.082f, -0.0062f), V(0.108f, 0.148f, 0.0015f), 0.0005f, V(12, yaw, 0));
        piece.Box(picture, at + turn * V(0, 0.082f, -0.0072f), V(0.076f, 0.108f, 0.0012f), 0.0005f, V(12, yaw, 0));
        piece.Box(edge, at + turn * V(0, 0.05f, 0.045f), V(0.03f, 0.105f, 0.004f), 0.001f, V(-32, yaw, 0));
    }

    static void Tissues(Piece piece, Vector3 at, float yaw)
    {
        piece.Box(White, at + V(0, 0.04f, 0), V(0.23f, 0.08f, 0.12f), 0.008f, V(0, yaw, 0));
        piece.Box(Charcoal, at + V(0, 0.0802f, 0), V(0.11f, 0.001f, 0.03f), 0.0004f, V(0, yaw, 0));
        piece.Box(Paper, at + V(0.01f, 0.1f, 0), V(0.075f, 0.05f, 0.002f), 0.0008f, V(16, yaw + 10, 12));
        piece.Box(Paper, at + V(-0.012f, 0.095f, 0.004f), V(0.06f, 0.045f, 0.002f), 0.0008f, V(-18, yaw - 14, -8));
    }

    // A cable that hangs between two points.
    static void Cable(Piece piece, Material material, Vector3 from, Vector3 to, float sag, float radius = 0.0032f)
    {
        const int Steps = 10;
        var last = from;
        for (var i = 1; i <= Steps; i++)
        {
            var t = i / (float)Steps;
            var next = Vector3.Lerp(from, to, t) + Vector3.down * (sag * 4f * t * (1f - t));
            piece.Rod(material, last, next, radius, 8);
            last = next;
        }
    }

    // ---- The rooms

    static void Desks()
    {
        for (var number = 0; number < 12; number++)
        {
            var name = $"Desk {(number < 6 ? 'A' : 'B')}{number % 6 + 1}";
            var desk = GameObject.Find(name);
            if (desk == null)
            {
                Debug.LogWarning($"Details: there is no {name}.");
                continue;
            }
            var kind = number % 6;
            Place(DeskThings(kind), $"{name} Things", desk.transform.position, desk.transform.eulerAngles.y);
            // Below the table top nothing differs. The drawers stand away from the knees.
            Place(BelowDesk(), $"{name} Cables", desk.transform.position, desk.transform.eulerAngles.y);
            Ready("Pedestal", desk.transform.TransformPoint(V(-0.62f, 0, 0.06f)), desk.transform.eulerAngles.y);
        }
    }

    static Piece DeskThings(int kind)
    {
        var piece = new Piece("DeskThings" + (char)('A' + kind));
        // A felt mat under the keyboard and the mouse.
        piece.Box(kind % 3 == 0 ? MidGrey : kind % 3 == 1 ? Sand : Sage, V(0.09f, DeskTop - 0.0004f, -0.145f), V(0.86f, 0.0022f, 0.33f), 0.001f);
        // The monitor's cable goes through a round opening behind the stand.
        piece.Add(Shapes.Cylinder(0.034f, 0.003f, 28), Charcoal, V(0.17f, DeskTop + 0.0012f, 0.34f));
        piece.Add(Shapes.Cylinder(0.027f, 0.0036f, 28), Black, V(0.17f, DeskTop + 0.0014f, 0.34f));
        Cable(piece, White, V(0.03f, DeskTop + 0.2f, 0.215f), V(0.17f, DeskTop + 0.002f, 0.34f), 0.05f);

        switch (kind)
        {
            case 0:
                PenCup(piece, V(0.66f, DeskTop, 0.2f), White);
                NotePad(piece, V(-0.62f, DeskTop, -0.16f), 8f, Sage);
                Phone(piece, V(0.6f, DeskTop, 0.03f), 12f);
                break;
            case 1:
                Books(piece, V(0.52f, DeskTop, 0.27f), 0f, 1, 6);
                Tissues(piece, V(-0.62f, DeskTop, 0.28f), 6f);
                NotePad(piece, V(0.7f, DeskTop, -0.02f), -10f, Charcoal);
                break;
            case 2:
                PhotoFrame(piece, V(-0.64f, DeskTop, 0.22f), -22f, Oak, Blue);
                PenCup(piece, V(-0.47f, DeskTop, 0.27f), Sand);
                NotePad(piece, V(-0.62f, DeskTop, -0.12f), 14f, White);
                break;
            case 3:
                Books(piece, V(-0.78f, DeskTop, 0.27f), 0f, 4, 7);
                Phone(piece, V(-0.72f, DeskTop, 0.02f), -8f);
                NotePad(piece, V(-0.6f, DeskTop, -0.24f), 5f, Sand);
                break;
            case 4:
                PhotoFrame(piece, V(-0.6f, DeskTop, 0.25f), -16f, Aluminium, Sage);
                PenCup(piece, V(-0.75f, DeskTop, 0.16f), Charcoal);
                Tumbler(piece, V(-0.55f, DeskTop, -0.02f));
                piece.Box(Oak, V(-0.55f, DeskTop + 0.0005f, -0.02f), V(0.1f, 0.004f, 0.1f), 0.0015f);
                break;
            default:
                Tissues(piece, V(0.66f, DeskTop, 0.24f), -5f);
                Books(piece, V(-0.76f, DeskTop, 0.27f), 0f, 2, 5);
                NotePad(piece, V(-0.7f, DeskTop, -0.2f), 11f, Sage);
                break;
        }
        // A few square notes, the topmost one a little askew.
        for (var i = 0; i < 3; i++)
        {
            piece.Box(i == 2 ? Sand : Paper, V(0.45f, DeskTop + 0.0015f + i * 0.0022f, 0.17f), V(0.076f, 0.002f, 0.076f), 0.0005f, V(0, kind * 5 + i * 6, 0));
        }
        return piece;
    }

    static Piece BelowDesk()
    {
        var piece = new Piece("DeskCables");
        // A white tray for the sockets, and one tidy cable to the floor.
        piece.Box(White, V(0.05f, 0.56f, 0.33f), V(0.9f, 0.006f, 0.13f), 0.002f);
        piece.Box(White, V(0.05f, 0.585f, 0.267f), V(0.9f, 0.05f, 0.004f), 0.0015f);
        piece.Box(Charcoal, V(0, 0.585f, 0.33f), V(0.42f, 0.04f, 0.055f), 0.005f);
        for (var i = 0; i < 4; i++)
        {
            piece.Box(White, V(-0.14f + i * 0.09f, 0.612f, 0.33f), V(0.034f, 0.024f, 0.034f), 0.004f);
        }
        Cable(piece, Charcoal, V(0.17f, 0.7f, 0.34f), V(0.13f, 0.62f, 0.33f), 0f);
        Cable(piece, White, V(0.45f, 0.57f, 0.33f), V(0.8f, 0.3f, 0.37f), 0.05f, 0.006f);
        Cable(piece, White, V(0.8f, 0.3f, 0.37f), V(0.82f, 0.01f, 0.37f), 0f, 0.006f);
        return piece;
    }

    static void Boss()
    {
        // The boss sits north of the desk and looks south. This stands on the desk top with its middle there,
        // so SitStandDeskBuilder takes it along when the desk moves. The phone and the lamp have their own places.
        var desk = new Piece("BossDeskThings");
        desk.Box(Leather, V(0, 0.0006f, 0.27f), V(0.78f, 0.0032f, 0.4f), 0.0014f);
        desk.Box(Oak, V(0.5f, 0.012f, -0.27f), V(0.27f, 0.024f, 0.35f), 0.005f, V(0, 90, 0));
        for (var i = 0; i < 5; i++)
        {
            desk.Box(Paper, V(0.5f, 0.026f + i * 0.0014f, -0.27f), V(0.297f, 0.0009f, 0.21f), 0.0003f, V(0, i * 3 - 6, 0));
        }
        PhotoFrame(desk, V(-0.22f, 0, -0.36f), 196f, Brass, Sage);
        PhotoFrame(desk, V(-0.05f, 0, -0.4f), 178f, Brass, Blue);
        // A pen in its stand.
        desk.Box(Marble, V(0.2f, 0.012f, -0.36f), V(0.16f, 0.024f, 0.07f), 0.005f);
        desk.Rod(Brass, V(0.2f, 0.02f, -0.36f), V(0.26f, 0.145f, -0.39f), 0.0048f, 14);
        Place(desk, "Boss Desk Things", V(33.2f, 0.77f, 17.6f)).transform.SetParent(GameObject.Find("Boss Office").transform, true);

        // The display wall: books between the vases, a small prize, a box.
        var shelf = new Piece("BossShelfThings");
        Books(shelf, V(27.36f, 0.916f, 18.56f), 270f, 3, 8);
        Books(shelf, V(27.36f, 0.916f, 19.98f), 270f, 1, 7);
        shelf.Box(Marble, V(27.36f, 0.936f, 20.55f), V(0.09f, 0.04f, 0.09f), 0.004f);
        shelf.AddScaled(Shapes.Ball(0.05f, 24), Brass, V(27.36f, 1.05f, 20.55f), V(0.7f, 2f, 0.7f));
        shelf.Box(Leather, V(27.36f, 0.95f, 17.98f), V(0.16f, 0.07f, 0.2f), 0.006f);
        Place(shelf, "Boss Shelf Things", Vector3.zero);

        var low = new Piece("BossLoungeThings");
        // Below the wall screen: a sound bar and a small tray.
        low.Box(Charcoal, V(27.42f, 0.755f, 15f), V(0.085f, 0.06f, 0.95f), 0.02f);
        low.Box(Oak, V(27.36f, 0.732f, 16f), V(0.22f, 0.014f, 0.32f), 0.005f);
        Carafe(low, V(27.33f, 0.739f, 16.07f));
        Tumbler(low, V(27.4f, 0.739f, 15.94f));
        Tumbler(low, V(27.31f, 0.739f, 15.9f));
        Books(low, V(27.34f, 0.7225f, 14.12f), 270f, 2, 6);
        // On the round table: two large books and coasters.
        low.Box(White, V(29.4f, 0.39f, 14.78f), V(0.24f, 0.028f, 0.31f), 0.003f, V(0, 14, 0));
        low.Box(Sand, V(29.4f, 0.416f, 14.78f), V(0.2f, 0.024f, 0.27f), 0.003f, V(0, 5, 0));
        low.Add(Shapes.Cylinder(0.05f, 0.005f, 32), Leather, V(28.88f, 0.378f, 14.86f));
        low.Add(Shapes.Cylinder(0.05f, 0.005f, 32), Leather, V(28.93f, 0.378f, 15.28f));
        Place(low, "Boss Lounge Things", Vector3.zero);
    }

    static void Meeting()
    {
        const float Top = 0.75f;
        var table = new Piece("MeetingThings");
        // Paper and a pen for everybody, beside the laptops.
        for (var i = 0; i < 6; i++)
        {
            var x = 6f + (i - 2.5f) * 1.12f;
            NotePad(table, V(x + 0.32f, Top, 4.0f), 4f + i * 2f, White);
            NotePad(table, V(x - 0.32f, Top, 5.0f), 184f - i * 2f, White);
            table.Add(Shapes.Cylinder(0.045f, 0.004f, 32), Leather, V(x - 0.3f, Top + 0.002f, 4.12f));
            table.Add(Shapes.Cylinder(0.045f, 0.004f, 32), Leather, V(x + 0.3f, Top + 0.002f, 4.88f));
            Tumbler(table, V(x - 0.3f, Top + 0.004f, 4.12f));
            Tumbler(table, V(x + 0.3f, Top + 0.004f, 4.88f));
        }
        foreach (var x in new[] { 4.75f, 7.25f })
        {
            table.Box(Oak, V(x, Top + 0.008f, 4.5f), V(0.3f, 0.012f, 0.17f), 0.005f);
            Carafe(table, V(x - 0.06f, Top + 0.014f, 4.5f));
            Carafe(table, V(x + 0.07f, Top + 0.014f, 4.5f));
        }
        // Sockets in the table.
        foreach (var x in new[] { 3.3f, 5.35f, 6.65f, 8.7f })
        {
            table.Box(Aluminium, V(x, Top + 0.0035f, 4.5f), V(0.2f, 0.005f, 0.09f), 0.002f);
            for (var i = 0; i < 3; i++)
            {
                table.Box(Charcoal, V(x - 0.055f + i * 0.055f, Top + 0.0062f, 4.5f), V(0.034f, 0.0012f, 0.04f), 0.0005f);
            }
        }
        Place(table, "Meeting Things", Vector3.zero);
        Ready("ConferencePhone", V(4.3f, Top, 4.5f), 15f);
        Ready("ConferencePhone", V(7.7f, Top, 4.5f), 40f);

        // Below the screen: a camera bar, markers, a remote.
        var side = new Piece("MeetingSideThings");
        side.Box(Charcoal, V(11.6f, 0.76f, 4.5f), V(0.075f, 0.065f, 0.72f), 0.024f);
        side.Add(Shapes.Cylinder(0.02f, 0.012f, 28), Black, V(11.56f, 0.762f, 4.5f), V(0, 0, 90));
        side.Box(Oak, V(11.64f, 0.73f, 3.72f), V(0.12f, 0.012f, 0.24f), 0.004f);
        var inks = new[] { Blue, Red, Green, Charcoal };
        for (var i = 0; i < inks.Length; i++)
        {
            side.Rod(White, V(11.61f + i * 0.02f, 0.744f, 3.65f), V(11.61f + i * 0.02f, 0.744f, 3.75f), 0.0075f, 14);
            side.Rod(inks[i], V(11.61f + i * 0.02f, 0.744f, 3.75f), V(11.61f + i * 0.02f, 0.744f, 3.785f), 0.0078f, 14);
        }
        side.Box(Charcoal, V(11.62f, 0.732f, 5.2f), V(0.045f, 0.016f, 0.15f), 0.006f, V(0, 12, 0));
        Books(side, V(11.66f, 0.7225f, 5.6f), 90f, 5, 5);
        Place(side, "Meeting Side Things", Vector3.zero);
    }

    static void Kitchen()
    {
        const float Counter = 0.92f, Island = 0.93f;
        // The counter runs along the east wall: small x is the front. The sink is at z 5.25.
        var counter = new Piece("KitchenThings");
        // Behind the tap: soap, a sponge, a folded cloth over the edge.
        counter.Add(Shapes.Lathe(28, new Vector2(0, 0), new Vector2(0.032f, 0), new Vector2(0.034f, 0.01f), new Vector2(0.034f, 0.13f), new Vector2(0.012f, 0.15f), new Vector2(0.012f, 0.165f), new Vector2(0, 0.165f)), Sage, V(17.77f, Counter, 5.05f));
        counter.Rod(Chrome, V(17.77f, Counter + 0.165f, 5.05f), V(17.77f, Counter + 0.195f, 5.05f), 0.005f);
        counter.Rod(Chrome, V(17.78f, Counter + 0.195f, 5.05f), V(17.72f, Counter + 0.19f, 5.05f), 0.005f);
        counter.Box(Amber, V(17.78f, Counter + 0.014f, 5.45f), V(0.06f, 0.028f, 0.09f), 0.008f, V(0, 12, 0));
        counter.Box(Linen, V(17.255f, 0.79f, 5.62f), V(0.012f, 0.26f, 0.2f), 0.004f);
        counter.Box(Linen, V(17.3f, 0.924f, 5.62f), V(0.1f, 0.008f, 0.2f), 0.003f);
        // Boards against the wall, and tins for tea, sugar and beans.
        counter.Add(Shapes.Box(V(0.018f, 0.36f, 0.24f), 0.006f, 3), Oak, V(17.83f, Counter + 0.178f, 4.98f), V(0, 0, -9));
        var tins = new[] { (4.72f, 0.17f, White), (4.86f, 0.14f, Sand), (3.82f, 0.18f, Charcoal), (3.0f, 0.15f, White), (3.12f, 0.12f, Sage) };
        foreach (var (z, high, color) in tins)
        {
            counter.Add(Shapes.Cylinder(0.052f, high, 32), color, V(17.8f, Counter + high * 0.5f, z));
            counter.Add(Shapes.Cylinder(0.054f, 0.018f, 32), Oak, V(17.8f, Counter + high + 0.009f, z));
        }
        // Paper towels at the end.
        counter.Add(Shapes.Cylinder(0.07f, 0.012f, 32), Steel, V(17.74f, Counter + 0.006f, 5.86f));
        counter.Rod(Steel, V(17.74f, Counter, 5.86f), V(17.74f, Counter + 0.31f, 5.86f), 0.006f);
        counter.Add(Shapes.Cylinder(0.056f, 0.24f, 36), Paper, V(17.74f, Counter + 0.133f, 5.86f));
        // Sockets on the wall.
        Place(counter, "Kitchen Things", Vector3.zero);
        Ready("Outlet", V(17.985f, 1.2f, 3.75f), 90f);
        Ready("Outlet", V(17.985f, 1.2f, 4.6f), 90f);

        // The island: plates, cloths, cutlery, a jar of biscuits.
        var island = new Piece("IslandThings");
        for (var i = 0; i < 6; i++)
        {
            island.Add(Shapes.Lathe(40, new Vector2(0, 0), new Vector2(0.06f, 0), new Vector2(0.105f, 0.012f), new Vector2(0.103f, 0.014f), new Vector2(0.058f, 0.004f), new Vector2(0, 0.004f)), Ceramic, V(15.18f, Island + i * 0.007f, 5.72f));
        }
        island.Add(Shapes.Lathe(32, new Vector2(0, 0), new Vector2(0.045f, 0), new Vector2(0.047f, 0.11f), new Vector2(0.044f, 0.11f), new Vector2(0.042f, 0.006f), new Vector2(0, 0.006f)), Oak, V(15.2f, Island, 5.46f));
        for (var i = 0; i < 7; i++)
        {
            var turn = i * 51f * Mathf.Deg2Rad;
            island.Rod(Steel, V(15.2f + Mathf.Cos(turn) * 0.014f, Island + 0.01f, 5.46f + Mathf.Sin(turn) * 0.014f),
                V(15.2f + Mathf.Cos(turn) * 0.036f, Island + 0.185f, 5.46f + Mathf.Sin(turn) * 0.036f), 0.0035f, 8);
        }
        Place(island, "Island Things", Vector3.zero);
        Biscuits(V(15.12f, Island, 4.0f));

        // Napkins, salt and pepper on the small tables.
        var small = new Piece("CafeThings");
        small.Box(Oak, V(0.08f, 0.756f, 0.05f), V(0.13f, 0.012f, 0.07f), 0.004f);
        small.Box(Oak, V(0.08f, 0.79f, 0.081f), V(0.13f, 0.07f, 0.008f), 0.003f);
        small.Box(Oak, V(0.08f, 0.79f, 0.019f), V(0.13f, 0.07f, 0.008f), 0.003f);
        small.Box(Paper, V(0.08f, 0.8f, 0.05f), V(0.115f, 0.082f, 0.046f), 0.002f);
        small.Add(Shapes.Cylinder(0.018f, 0.06f, 24, 0.014f), White, V(-0.06f, 0.78f, 0.06f));
        small.Add(Shapes.Cylinder(0.018f, 0.06f, 24, 0.014f), Charcoal, V(-0.06f, 0.78f, 0.015f));
        var set = small.Save(false, false);
        Stand(set, "Cafe Things", V(13.5f, 0, 1.5f), 25f);
        Stand(set, "Cafe Things", V(15.9f, 0, 1.5f), 70f);

        // Sorted rubbish by the wall next to the door.
        Ready("RecyclingBins", V(12.3f, 0, 3.3f), 270f);
    }

    static void Bathroom()
    {
        const float Top = 0.86f;
        // Between the basins, at the wall: rolled towels, scent, a candle.
        var sinks = new Piece("BathroomThings");
        foreach (var z in new[] { 4.65f, 6.15f })
        {
            sinks.Box(Oak, V(23.72f, Top + 0.008f, z), V(0.17f, 0.016f, 0.3f), 0.005f);
            for (var i = 0; i < 3; i++)
            {
                sinks.Rod(Linen, V(23.65f, Top + 0.046f, z - 0.075f + i * 0.066f), V(23.79f, Top + 0.046f, z - 0.075f + i * 0.066f), 0.031f, 24);
            }
            for (var i = 0; i < 2; i++)
            {
                sinks.Rod(Linen, V(23.65f, Top + 0.1f, z - 0.042f + i * 0.066f), V(23.79f, Top + 0.1f, z - 0.042f + i * 0.066f), 0.031f, 24);
            }
        }
        sinks.Add(Shapes.Lathe(32, new Vector2(0, 0), new Vector2(0.036f, 0), new Vector2(0.038f, 0.05f), new Vector2(0.014f, 0.075f), new Vector2(0.014f, 0.095f), new Vector2(0, 0.095f)), Amber, V(23.76f, Top, 4.36f));
        for (var i = 0; i < 5; i++)
        {
            var turn = i * 72f * Mathf.Deg2Rad;
            sinks.Rod(Oak, V(23.76f, Top + 0.06f, 4.36f), V(23.76f + Mathf.Cos(turn) * 0.035f, Top + 0.24f, 4.36f + Mathf.Sin(turn) * 0.035f), 0.0016f, 6);
        }
        sinks.Add(Shapes.Cylinder(0.036f, 0.07f, 32), White, V(23.76f, Top + 0.035f, 6.42f));
        sinks.Add(Shapes.Cylinder(0.03f, 0.002f, 28), Linen, V(23.76f, Top + 0.0712f, 6.42f));
        Place(sinks, "Bathroom Things", Vector3.zero, 0f, false, true);

        // Hooks beside the tall mirror.
        var hooks = new Piece("BathroomHooks");
        hooks.Box(Oak, V(0, 0, 0), V(0.7f, 0.07f, 0.018f), 0.004f);
        for (var i = 0; i < 4; i++)
        {
            hooks.Rod(Brass, V(-0.255f + i * 0.17f, 0, -0.005f), V(-0.255f + i * 0.17f, 0.004f, -0.055f), 0.0055f, 14);
            hooks.Add(Shapes.Ball(0.011f, 16), Brass, V(-0.255f + i * 0.17f, 0.005f, -0.058f));
        }
        Place(hooks, "Hooks", V(18.115f, 1.65f, 6.75f), 270f);
    }

    static void Storage()
    {
        // Paper and ring binders on the sideboard. Shelves beyond the printer.
        Ready("PaperReams", V(26.68f, 0.7225f, 2.75f), 90f);
        Ready("Papers", V(26.68f, 0.7225f, 3.4f), 82f);
        Ready("Binders", V(26.68f, 0.7225f, 4.25f), 90f);
        Ready("Shelves", V(26.82f, 0, 7.6f), 90f);
        Ready("Binders", V(26.8f, 0.96f, 7.6f), 90f);
        Ready("PaperReams", V(26.8f, 0.518f, 7.42f), 90f);
        Ready("PaperReams", V(26.8f, 0.518f, 7.78f), 90f);

        var boxes = new Piece("StorageBoxes");
        foreach (var (high, z, wide, color) in new[] { (1.408f, 7.42f, 0.36f, Linen), (1.408f, 7.81f, 0.34f, Sage), (1.853f, 7.45f, 0.4f, White), (0.073f, 7.6f, 0.74f, LightGrey) })
        {
            boxes.Box(color, V(26.8f, high + 0.13f, z), V(0.27f, 0.25f, wide), 0.008f);
            boxes.Box(color, V(26.8f, high + 0.262f, z), V(0.282f, 0.028f, wide + 0.012f), 0.006f);
            boxes.Box(Paper, V(26.664f, high + 0.15f, z), V(0.002f, 0.05f, 0.11f), 0.0005f);
        }
        Place(boxes, "Storage Boxes", Vector3.zero);
    }

    static void Reception()
    {
        const float Ledge = 1.1f, Desk = 0.745f;
        // Visitors stand east of the desk. A tablet to sign in, sweets, leaflets, a bell.
        var ledge = new Piece("ReceptionThings");
        ledge.Box(Aluminium, V(30.47f, Ledge + 0.004f, 4.9f), V(0.1f, 0.008f, 0.14f), 0.003f);
        ledge.Box(Aluminium, V(30.46f, Ledge + 0.06f, 4.9f), V(0.012f, 0.12f, 0.04f), 0.003f, V(0, 0, 22));
        ledge.Box(White, V(30.475f, Ledge + 0.115f, 4.9f), V(0.009f, 0.17f, 0.24f), 0.004f, V(0, 0, 28));
        ledge.Box(ScreenOff, V(30.4795f, Ledge + 0.1174f, 4.9f), V(0.002f, 0.155f, 0.225f), 0.0008f, V(0, 0, 28));
        ledge.Add(Shapes.Lathe(40, new Vector2(0, 0), new Vector2(0.05f, 0), new Vector2(0.09f, 0.05f), new Vector2(0.087f, 0.052f), new Vector2(0.047f, 0.006f), new Vector2(0, 0.006f)), Glass, V(30.45f, Ledge, 5.45f));
        var sweets = new[] { Red, Amber, Green, Blue, White };
        for (var i = 0; i < 16; i++)
        {
            var turn = i * 137.5f * Mathf.Deg2Rad;
            var far = 0.013f * Mathf.Sqrt(i % 8 * 2f);
            ledge.AddScaled(Shapes.Ball(0.0115f, 12), sweets[i % 5], V(30.45f + Mathf.Cos(turn) * far, Ledge + 0.018f + i / 8 * 0.016f, 5.45f + Mathf.Sin(turn) * far), V(1.2f, 0.75f, 1f));
        }
        ledge.Add(Shapes.Lathe(32, new Vector2(0, 0), new Vector2(0.04f, 0), new Vector2(0.042f, 0.008f), new Vector2(0.034f, 0.032f), new Vector2(0.006f, 0.042f), new Vector2(0.006f, 0.05f), new Vector2(0, 0.05f)), Brass, V(30.45f, Ledge, 3.95f));
        ledge.Box(White, V(30.44f, Ledge + 0.006f, 6.02f), V(0.14f, 0.012f, 0.24f), 0.003f);
        for (var i = 0; i < 4; i++)
        {
            ledge.Box(i % 2 == 0 ? Paper : Sage, V(30.4f + i * 0.02f, Ledge + 0.1f, 6.02f), V(0.004f, 0.19f, 0.105f), 0.001f, V(0, 0, 14));
        }
        // Vicky's side.
        ledge.Box(Sand, V(29.965f, Desk + 0.0004f, 3.42f), V(0.27f, 0.0022f, 0.84f), 0.001f);
        PenCup(ledge, V(30.12f, Desk, 4.08f), White);
        NotePad(ledge, V(29.93f, Desk, 4.1f), 84f, Sage);
        Books(ledge, V(30.2f, Desk, 5.3f), 90f, 2, 7);
        ledge.Box(Oak, V(30.08f, Desk + 0.02f, 5.75f), V(0.3f, 0.04f, 0.24f), 0.005f);
        for (var i = 0; i < 4; i++)
        {
            ledge.Box(Paper, V(30.08f, Desk + 0.042f + i * 0.0012f, 5.75f), V(0.27f, 0.0009f, 0.2f), 0.0003f, V(0, i * 3 - 5, 0));
        }
        Place(ledge, "Reception Things", Vector3.zero);

        // Magazines on the visitors' table.
        var table = new Piece("LoungeThings");
        for (var i = 0; i < 3; i++)
        {
            table.Box(new[] { Sage, White, Sand }[i], V(33.92f + i * 0.045f, 0.3785f + i * 0.005f, 2.28f - i * 0.02f), V(0.21f, 0.005f, 0.28f), 0.001f, V(0, 18 + i * 13, 0));
        }
        table.Add(Shapes.Cylinder(0.05f, 0.005f, 32), Oak, V(33.45f, 0.378f, 2.5f));
        Place(table, "Lounge Things", Vector3.zero);

        // Umbrellas by the lift.
        var stand = new Piece("UmbrellaStand");
        stand.Add(Shapes.Lathe(40, new Vector2(0, 0), new Vector2(0.12f, 0), new Vector2(0.12f, 0.48f), new Vector2(0.112f, 0.48f), new Vector2(0.112f, 0.01f), new Vector2(0, 0.01f)), White, Vector3.zero);
        foreach (var (x, z, color) in new[] { (0.05f, 0.03f, Charcoal), (-0.045f, 0.04f, Sage), (0.01f, -0.055f, Blue) })
        {
            stand.Add(Shapes.Cylinder(0.012f, 0.6f, 16, 0.034f), color, V(x * 0.8f, 0.33f, z * 0.8f), V(z * 60, 0, -x * 60));
            stand.Rod(Oak, V(x * 1.05f, 0.62f, z * 1.05f), V(x * 1.35f, 0.82f, z * 1.35f), 0.011f, 14);
        }
        Place(stand, "Umbrella Stand", V(37.1f, 0, 2.95f), 0f, true);
    }

    static void Corridor()
    {
        // A tablet beside every door: a green line when the room can be used.
        var panel = new Piece("RoomPanel");
        panel.Box(Charcoal, V(0, 0, 0), V(0.21f, 0.145f, 0.014f), 0.006f);
        panel.Box(ScreenOff, V(0, 0, -0.0075f), V(0.196f, 0.131f, 0.001f), 0.0004f);
        panel.Box(Green, V(0, -0.052f, -0.0083f), V(0.17f, 0.007f, 0.001f), 0.0004f);
        for (var i = 0; i < 3; i++)
        {
            panel.Box(i == 0 ? White : MidGrey, V(-0.085f + (0.05f - i * 0.012f), 0.038f - i * 0.026f, -0.0083f), V(0.1f - i * 0.024f, i == 0 ? 0.012f : 0.007f, 0.001f), 0.0004f);
        }
        var tablet = panel.Save(false, false);
        foreach (var (x, z, yaw) in new[] { (10.1f, 11.985f, 0f), (16.95f, 11.985f, 0f), (31f, 11.985f, 0f), (10.3f, 9.015f, 180f) })
        {
            Stand(tablet, "Room Panel", V(x, 1.36f, z), yaw);
        }

        var dial = new Piece("Thermostat");
        dial.Add(Shapes.Cylinder(0.042f, 0.022f, 40), White, Vector3.zero, V(90, 0, 0));
        dial.Add(Shapes.Cylinder(0.031f, 0.024f, 40), Charcoal, Vector3.zero, V(90, 0, 0));
        dial.Box(Amber, V(0, 0.018f, -0.0125f), V(0.003f, 0.012f, 0.001f), 0.0004f);
        var thermostat = dial.Save(false, false);
        foreach (var (x, z, yaw) in new[] { (18.5f, 9.075f, 180f), (24.85f, 9.075f, 180f) })
        {
            Stand(thermostat, "Thermostat", V(x, 1.42f, z), yaw);
        }
        foreach (var x in new[] { 13.3f, 19.6f, 23.9f, 26.3f })
        {
            Ready("Outlet", V(x, 0.32f, 9.078f), 180f);
        }
    }

    static void Studios()
    {
        foreach (var isA in new[] { true, false })
        {
            float X(float x) => isA ? x : 27f - x;
            var side = isA ? "A" : "B";
            // Beside the vase: books and a box of games for the break.
            var low = new Piece("StudioThings" + side);
            Books(low, V(X(13.2f), 0.7225f, isA ? 16.05f : 15.75f), isA ? 90f : 270f, isA ? 0 : 3, 8);
            low.Box(isA ? Sage : Sand, V(X(13.18f), 0.76f, 15.3f), V(0.22f, 0.07f, 0.3f), 0.006f);
            low.Box(White, V(X(13.18f), 0.801f, 15.3f), V(0.226f, 0.012f, 0.306f), 0.004f);
            // On the lounge table: magazines and a coaster. Over the sofa's arm: a blanket.
            low.Box(White, V(X(11.48f), 0.3785f, 18.95f), V(0.21f, 0.006f, 0.28f), 0.001f, V(0, 24, 0));
            low.Box(Sage, V(X(11.5f), 0.3845f, 18.93f), V(0.21f, 0.005f, 0.28f), 0.001f, V(0, 9, 0));
            low.Add(Shapes.Cylinder(0.05f, 0.005f, 32), Oak, V(X(11.02f), 0.378f, 18.98f));
            Place(low, $"Studio {side} Things", Vector3.zero);
            // Sockets along the wall, and rubbish sorted into three.
            foreach (var z in new[] { 14.1f, 17.3f, 19.7f })
            {
                Ready("Outlet", V(X(13.39f), 0.32f, z), isA ? 90f : 270f);
            }
            Ready("RecyclingBins", V(X(13.16f), 0, 13.75f), isA ? 90f : 270f);
        }
    }
}
