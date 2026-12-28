using System.IO;
using UnityEditor;
using UnityEngine;

// The city's facade pictures, drawn in code, and its plain materials. Each window picture has four
// by four windows, 256 px each. The lit picture for each kind says which windows glow at night.
public static class CityPaint
{
    const string Textures = "Assets/Office/Textures";
    const int Size = 1024, Cell = 256;
    const float TileWidth = 12.8f, TileHeight = 14.4f;   // four bays of 3.2 m, four floors of 3.6 m

    // Kinds: 0 glass tower, 1 white stone, 2 brick, 3 concrete, 4 dark metal.
    public static readonly Material[] Facades = new Material[10];   // kind * 2 + variant
    public static readonly Material[] Frames = new Material[5];
    public static readonly Material[] Far = new Material[2];
    public static readonly Material[] Awnings = new Material[3];
    public static readonly Material[] Leaves = new Material[2];
    public static Material Paving, Asphalt, Lane, Grass, Water, Stone, Metal, Concrete, Trunk, Wood, Shelter, Sign, Lamp, Tank, Shop;

    static readonly Texture2D[] maps = new Texture2D[10];
    static readonly Color[] GlassTop = { new Color(.10f, .17f, .23f), new Color(.12f, .17f, .21f), new Color(.13f, .19f, .20f), new Color(.22f, .21f, .18f), new Color(.05f, .08f, .12f) };
    static readonly Color[] GlassBottom = { new Color(.30f, .42f, .50f), new Color(.26f, .33f, .38f), new Color(.27f, .36f, .38f), new Color(.38f, .37f, .33f), new Color(.18f, .26f, .34f) };
    static readonly Color[] Spandrel = { new Color(.36f, .40f, .43f), new Color(.86f, .84f, .80f), new Color(.56f, .27f, .19f), new Color(.60f, .60f, .58f), new Color(.20f, .21f, .23f) };
    static readonly Color[] FrameColor = { new Color(.78f, .80f, .82f), new Color(.92f, .91f, .88f), new Color(.86f, .82f, .74f), new Color(.36f, .36f, .37f), new Color(.11f, .11f, .12f) };
    static readonly float[] FrameMetal = { .5f, 0f, 0f, 0f, .2f };
    static readonly float[] FrameSmooth = { .7f, .4f, .3f, .35f, .5f };
    static readonly Color[] AwningColor = { new Color(.55f, .14f, .10f), new Color(.82f, .80f, .72f), new Color(.18f, .36f, .26f) };

    public static void Make()
    {
        Directory.CreateDirectory(Textures);
        for (var kind = 0; kind < 5; kind++)
        {
            var lit = Mats.SavePng(Picture(kind, Color.white, true), Size, Size, $"{Textures}/city_lit_{kind}.png", true);
            for (var variant = 0; variant < 2; variant++)
            {
                var tint = variant == 0 ? Color.white : kind == 0 ? new Color(.92f, .98f, 1.06f) : new Color(1.06f, 1f, .92f);
                var map = Mats.SavePng(Picture(kind, tint, false), Size, Size, $"{Textures}/city_facade_{kind}_{variant}.png", true, true);
                maps[kind * 2 + variant] = map;
                Facades[kind * 2 + variant] = Facade($"CityFacade{kind}{variant}", map, lit);
            }
            Frames[kind] = Mats.Lit($"CityFrame{kind}", FrameColor[kind], FrameSmooth[kind], FrameMetal[kind]);
        }
        Far[0] = Haze("CityFar0", maps[0], new Color(.66f, .72f, .78f));
        Far[1] = Haze("CityFar1", maps[2], new Color(.70f, .70f, .70f));
        for (var i = 0; i < Awnings.Length; i++) Awnings[i] = Mats.Lit($"CityAwning{i}", AwningColor[i], .3f, 0f);
        Leaves[0] = Mats.Lit("CityLeaves0", new Color(.20f, .34f, .12f), .1f, 0f);
        Leaves[1] = Mats.Lit("CityLeaves1", new Color(.36f, .50f, .20f), .1f, 0f);
        Paving = Mats.Lit("CityPaving", Color.white, .25f, 0f, PavingTexture(), 1.2f);
        Asphalt = Mats.Lit("CityAsphalt", Color.white, .12f, 0f, Asphalt512(), 8f);
        Grass = Mats.Lit("CityGrass", Color.white, .05f, 0f, GrassTexture(), 4f);
        Lane = Mats.Lit("CityLane", new Color(.92f, .92f, .88f), .35f, 0f);
        Water = Mats.Lit("CityWater", new Color(.22f, .40f, .44f), .9f, 0f);
        Stone = Mats.Lit("CityStone", new Color(.80f, .79f, .76f), .3f, 0f);
        Metal = Mats.Lit("CityMetal", new Color(.55f, .57f, .58f), .6f, .8f);
        Concrete = Mats.Lit("CityConcrete", new Color(.70f, .70f, .68f), .2f, 0f);
        Trunk = Mats.Lit("CityTrunk", new Color(.30f, .22f, .16f), .1f, 0f);
        Wood = Mats.Lit("CityWood", new Color(.62f, .45f, .30f), .35f, 0f);
        Shelter = Mats.Lit("CityShelter", new Color(.50f, .62f, .68f), .9f, .1f);
        Sign = Mats.Lit("CityBusSign", new Color(.60f, .12f, .10f), .4f, 0f);
        Lamp = Mats.Glow("CityLamp", new Color(1f, .86f, .6f), 1f);
        Tank = Mats.Lit("CityTank", new Color(.42f, .30f, .22f), .2f, 0f);
        Shop = Mats.Lit("CityShop", new Color(.12f, .20f, .26f), .9f, 0f);
        AssetDatabase.SaveAssets();
    }

    static Material Facade(string name, Texture2D map, Texture2D lit)
    {
        var material = Mats.Lit(name, Color.white, 1f, 0f, map, TileWidth);
        var scale = new Vector2(1f / TileWidth, 1f / TileHeight);
        material.SetTextureScale("_BaseMap", scale);
        material.SetFloat("_SmoothnessTextureChannel", 0f);
        material.EnableKeyword("_SMOOTHNESS_TEXTURE_ALBEDO_CHANNEL_A");
        material.SetTexture("_EmissionMap", lit);
        material.SetTextureScale("_EmissionMap", scale);
        material.SetColor("_EmissionColor", Color.black);
        material.EnableKeyword("_EMISSION");
        material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeDirectEmission;
        EditorUtility.SetDirty(material);
        return material;
    }

    // Towers far away: a facade picture washed out by the haze.
    static Material Haze(string name, Texture2D map, Color color)
    {
        var material = Mats.Lit(name, color, .3f, 0f, map, TileWidth);
        material.SetTextureScale("_BaseMap", new Vector2(1f / TileWidth, 1f / TileHeight));
        return material;
    }

    static Texture2D PavingTexture()
    {
        const int n = 1024;
        var pixels = new Color[n * n];
        for (var y = 0; y < n; y++)
            for (var x = 0; x < n; x++)
            {
                var joint = x % 512 < 6 || y % 512 < 6;
                pixels[y * n + x] = joint ? new Color(.6f, .6f, .58f)
                    : new Color(.80f, .79f, .76f) * (.92f + .12f * Noise(x / 512, y / 512, 21)) * (.97f + .06f * Noise(x, y, 22));
            }
        return Mats.SavePng(pixels, n, n, $"{Textures}/city_paving.png", true);
    }

    static Texture2D Asphalt512()
    {
        const int n = 512;
        var pixels = new Color[n * n];
        for (var i = 0; i < pixels.Length; i++)
        {
            pixels[i] = new Color(.19f, .20f, .21f) * (.8f + .4f * Noise(i % n, i / n, 31));
        }
        return Mats.SavePng(pixels, n, n, $"{Textures}/city_asphalt.png", true);
    }

    static Texture2D GrassTexture()
    {
        const int n = 256;
        var pixels = new Color[n * n];
        for (var i = 0; i < pixels.Length; i++)
        {
            pixels[i] = new Color(.30f, .40f, .18f) * (.82f + .30f * Noise(i % n / 6, i / n / 6, 41) + .08f * Noise(i % n, i / n, 42));
        }
        return Mats.SavePng(pixels, n, n, $"{Textures}/city_grass.png", true);
    }

    static Color[] Picture(int kind, Color tint, bool lit)
    {
        var pixels = new Color[Size * Size];
        for (var y = 0; y < Size; y++)
            for (var x = 0; x < Size; x++)
            {
                var c = Pixel(kind, x, y, lit);
                pixels[y * Size + x] = new Color(c.r * tint.r, c.g * tint.g, c.b * tint.b, c.a);
            }
        return pixels;
    }

    static Color Pixel(int kind, int x, int y, bool lit)
    {
        var fx = x % Cell;
        var fy = y % Cell;
        var pane = Noise(x / Cell, y / Cell, kind + 1);
        var inside = fx > 8 && fx < Cell - 8 && fy > 44 && fy < Cell - 8;
        if (lit)
        {
            return inside && pane < .3f
                ? new Color(1f, .8f, .5f) * (.6f + .4f * Noise(x / Cell, y / Cell, kind + 11))
                : Color.black;
        }
        if (!inside)
        {
            return Wall(kind, fx, fy, x, y);
        }
        if (pane > .9f)
        {
            // A blind is pulled down, pale and matt.
            var blind = new Color(.62f, .60f, .56f) * (.9f + .1f * Noise(x, y, 5));
            blind.a = .3f;
            return blind;
        }
        var glass = Color.Lerp(GlassTop[kind], GlassBottom[kind], fy / (float)Cell) * (.9f + .15f * pane);
        glass.a = .9f;
        return glass;
    }

    // The wall around each window and the band under it. Brick gets its courses and joints.
    static Color Wall(int kind, int fx, int fy, int x, int y)
    {
        var c = Spandrel[kind] * (.95f + .08f * Noise(x, y, 3 + kind));
        if (kind == 2)
        {
            var offset = fy / 16 % 2 == 0 ? 0 : 16;
            if (fy % 16 < 2 || (fx + offset) % 32 < 2) c = new Color(.74f, .71f, .66f);
        }
        c.a = .35f;
        return c;
    }

    // A fixed pattern of noise from a position, so every build looks the same.
    static float Noise(int x, int y, int seed)
    {
        unchecked
        {
            var h = (uint)(x * 73856093 ^ y * 19349663 ^ seed * 83492791);
            h = (h ^ (h >> 13)) * 1274126177u;
            h ^= h >> 16;
            return (h & 0xFFFFFFu) / 16777215f;
        }
    }
}
