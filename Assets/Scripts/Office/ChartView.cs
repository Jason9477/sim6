using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Draws one chart on a big screen: a line with its area, or bars. It grows in when it appears.
// Everything is made once and used again for the next chart.
public class ChartView : MonoBehaviour
{
    const int MostRows = 8;
    const float GrowSeconds = 0.9f;
    static readonly Color Down = new Color(0.8f, 0.4f, 0.08f);
    static readonly Color Grid = new Color(0.75f, 0.77f, 0.8f);

    float wide, high, text;
    Mesh mesh;
    Material up, down, pale, grid;
    TextMeshPro title, note;
    readonly TextMeshPro[] names = new TextMeshPro[MostRows];
    readonly TextMeshPro[] numbers = new TextMeshPro[MostRows];
    readonly List<Vector3> points = new List<Vector3>();
    readonly List<int>[] parts = { new List<int>(), new List<int>(), new List<int>(), new List<int>() };
    ChartInfo chart;
    float since;
    bool growing;

    public bool Visible => gameObject.activeSelf;

    // at: the middle, in the space of the parent. The size is in metres.
    public static ChartView Make(Transform parent, Vector3 at, float width, float height, float textSize)
    {
        var item = new GameObject("Chart");
        item.transform.SetParent(parent, false);
        item.transform.localPosition = at;
        var view = item.AddComponent<ChartView>();
        view.Build(width, height, textSize);
        item.SetActive(false);
        return view;
    }

    void Build(float width, float height, float textSize)
    {
        wide = width;
        high = height;
        text = textSize;
        mesh = new Mesh { name = "Chart" };
        mesh.MarkDynamic();
        gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
        up = Paint(ScreenLook.Accent);
        down = Paint(Down);
        pale = Paint(Color.Lerp(ScreenLook.Page, ScreenLook.Accent, 0.16f));
        grid = Paint(Grid);
        var face = gameObject.AddComponent<MeshRenderer>();
        face.sharedMaterials = new[] { pale, grid, up, down };
        face.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        title = Words("Title", text * 1.12f, ScreenLook.Ink, TextAlignmentOptions.TopLeft);
        note = Words("Note", text * 0.55f, ScreenLook.Soft, TextAlignmentOptions.BottomLeft);
        for (var i = 0; i < MostRows; i++)
        {
            names[i] = Words("Name", text * 0.8f, ScreenLook.Ink, TextAlignmentOptions.MidlineRight);
            numbers[i] = Words("Number", text * 0.8f, ScreenLook.Ink, TextAlignmentOptions.MidlineLeft);
        }
    }

    static Material Paint(Color color)
    {
        var paint = OfficeMaterials.Unlit();
        paint.SetColor("_BaseColor", color);
        return paint;
    }

    TextMeshPro Words(string label, float size, Color color, TextAlignmentOptions align)
    {
        var item = new GameObject(label);
        item.transform.SetParent(transform, false);
        var words = item.AddComponent<TextMeshPro>();
        words.font = OfficeFonts.Text;
        words.color = color;
        words.alignment = align;
        words.textWrappingMode = TextWrappingModes.NoWrap;
        words.enableAutoSizing = true;
        words.fontSizeMin = size * 0.5f;
        words.fontSizeMax = size;
        words.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return words;
    }

    void OnDestroy()
    {
        Destroy(mesh);
        Destroy(up);
        Destroy(down);
        Destroy(pale);
        Destroy(grid);
    }

    // null hides it.
    public void Show(ChartInfo next)
    {
        if (next == null || next.points.Length < 2)
        {
            gameObject.SetActive(false);
            return;
        }
        if (Visible && chart != null && chart.id == next.id && chart.say == next.say)
        {
            return;
        }
        chart = next;
        since = Time.time;
        growing = true;
        gameObject.SetActive(true);
        Letter();
        Draw(0f);
    }

    void Update()
    {
        if (!growing)
        {
            return;
        }
        var t = Mathf.Clamp01((Time.time - since) / GrowSeconds);
        growing = t < 1f;
        Draw(Mathf.SmoothStep(0f, 1f, t));
    }

    bool IsLine => chart.kind == "line";
    float Top => high * 0.5f - text * (IsLine ? 0.33f : 0.19f);
    float Bottom => -high * 0.5f + text * (IsLine ? 0.2f : 0.1f);
    string Say(float value) => value.ToString(Mathf.Abs(value) >= 1000f ? "#,0" : "0.##", System.Globalization.CultureInfo.InvariantCulture) + chart.unit;

    void Letter()
    {
        title.text = chart.title;
        note.text = chart.note;
        if (IsLine)
        {
            float first = chart.points[0].value, last = chart.points[chart.points.Length - 1].value;
            title.text += $"\n<b>{Say(last)}</b>  <size=75%><color={(last >= first ? "#0052B8" : "#CC6614")}>{(last / first - 1f) * 100f:+0.0;-0.0}% since {chart.points[0].label}</color></size>";
        }
        Put(title, new Vector2(0f, high * 0.5f - text * 0.16f), new Vector2(wide, text * 0.32f));
        Put(note, new Vector2(0f, -high * 0.5f + text * 0.035f), new Vector2(wide, text * 0.07f));
        for (var i = 0; i < MostRows; i++)
        {
            names[i].gameObject.SetActive(IsLine ? i < 3 : i < chart.points.Length);
            numbers[i].gameObject.SetActive(IsLine ? i < 3 : i < chart.points.Length);
        }
    }

    static void Put(TextMeshPro words, Vector2 at, Vector2 size)
    {
        words.transform.localPosition = new Vector3(at.x, at.y, -0.002f);
        words.rectTransform.sizeDelta = size;
    }

    void Draw(float grown)
    {
        points.Clear();
        foreach (var part in parts)
        {
            part.Clear();
        }
        if (IsLine)
        {
            DrawLine(grown);
        }
        else
        {
            DrawBars(grown);
        }
        mesh.Clear();
        mesh.SetVertices(points);
        mesh.subMeshCount = parts.Length;
        for (var i = 0; i < parts.Length; i++)
        {
            mesh.SetTriangles(parts[i], i);
        }
        mesh.RecalculateBounds();
    }

    void DrawLine(float grown)
    {
        var list = chart.points;
        float low = float.MaxValue, most = float.MinValue;
        foreach (var point in list)
        {
            low = Mathf.Min(low, point.value);
            most = Mathf.Max(most, point.value);
        }
        var span = Mathf.Max(most - low, 0.0001f);
        float left = -wide * 0.5f + text * 0.42f, right = wide * 0.5f - text * 0.04f, thick = text * 0.02f;
        float X(int i) => Mathf.Lerp(left, right, i / (float)(list.Length - 1));
        float Y(float value) => Mathf.Lerp(Bottom + text * 0.05f, Top - text * 0.05f, (value - low) / span);
        for (var i = 0; i < 3; i++)
        {
            var value = Mathf.Lerp(low, most, i * 0.5f);
            Quad(1, new Vector2(left, Y(value) - 0.001f), new Vector2(right, Y(value) + 0.001f), 0.0006f);
            numbers[i].alignment = TextAlignmentOptions.MidlineRight;
            numbers[i].text = value.ToString("#,0", System.Globalization.CultureInfo.InvariantCulture);
            Put(numbers[i], new Vector2(-wide * 0.5f + text * 0.18f, Y(value)), new Vector2(text * 0.38f, text * 0.1f));
            var at = i * (list.Length - 1) / 2;
            names[i].alignment = i == 0 ? TextAlignmentOptions.MidlineLeft : i == 1 ? TextAlignmentOptions.Midline : TextAlignmentOptions.MidlineRight;
            names[i].text = list[at].label;
            Put(names[i], new Vector2(X(at) + (1 - i) * text * 0.25f, Bottom - text * 0.06f), new Vector2(text * 0.5f, text * 0.1f));
        }
        var reach = grown * (list.Length - 1);
        for (var i = 0; i < list.Length - 1 && i < reach; i++)
        {
            var part = Mathf.Clamp01(reach - i);
            var from = new Vector2(X(i), Y(list[i].value));
            var to = Vector2.Lerp(from, new Vector2(X(i + 1), Y(list[i + 1].value)), part);
            Four(0, new Vector2(from.x, Bottom), from, to, new Vector2(to.x, Bottom), 0.0003f);
            var side = (Vector2)Vector3.Cross(Vector3.forward, (to - from).normalized) * thick * 0.5f;
            var along = (to - from).normalized * thick * 0.25f;     // closes the gaps at the corners
            Four(2, from - side - along, from + side - along, to + side + along, to - side + along, 0.001f);
        }
    }

    void DrawBars(float grown)
    {
        var count = Mathf.Min(chart.points.Length, MostRows);
        float low = 0f, most = 0f;
        for (var i = 0; i < count; i++)
        {
            low = Mathf.Min(low, chart.points[i].value);
            most = Mathf.Max(most, chart.points[i].value);
        }
        var span = Mathf.Max(most - low, 0.0001f);
        float label = Mathf.Min(wide * 0.3f, text * 0.8f), number = text * 0.42f;
        float left = -wide * 0.5f + label + text * 0.05f, right = wide * 0.5f - number;
        var scale = (right - left) / span;
        var zero = left - low * scale;
        var row = (Top - Bottom) / count;
        for (var i = 0; i < count; i++)
        {
            var value = chart.points[i].value;
            var y = Top - (i + 0.5f) * row;
            var end = zero + value * scale * grown;
            Quad(value < 0f ? 3 : 2, new Vector2(Mathf.Min(zero, end), y - row * 0.33f), new Vector2(Mathf.Max(zero, end), y + row * 0.33f), 0.0006f);
            names[i].alignment = TextAlignmentOptions.MidlineRight;
            names[i].text = chart.points[i].label;
            Put(names[i], new Vector2(-wide * 0.5f + label * 0.5f, y), new Vector2(label, row * 0.9f));
            numbers[i].alignment = TextAlignmentOptions.MidlineLeft;
            numbers[i].text = Say(value);
            Put(numbers[i], new Vector2(Mathf.Max(zero, end) + text * 0.04f + number * 0.5f, y), new Vector2(number, row * 0.9f));
        }
        Quad(1, new Vector2(zero - 0.001f, Bottom), new Vector2(zero + 0.001f, Top), 0.0008f);
    }

    void Quad(int part, Vector2 from, Vector2 to, float lift) =>
        Four(part, from, new Vector2(from.x, to.y), to, new Vector2(to.x, from.y), lift);

    // Clockwise, seen from the front, which looks towards -z.
    void Four(int part, Vector2 a, Vector2 b, Vector2 c, Vector2 d, float lift)
    {
        var first = points.Count;
        points.Add(new Vector3(a.x, a.y, -lift));
        points.Add(new Vector3(b.x, b.y, -lift));
        points.Add(new Vector3(c.x, c.y, -lift));
        points.Add(new Vector3(d.x, d.y, -lift));
        parts[part].AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
    }
}
