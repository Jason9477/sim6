using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;

// Puts the pages and the meeting slides on the wall screen of the meeting room, in place of the status board.
// Everything is made here, once. Nothing is created while playing.
public static class MeetingScreenBuilder
{
    const float BarLength = 1.7f;

    public static void Build(Transform screen, OfficeFloor floor)
    {
        var card = screen.GetComponentsInChildren<MeshRenderer>().First(r => r.name.EndsWith("Card"));
        GameObjectUtility.SetStaticEditorFlags(card.gameObject, 0);
        card.sharedMaterial = Mats.Glow("DashboardBack", new Color(0.018f, 0.032f, 0.042f), 1f);
        card.gameObject.AddComponent<BoxCollider>().size = new Vector3(1.905f, 1.072f, 0.03f);

        var bright = new Color(0.95f, 0.97f, 0.98f);
        var soft = new Color(0.72f, 0.8f, 0.84f);
        var points = new TMP_Text[4];
        for (var i = 0; i < points.Length; i++)
        {
            points[i] = Text(card.transform, "Point " + (i + 1), new Vector2(0, 0.09f - 0.11f * i), new Vector2(BarLength, 0.1f), 0.6f, bright, TextAlignmentOptions.MidlineLeft);
        }

        var bar = new GameObject("Progress").transform;
        bar.SetParent(card.transform, false);
        bar.localPosition = new Vector3(0, -0.505f, -0.003f);
        Quad(bar, "Track", new Vector3(0, 0, 0), BarLength, Mats.Lit("MeetingTrack", new Color(0.16f, 0.18f, 0.2f), 0.3f, 0f));
        var fill = Quad(bar, "Fill", new Vector3(-BarLength * 0.5f, 0, -0.0005f), 0f, Mats.Glow("MeetingProgress", new Color(0.72f, 0.9f, 1f), 1.2f));

        Wire.Set(card.gameObject.AddComponent<MeetingScreen>(), ("title", "Meeting Screen"), ("range", 2.6f), ("floor", floor),
            ("heading", Line(card.transform, "Heading", 0.42f, 0.13f, 0.7f, soft)),
            ("big", Line(card.transform, "Big", 0.05f, 0.36f, 2.2f, bright)),
            ("small", Line(card.transform, "Small", -0.17f, 0.15f, 0.8f, soft)),
            ("dots", Line(card.transform, "Dots", -0.44f, 0.1f, 0.4f, bright)),
            ("slideTitle", Text(card.transform, "Slide Title", new Vector2(0, 0.27f), new Vector2(BarLength, 0.2f), 1.25f, bright, TextAlignmentOptions.MidlineLeft)),
            ("points", points),
            ("speaker", Text(card.transform, "Speaker", new Vector2(0, -0.36f), new Vector2(BarLength, 0.1f), 0.5f, soft, TextAlignmentOptions.MidlineLeft)),
            ("agenda", Text(card.transform, "Agenda", new Vector2(-0.42f, 0.02f), new Vector2(0.84f, 0.6f), 0.5f, soft, TextAlignmentOptions.TopLeft)),
            ("steps", Text(card.transform, "Next Steps", new Vector2(0.45f, 0.02f), new Vector2(0.8f, 0.6f), 0.45f, bright, TextAlignmentOptions.TopLeft)),
            ("bar", bar.gameObject),
            ("fill", fill));
    }

    static TMP_Text Line(Transform card, string name, float y, float height, float size, Color color)
    {
        return Life.Words(card, name, new Vector3(0, y, -0.002f), new Vector2(1.7f, height), size, color, TextAlignmentOptions.MidlineLeft);
    }

    // Text that shrinks to fit its area instead of running over.
    static TMP_Text Text(Transform card, string name, Vector2 center, Vector2 area, float size, Color color, TextAlignmentOptions align)
    {
        var text = Life.Words(card, name, new Vector3(center.x, center.y, -0.002f), area, size, color, align);
        text.textWrappingMode = TextWrappingModes.Normal;
        text.enableAutoSizing = true;
        text.fontSizeMin = size * 0.5f;
        text.fontSizeMax = size;
        return text;
    }

    static Transform Quad(Transform parent, string name, Vector3 at, float width, Material material)
    {
        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = name;
        Object.DestroyImmediate(quad.GetComponent<Collider>());
        quad.transform.SetParent(parent, false);
        quad.transform.localPosition = at;
        quad.transform.localScale = new Vector3(width, 0.012f, 1f);
        var renderer = quad.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return quad.transform;
    }
}
