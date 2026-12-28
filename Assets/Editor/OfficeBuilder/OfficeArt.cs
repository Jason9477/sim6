using System.IO;
using UnityEditor;
using UnityEngine;

// Pictures drawn in code: signs, wall prints, whiteboard scribbles, and the
// buildings outside the windows.
public static class OfficeArt
{
    const string Folder = "Assets/Office/Textures";

    public static Material Print(int index)
    {
        var palettes = new[]
        {
            new[] { new Color(0.93f, 0.89f, 0.82f), new Color(0.8f, 0.42f, 0.28f), new Color(0.16f, 0.27f, 0.33f), new Color(0.9f, 0.68f, 0.36f) },
            new[] { new Color(0.88f, 0.9f, 0.9f), new Color(0.2f, 0.38f, 0.46f), new Color(0.55f, 0.68f, 0.68f), new Color(0.12f, 0.16f, 0.2f) },
            new[] { new Color(0.95f, 0.93f, 0.9f), new Color(0.12f, 0.12f, 0.13f), new Color(0.75f, 0.24f, 0.2f), new Color(0.6f, 0.6f, 0.58f) },
            new[] { new Color(0.9f, 0.91f, 0.86f), new Color(0.32f, 0.44f, 0.33f), new Color(0.62f, 0.7f, 0.52f), new Color(0.83f, 0.62f, 0.4f) }
        };
        var colors = palettes[index];
        var random = new System.Random(index * 31 + 4);
        const int w = 348, h = 480;
        var pixels = Fill(w, h, colors[0]);
        for (var i = 0; i < 5; i++)
        {
            var center = new Vector2(w * (0.2f + 0.6f * (float)random.NextDouble()), h * (0.18f + 0.64f * (float)random.NextDouble()));
            var radius = 45f + 80f * (float)random.NextDouble();
            var cut = index % 2 == 0 ? center.y : float.MinValue;
            Paint(pixels, w, h, colors[1 + i % 3], (x, y) => Vector2.Distance(new Vector2(x, y), center) < radius && y > cut);
        }
        Paint(pixels, w, h, colors[1 + (index + 1) % 3], (x, y) => Mathf.Abs(y - (h * 0.22f + Mathf.Sin(x * 0.02f + index) * 26f)) < 5f);
        return Mats.Lit("Print" + index, Color.white, 0.2f, 0f, Save(pixels, w, h, "print_" + index));
    }

    public static Material Exit()
    {
        const int w = 370, h = 160;
        var pixels = Fill(w, h, new Color(0.02f, 0.45f, 0.2f));
        Word(pixels, w, h, "EXIT", 30, 32, 16, Color.white);
        return Mats.Glow("ExitSignFace", Color.white, 1.1f, Save(pixels, w, h, "exit"));
    }

    public static Material WhiteboardInk()
    {
        const int w = 1024, h = 512;
        var pixels = Fill(w, h, new Color(0.1f, 0.2f, 0.45f, 0f));
        var blue = new Color(0.08f, 0.2f, 0.5f, 1f);
        var red = new Color(0.7f, 0.12f, 0.1f, 1f);
        var green = new Color(0.05f, 0.42f, 0.2f, 1f);
        var boxes = new[] { new RectInt(70, 250, 170, 90), new RectInt(330, 250, 170, 90), new RectInt(330, 90, 170, 90), new RectInt(600, 170, 170, 90) };
        for (var i = 0; i < boxes.Length; i++)
        {
            var b = boxes[i];
            Paint(pixels, w, h, i == 3 ? green : blue, (x, y) =>
                x >= b.x - 3 && x <= b.xMax + 3 && y >= b.y - 3 && y <= b.yMax + 3 && (x <= b.x + 2 || x >= b.xMax - 2 || y <= b.y + 2 || y >= b.yMax - 2));
        }
        Line(pixels, w, h, new Vector2(245, 295), new Vector2(325, 295), red);
        Line(pixels, w, h, new Vector2(415, 245), new Vector2(415, 185), red);
        Line(pixels, w, h, new Vector2(505, 135), new Vector2(595, 205), red);
        Line(pixels, w, h, new Vector2(505, 295), new Vector2(595, 230), red);
        Paint(pixels, w, h, red, (x, y) => x > 820 && x < 980 && y > 100 && Mathf.Abs(y - (120 + Mathf.Pow((x - 820) / 160f, 2f) * 220f)) < 4f);
        Line(pixels, w, h, new Vector2(815, 95), new Vector2(990, 95), blue);
        Line(pixels, w, h, new Vector2(815, 95), new Vector2(815, 360), blue);
        var material = Mats.Lit("WhiteboardInk", Color.white, 0.3f, 0f, Save(pixels, w, h, "whiteboard_ink", true));
        Mats.Cutout(material, 0.4f, false);
        return material;
    }

    // Windows on a tower across the street. Some have their lights on.
    public static Material Facade(int index)
    {
        const int size = 512;
        var random = new System.Random(index + 40);
        var walls = new[] { new Color(0.8f, 0.79f, 0.76f), new Color(0.7f, 0.73f, 0.76f), new Color(0.76f, 0.71f, 0.64f), new Color(0.62f, 0.67f, 0.71f) };
        var wall = walls[index % walls.Length];
        var tone = new float[17, 17];
        for (var i = 0; i < 17; i++)
        {
            for (var j = 0; j < 17; j++)
            {
                tone[i, j] = (float)random.NextDouble();
            }
        }
        var pixels = new Color[size * size];
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var cx = x % 32;
                var cy = y % 32;
                var open = index % 2 == 0 ? cx > 7 && cx < 26 && cy > 8 && cy < 27 : cx > 1 && cy > 7;
                var t = tone[x / 32, y / 32];
                // Glass mirrors the sky: paler higher up, with a few blinds drawn.
                var pane = Color.Lerp(new Color(0.24f, 0.32f, 0.38f), new Color(0.56f, 0.67f, 0.75f), t * 0.45f + y / 1400f + cy / 160f);
                if (t > 0.87f && cy > 30 - (t - 0.87f) * 150f)
                {
                    pane = new Color(0.6f, 0.6f, 0.57f);
                }
                pixels[y * size + x] = open ? pane : wall * (0.9f + 0.1f * (float)random.NextDouble());
            }
        }
        return Mats.Lit("Facade" + index, Color.white, 0.35f, 0f, Save(pixels, size, size, "facade_" + index), 24f);
    }

    // What is on the second monitor: a chart, mail, a calendar, or a board of tasks.
    public static Material SideScreen(int index)
    {
        const int w = 512, h = 288;
        var random = new System.Random(index + 70);
        var back = index == 1 || index == 2 ? new Color(0.86f, 0.87f, 0.88f) : new Color(0.07f, 0.085f, 0.1f);
        var line = index == 1 || index == 2 ? new Color(0.72f, 0.74f, 0.76f) : new Color(0.15f, 0.18f, 0.2f);
        var accents = new[] { new Color(0.24f, 0.6f, 0.46f), new Color(0.23f, 0.47f, 0.72f), new Color(0.82f, 0.55f, 0.2f), new Color(0.72f, 0.32f, 0.28f) };
        var pixels = Fill(w, h, back);
        System.Action<int, int, int, int, Color> box = (x0, y0, bw, bh, c) => Paint(pixels, w, h, c, (x, y) => x >= x0 && x < x0 + bw && y >= y0 && y < y0 + bh);
        box(0, h - 22, w, 22, line);
        if (index == 0)
        {
            for (var i = 0; i < 5; i++)
            {
                box(40, 40 + i * 42, w - 80, 1, line);
            }
            for (var i = 0; i < 14; i++)
            {
                box(52 + i * 30, 40, 18, 24 + random.Next(60) + i * 8, accents[i % 5 == 4 ? 2 : 0]);
            }
        }
        else if (index == 1)
        {
            box(0, 0, 120, h - 22, new Color(0.78f, 0.8f, 0.82f));
            for (var i = 0; i < 9; i++)
            {
                box(136, h - 52 - i * 27, 10, 10, i < 3 ? accents[1] : line);
                box(156, h - 50 - i * 27, 70 + random.Next(50), 7, new Color(0.3f, 0.33f, 0.36f));
                box(290, h - 50 - i * 27, 90 + random.Next(110), 6, new Color(0.55f, 0.58f, 0.6f));
                box(16, h - 52 - i * 27, 50 + random.Next(40), 7, new Color(0.45f, 0.48f, 0.5f));
            }
        }
        else if (index == 2)
        {
            for (var i = 0; i <= 5; i++)
            {
                box(30 + i * 92, 14, 1, h - 50, line);
            }
            for (var i = 0; i < 12; i++)
            {
                box(33 + random.Next(5) * 92, 22 + random.Next(8) * 26, 86, 22 + random.Next(2) * 24, accents[random.Next(4)]);
            }
        }
        else
        {
            for (var i = 0; i < 4; i++)
            {
                box(16 + i * 122, 14, 112, h - 50, line);
                for (var j = 0; j < 2 + random.Next(4); j++)
                {
                    box(24 + i * 122, h - 86 - j * 46, 96, 38, new Color(0.22f, 0.26f, 0.29f));
                    box(30 + i * 122, h - 62 - j * 46, 40 + random.Next(40), 5, new Color(0.75f, 0.78f, 0.8f));
                    box(30 + i * 122, h - 78 - j * 46, 24, 6, accents[random.Next(4)]);
                }
            }
        }
        return Mats.Glow("SideScreen" + index, Color.white, 0.75f, Save(pixels, w, h, "side_screen_" + index));
    }

    // White shapes for the interface, tinted where they are used.
    // Corners of 40 pixels. Hud.Box scales them to the radius it needs.
    public const float Corner = 40f;
    public static Sprite Rounded() => Shape("ui_rounded", 128, Corner, 46);

    // The soft shadow under a panel: the same shape, fading out over 40 pixels.
    public static Sprite Shadow() => Shape("ui_shadow", 192, Corner, 90, 48f);

    public static Sprite Circle() => Shape("ui_circle", 64, 31.5f, 0);

    static Sprite Shape(string name, int size, float radius, int border, float fade = 0f)
    {
        var pixels = new Color[size * size];
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var half = size / 2f;
                var dx = Mathf.Max(0f, Mathf.Abs(x + 0.5f - half) - (half - radius));
                var dy = Mathf.Max(0f, Mathf.Abs(y + 0.5f - half) - (half - radius));
                var alpha = Mathf.Clamp01(radius - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f);
                if (fade > 0f)
                {
                    var inner = half - fade - radius;
                    dx = Mathf.Max(0f, Mathf.Abs(x + 0.5f - half) - inner);
                    dy = Mathf.Max(0f, Mathf.Abs(y + 0.5f - half) - inner);
                    alpha = Mathf.SmoothStep(1f, 0f, Mathf.Clamp01((Mathf.Sqrt(dx * dx + dy * dy) - radius + fade * 0.35f) / (fade * 1.35f)));
                }
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }
        Save(pixels, size, size, name, true);
        var path = $"{Folder}/{name}.png";
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spriteBorder = Vector4.one * border;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static Color[] Fill(int w, int h, Color color)
    {
        var pixels = new Color[w * h];
        for (var i = 0; i < pixels.Length; i++)
        {
            pixels[i] = color;
        }
        return pixels;
    }

    static void Paint(Color[] pixels, int w, int h, Color color, System.Func<int, int, bool> inside)
    {
        for (var y = 0; y < h; y++)
        {
            for (var x = 0; x < w; x++)
            {
                if (inside(x, y))
                {
                    pixels[y * w + x] = color;
                }
            }
        }
    }

    static void Line(Color[] pixels, int w, int h, Vector2 from, Vector2 to, Color color)
    {
        Paint(pixels, w, h, color, (x, y) =>
        {
            var p = new Vector2(x, y);
            var along = Mathf.Clamp01(Vector2.Dot(p - from, to - from) / (to - from).sqrMagnitude);
            return Vector2.Distance(p, from + (to - from) * along) < 3f;
        });
    }

    // Letters as 5x7 dots, drawn thick enough to read as signage.
    static void Word(Color[] pixels, int w, int h, string text, int left, int bottom, int dot, Color color)
    {
        foreach (var letter in text)
        {
            var rows = Glyph(letter);
            for (var row = 0; row < 7; row++)
            {
                for (var column = 0; column < 5; column++)
                {
                    if ((rows[row] >> (4 - column) & 1) == 0)
                    {
                        continue;
                    }
                    var x0 = left + column * dot;
                    var y0 = bottom + (6 - row) * dot;
                    for (var y = y0; y < y0 + dot; y++)
                    {
                        for (var x = x0; x < x0 + dot; x++)
                        {
                            if (x >= 0 && y >= 0 && x < w && y < h)
                            {
                                pixels[y * w + x] = color;
                            }
                        }
                    }
                }
            }
            left += dot * 6;
        }
    }

    static int[] Glyph(char letter)
    {
        switch (letter)
        {
            case 'A': return new[] { 14, 17, 17, 31, 17, 17, 17 };
            case 'B': return new[] { 30, 17, 17, 30, 17, 17, 30 };
            case 'C': return new[] { 14, 17, 16, 16, 16, 17, 14 };
            case 'D': return new[] { 30, 17, 17, 17, 17, 17, 30 };
            case 'E': return new[] { 31, 16, 16, 30, 16, 16, 31 };
            case 'F': return new[] { 31, 16, 16, 30, 16, 16, 16 };
            case 'G': return new[] { 14, 17, 16, 23, 17, 17, 14 };
            case 'H': return new[] { 17, 17, 17, 31, 17, 17, 17 };
            case 'I': return new[] { 14, 4, 4, 4, 4, 4, 14 };
            case 'L': return new[] { 16, 16, 16, 16, 16, 16, 31 };
            case 'N': return new[] { 17, 25, 21, 19, 17, 17, 17 };
            case 'O': return new[] { 14, 17, 17, 17, 17, 17, 14 };
            case 'P': return new[] { 30, 17, 17, 30, 16, 16, 16 };
            case 'R': return new[] { 30, 17, 17, 30, 20, 18, 17 };
            case 'S': return new[] { 15, 16, 16, 14, 1, 1, 30 };
            case 'T': return new[] { 31, 4, 4, 4, 4, 4, 4 };
            case 'U': return new[] { 17, 17, 17, 17, 17, 17, 14 };
            case 'X': return new[] { 17, 10, 4, 4, 4, 10, 17 };
            default: return new int[7];
        }
    }

    static Texture2D Save(Color[] pixels, int w, int h, string name, bool alpha = false)
    {
        Directory.CreateDirectory(Folder);
        return Mats.SavePng(pixels, w, h, $"{Folder}/{name}.png", true, alpha);
    }
}
