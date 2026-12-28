using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;

// Puts the pages on the wall screen of the meeting room, in place of the status board.
public static class MeetingScreenBuilder
{
    public static void Build(Transform screen, OfficeFloor floor)
    {
        var card = screen.GetComponentsInChildren<MeshRenderer>().First(r => r.name.EndsWith("Card"));
        GameObjectUtility.SetStaticEditorFlags(card.gameObject, 0);
        card.sharedMaterial = Mats.Glow("DashboardBack", new Color(0.018f, 0.032f, 0.042f), 1f);
        card.gameObject.AddComponent<BoxCollider>().size = new Vector3(1.905f, 1.072f, 0.03f);

        var bright = new Color(0.95f, 0.97f, 0.98f);
        var soft = new Color(0.72f, 0.8f, 0.84f);
        Wire.Set(card.gameObject.AddComponent<MeetingScreen>(), ("title", "Meeting Screen"), ("range", 2.6f), ("floor", floor),
            ("heading", Line(card.transform, "Heading", 0.42f, 0.13f, 0.7f, soft)),
            ("big", Line(card.transform, "Big", 0.05f, 0.36f, 2.2f, bright)),
            ("small", Line(card.transform, "Small", -0.17f, 0.15f, 0.8f, soft)),
            ("dots", Line(card.transform, "Dots", -0.44f, 0.1f, 0.4f, bright)));
    }

    static TMP_Text Line(Transform card, string name, float y, float height, float size, Color color)
    {
        return Life.Words(card, name, new Vector3(0, y, -0.002f), new Vector2(1.7f, height), size, color, TextAlignmentOptions.MidlineLeft);
    }
}
