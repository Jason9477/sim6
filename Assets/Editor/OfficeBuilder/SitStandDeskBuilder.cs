using System.Linq;
using UnityEditor;
using UnityEngine;

// The boss's desk on two lifting columns. It takes the place of the fixed desk, and
// whatever stands on that one moves over to the new top.
public static class SitStandDeskBuilder
{
    const float OldTop = 0.77f;
    const float Low = 0.74f;

    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    // Returns the moving top. Its origin is the middle of the surface.
    public static Transform Build(Transform office)
    {
        Pieces();
        Motor();
        var old = Life.Find(office, "BossDesk");
        var room = old.parent;
        var desk = new GameObject("Sit-Stand Desk").transform;
        desk.SetParent(room, false);
        desk.SetPositionAndRotation(old.position, old.rotation);
        Object.DestroyImmediate(old.gameObject);

        PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"{Piece.PrefabFolder}/SitStandBase.prefab"), desk);
        var top = new GameObject("Top").transform;
        top.SetParent(desk, false);
        top.localPosition = V(0, Low, 0);
        Put("SitStandTop", top, Vector3.zero);

        var cup = Life.Find(office, "Cup Places").Find("Boss Desk");
        cup.Find("Stand").SetParent(desk, true);     // where people stand stays on the floor
        foreach (var item in room.Cast<Transform>().Append(cup).Where(t => IsOn(desk, t)).ToArray())
        {
            item.SetParent(top, true);
            item.position += Vector3.up * (Low - OldTop);
            foreach (var part in item.GetComponentsInChildren<Transform>(true))
            {
                GameObjectUtility.SetStaticEditorFlags(part.gameObject, 0);
            }
        }

        var control = Put("SitStandControl", top, V(-0.6f, -0.012f, -0.543f));
        Trigger(control, V(0, 0, -0.01f), V(0.2f, 0.08f, 0.1f));
        var motor = Life.Sound(control, "DeskMotor", 0.25f, 6f);
        motor.loop = true;
        Wire.Set(control.AddComponent<SitStandDesk>(), ("title", "Desk"), ("top", top), ("motor", motor));
        return top;
    }

    static bool IsOn(Transform desk, Transform item)
    {
        var at = desk.InverseTransformPoint(item.position);
        return Mathf.Abs(at.x) < 1.3f && Mathf.Abs(at.z) < 0.53f && Mathf.Abs(at.y - OldTop) < 0.02f;
    }

    // Loads a piece that moves with the desk, so it cannot be static.
    public static GameObject Put(string piece, Transform parent, Vector3 at, float yaw = 0f)
    {
        var item = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"{Piece.PrefabFolder}/{piece}.prefab"), parent);
        item.transform.SetLocalPositionAndRotation(at, Quaternion.Euler(0, yaw, 0));
        GameObjectUtility.SetStaticEditorFlags(item, 0);
        return item;
    }

    // Only the F ray finds these. A solid box would get between the boss and a visitor.
    public static void Trigger(GameObject on, Vector3 center, Vector3 size)
    {
        var box = on.AddComponent<BoxCollider>();
        box.center = center;
        box.size = size;
        box.isTrigger = true;
    }

    static void Pieces()
    {
        // Feet, outer columns and drawers stay on the floor.
        var stand = new Piece("SitStandBase");
        foreach (var x in new[] { -1.12f, 1.12f })
        {
            stand.Box(Mats.Aluminium, V(x, 0.015f, 0), V(0.07f, 0.03f, 0.8f), 0.008f);
            stand.Box(Mats.Aluminium, V(x, 0.335f, 0), V(0.085f, 0.61f, 0.065f), 0.006f);
        }
        stand.Box(Mats.Oak, V(0.8f, 0.32f, -0.06f), V(0.42f, 0.6f, 0.74f), 0.005f);
        stand.Box(Mats.Charcoal, V(0.8f, 0.01f, -0.06f), V(0.36f, 0.02f, 0.66f), 0.002f);
        for (var i = 0; i < 3; i++)
        {
            stand.Box(Mats.White, V(0.8f, 0.12f + i * 0.2f, -0.437f), V(0.4f, 0.192f, 0.018f), 0.004f);
        }
        stand.Save(true, false);

        // The inner columns are long enough to stay inside the outer ones at 1.1 m.
        var top = new Piece("SitStandTop");
        top.Add(Shapes.Box(V(2.6f, 0.03f, 1.05f), 0.01f, 3), Mats.White, V(0, -0.015f, 0));
        top.Box(Mats.Oak, V(0, -0.036f, 0), V(2.56f, 0.012f, 1.01f), 0.002f);
        top.Box(Mats.Oak, V(0, -0.22f, 0.42f), V(2.3f, 0.356f, 0.02f), 0.004f);
        top.Box(Mats.Aluminium, V(0, -0.058f, 0), V(2.2f, 0.034f, 0.06f), 0.004f);
        foreach (var x in new[] { -1.12f, 1.12f })
        {
            top.Box(Mats.Aluminium, V(x, -0.342f, 0), V(0.07f, 0.6f, 0.05f), 0.005f);
        }
        top.Save();

        // A slim tab with an arrow up and an arrow down.
        var control = new Piece("SitStandControl");
        control.Box(Mats.Aluminium, Vector3.zero, V(0.13f, 0.012f, 0.044f), 0.004f);
        foreach (var side in new[] { -1f, 1f })
        {
            control.Box(Mats.Charcoal, V(-0.03f + side * 0.0045f, 0.0062f, -0.008f), V(0.014f, 0.0012f, 0.0026f), 0.0004f, V(0, side * 40f, 0));
            control.Box(Mats.Charcoal, V(0.03f + side * 0.0045f, 0.0062f, -0.008f), V(0.014f, 0.0012f, 0.0026f), 0.0004f, V(0, side * -40f, 0));
        }
        control.Save(false, false);
    }

    // A soft electric hum. Whole numbers of waves in two seconds, so the loop has no click.
    static void Motor()
    {
        const int blend = Sounds.Rate / 2;
        var random = new System.Random(21);
        var raw = new float[Sounds.Rate * 2 + blend];
        var soft = 0f;
        for (var i = 0; i < raw.Length; i++)
        {
            soft += (((float)random.NextDouble() * 2f - 1f) - soft) * 0.06f;
            raw[i] = soft;
        }
        var sound = new float[Sounds.Rate * 2];
        for (var i = 0; i < sound.Length; i++)
        {
            var mix = i < blend ? i / (float)blend : 1f;
            var air = raw[i] * mix + (i < blend ? raw[i + sound.Length] * (1f - mix) : 0f);
            var turn = i / (float)Sounds.Rate * Mathf.PI * 2f;
            sound[i] = air * 1.2f + 0.3f * Mathf.Sin(turn * 95f) + 0.16f * Mathf.Sin(turn * 190f) + 0.04f * Mathf.Sin(turn * 570f);
        }
        Sounds.Save("DeskMotor", sound);
    }
}
