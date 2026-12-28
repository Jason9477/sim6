using System.Linq;
using UnityEditor;
using UnityEngine;

// Roller blinds for the boss's office and the meeting room: one group for the windows and
// one for the glass to the corridor, each with its own wall switch.
public static class BlindsBuilder
{
    const float Case = 0.09f;                       // height and depth of the box at the ceiling
    const float Top = Building.Height - 0.06f;      // where the cloth starts, inside the box
    const float Up = 0.047f;                        // length of the cloth: the bar sits right under the box
    const float Down = Top - 0.045f;                // and the bar ends 3 cm above the floor
    const float Gap = 0.02f;                        // between two sheets

    public static void Build(Transform office)
    {
        var blinds = new GameObject("Blinds").transform;
        blinds.SetParent(office, false);
        new Piece("BlindSwitch")
            .Box(Mats.White, Vector3.zero, new Vector3(0.086f, 0.086f, 0.01f), 0.003f)
            .Box(Mats.White, new Vector3(0, 0.0145f, -0.007f), new Vector3(0.04f, 0.026f, 0.006f), 0.002f, new Vector3(4, 0, 0))
            .Box(Mats.White, new Vector3(0, -0.0145f, -0.007f), new Vector3(0.04f, 0.026f, 0.006f), 0.002f, new Vector3(-4, 0, 0))
            .Save(false, false);

        // A faint glow stands in for the daylight behind the cloth.
        var sunny = Mats.Glow("BlindCloth", new Color(0.95f, 0.94f, 0.91f), 0.2f);
        sunny.SetFloat("_Smoothness", 0.03f);
        AssetDatabase.SaveAssetIfDirty(sunny);

        // The sheets end where the window posts are, and leave the glass doors free.
        Switch(blinds, "Window Blinds", new Vector3(27.101f, 1.15f, 17.17f), 270f,
            Row(blinds, "BossNorth", sunny, true, 20.945f, 27.1f, 28.5f, 31.5f, 34.5f, 37.39f),
            Row(blinds, "BossEast", sunny, false, 37.445f, 12.02f, 15f, 18f, 20.99f));
        Switch(blinds, "Corridor Blinds", new Vector3(27.101f, 1.15f, 17.33f), 270f,
            Row(blinds, "BossDoorLeft", Mats.Linen, true, 12.07f, 27.1f, 28.5f, 31.45f),
            Row(blinds, "BossDoorRight", Mats.Linen, true, 12.07f, 32.5f, 34.5f, 37.39f));
        Switch(blinds, "Window Blinds", new Vector3(11.899f, 1.15f, 8.17f), 90f,
            Row(blinds, "MeetingSouth", sunny, true, 0.055f, 0.11f, 3f, 6f, 9f, 11.9f),
            Row(blinds, "MeetingWest", sunny, false, 0.055f, 0.01f, 3f, 6f, 8.97f));
        Switch(blinds, "Corridor Blinds", new Vector3(11.899f, 1.15f, 8.33f), 90f,
            Row(blinds, "MeetingDoorLeft", Mats.Linen, true, 8.93f, 0.11f, 3f, 6f, 8.95f),
            Row(blinds, "MeetingDoorRight", Mats.Linen, true, 8.93f, 9.99f, 11.9f));
    }

    static void Switch(Transform parent, string title, Vector3 at, float yaw, params (Transform cloth, Transform bar)[] rows)
    {
        var item = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"{Piece.PrefabFolder}/BlindSwitch.prefab"), parent);
        item.transform.SetPositionAndRotation(at, Quaternion.Euler(0, yaw, 0));
        item.AddComponent<BoxCollider>().size = new Vector3(0.15f, 0.16f, 0.05f);
        Wire.Set(item.AddComponent<Blinds>(), ("title", title), ("cloths", rows.Select(r => r.cloth).ToArray()), ("bars", rows.Select(r => r.bar).ToArray()),
            ("shortest", Up), ("longest", Down), ("click", Life.Sound(item, "Click", 0.6f, 5f)));
    }

    // Blinds side by side in one line. They always move together, so all the cloth is one
    // piece and all the bars are another. cuts: where one sheet ends and the next begins.
    static (Transform cloth, Transform bar) Row(Transform parent, string name, Material material, bool alongX, float line, params float[] cuts)
    {
        var box = new Piece($"Blinds{name}Box");
        var cloth = new Piece($"Blinds{name}Cloth");
        var bar = new Piece($"Blinds{name}Bar");
        var last = cuts[cuts.Length - 1];
        box.Box(Mats.White, Turned(alongX, (cuts[0] + last) / 2, Building.Height - Case / 2, line), Turned(alongX, last - cuts[0], Case, Case), 0.006f);
        for (var i = 0; i < cuts.Length - 1; i++)
        {
            var middle = (cuts[i] + cuts[i + 1]) / 2;
            var width = cuts[i + 1] - cuts[i] - Gap;
            cloth.Box(material, Turned(alongX, middle, -0.5f, line), Turned(alongX, width, 1f, 0.002f), 0f);
            bar.Box(Mats.Aluminium, Turned(alongX, middle, 0f, line), Turned(alongX, width, 0.03f, 0.018f), 0.005f);
        }
        PrefabUtility.InstantiatePrefab(box.Save(false, false), parent);
        // The cloth is solid, so nobody is seen or called through a closed blind.
        var sheet = Moving(cloth.Save(), parent, Top);
        sheet.localScale = new Vector3(1f, Up, 1f);
        return (sheet, Moving(bar.Save(false, false), parent, Top - Up));
    }

    static Transform Moving(GameObject prefab, Transform parent, float y)
    {
        var item = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        GameObjectUtility.SetStaticEditorFlags(item, 0);
        item.transform.localPosition = new Vector3(0, y, 0);
        return item.transform;
    }

    static Vector3 Turned(bool alongX, float along, float y, float across) => alongX ? new Vector3(along, y, across) : new Vector3(across, y, along);
}
