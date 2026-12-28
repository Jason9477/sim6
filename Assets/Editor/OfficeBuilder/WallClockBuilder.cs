using UnityEditor;
using UnityEngine;

// Round wall clocks on the solid walls of the studios, the meeting room, the reception,
// the corridor and the boss's office. Never on glass. The face points into the room.
public static class WallClockBuilder
{
    const float Height = 2.35f;
    const float Stand = 0.012f;     // the back of the clock sits just off the wall

    public static void Build(Transform root)
    {
        var face = new Piece("WallClockFace")
            .Add(Shapes.Cylinder(0.17f, 0.02f, 72), Mats.Aluminium, Vector3.zero, new Vector3(90f, 0f, 0f))
            .Add(Shapes.Cylinder(0.158f, 0.012f, 72), Mats.White, new Vector3(0f, 0f, -0.004f), new Vector3(90f, 0f, 0f))
            .Add(Shapes.Cylinder(0.008f, 0.01f, 16), Mats.Aluminium, new Vector3(0f, 0f, -0.016f), new Vector3(90f, 0f, 0f));
        for (var i = 0; i < 12; i++)
        {
            var angle = i * 30f * Mathf.Deg2Rad;
            var at = new Vector3(Mathf.Sin(angle) * 0.14f, Mathf.Cos(angle) * 0.14f, -0.0105f);
            face.Box(Mats.Charcoal, at, new Vector3(0.004f, 0.02f, 0.002f), 0f, new Vector3(0f, 0f, -i * 30f));
        }
        var parts = new[]
        {
            face.Save(false, false),
            new Piece("WallClockHour").Box(Mats.Black, new Vector3(0f, 0.045f, -0.0125f), new Vector3(0.016f, 0.09f, 0.004f), 0f).Save(false, false),
            new Piece("WallClockMinute").Box(Mats.Black, new Vector3(0f, 0.065f, -0.013f), new Vector3(0.011f, 0.13f, 0.004f), 0f).Save(false, false),
            new Piece("WallClockSecond").Box(Mats.Red, new Vector3(0f, 0.06f, -0.016f), new Vector3(0.004f, 0.16f, 0.002f), 0f).Save(false, false)
        };

        Hang(root, "Wall Clock Studio A", parts, new Vector3(13.425f, Height, 16.5f), 90f);
        Hang(root, "Wall Clock Studio B", parts, new Vector3(26.925f, Height, 16.5f), 90f);
        Hang(root, "Wall Clock Meeting Room", parts, new Vector3(11.905f, Height, 4.5f), 90f);
        Hang(root, "Wall Clock Reception", parts, new Vector3(27.095f, Height, 4.5f), 270f);
        Hang(root, "Wall Clock Boss Office", parts, new Vector3(27.095f, Height, 14.5f), 270f);
        Hang(root, "Wall Clock Corridor", parts, new Vector3(22.5f, Height, 9.075f), 180f);
    }

    // yaw turns the face: 0 faces south, 90 west, 180 north, 270 east.
    static void Hang(Transform root, string name, GameObject[] parts, Vector3 wall, float yaw)
    {
        var turn = Quaternion.Euler(0f, yaw, 0f);
        var clock = new GameObject(name).transform;
        clock.SetParent(root, false);
        clock.SetLocalPositionAndRotation(wall + turn * Vector3.back * Stand, turn);
        Put(parts[0], clock);
        var hour = Put(parts[1], clock);
        var minute = Put(parts[2], clock);
        var second = Put(parts[3], clock);
        Wire.Set(clock.gameObject.AddComponent<WallClock>(), ("hour", hour), ("minute", minute), ("second", second));
    }

    static Transform Put(GameObject part, Transform parent)
    {
        return ((GameObject)PrefabUtility.InstantiatePrefab(part, parent)).transform;
    }
}
