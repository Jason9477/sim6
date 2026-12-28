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
        card.sharedMaterial = Mats.Glow("ScreenPage", ScreenLook.Page, 1f);
        card.gameObject.AddComponent<BoxCollider>().size = new Vector3(1.905f, 1.072f, 0.03f);

        var bright = ScreenLook.Ink;
        var soft = ScreenLook.Soft;
        var points = new TMP_Text[4];
        for (var i = 0; i < points.Length; i++)
        {
            points[i] = Text(card.transform, "Point " + (i + 1), new Vector2(0, 0.075f - 0.13f * i), new Vector2(BarLength, 0.12f), 0.82f, bright, TextAlignmentOptions.MidlineLeft);
        }

        var bar = new GameObject("Progress").transform;
        bar.SetParent(card.transform, false);
        bar.localPosition = new Vector3(0, -0.505f, -0.003f);
        Quad(bar, "Track", new Vector3(0, 0, 0), BarLength, Mats.Lit("MeetingTrack", new Color(0.72f, 0.74f, 0.77f), 0.3f, 0f));
        var fill = Quad(bar, "Fill", new Vector3(-BarLength * 0.5f, 0, -0.0005f), 0f, Mats.Glow("MeetingProgress", ScreenLook.Accent, 1f));

        Wire.Set(card.gameObject.AddComponent<MeetingScreen>(), ("title", "Meeting Screen"), ("range", 2.6f), ("floor", floor),
            ("heading", Line(card.transform, "Heading", 0.435f, 0.13f, 0.7f, soft)),
            ("big", Line(card.transform, "Big", 0.07f, 0.36f, 2.5f, bright)),
            ("small", Line(card.transform, "Small", -0.18f, 0.17f, 1.1f, soft)),
            ("dots", Line(card.transform, "Dots", -0.44f, 0.1f, 0.5f, soft)),
            ("slideTitle", Text(card.transform, "Slide Title", new Vector2(0, 0.265f), new Vector2(BarLength, 0.23f), 1.35f, bright, TextAlignmentOptions.MidlineLeft)),
            ("points", points),
            ("speaker", Text(card.transform, "Speaker", new Vector2(0.45f, -0.44f), new Vector2(0.8f, 0.09f), 0.5f, soft, TextAlignmentOptions.MidlineRight)),
            ("agenda", Text(card.transform, "Agenda", new Vector2(-0.42f, 0f), new Vector2(0.84f, 0.72f), 0.95f, bright, TextAlignmentOptions.TopLeft)),
            ("steps", Text(card.transform, "Next Steps", new Vector2(0.47f, 0f), new Vector2(0.76f, 0.72f), 0.72f, soft, TextAlignmentOptions.TopLeft)),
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
        text.fontSizeMin = size * 0.55f;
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
