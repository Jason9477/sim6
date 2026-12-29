using System.IO;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;

// Every material in the office, made once and saved in Assets/Office/Materials.
// Tune the look here, or on the saved materials themselves.
[NoAutoStaticsCleanup]
public static class Mats
{
    const string Folder = "Assets/Office/Materials";
    const string TextureFolder = "Assets/Office/Textures";
    const string Scans = "Assets/ThirdParty/PolyHaven/Textures";

    // Building
    public static Material Wall, WallAccent, Ceiling, Carpet, Oak, OakFloor, Terrazzo, Stone, Marble, Skirting, Grass, Leaves, LeavesDark, Foliage, Brass;
    // Furniture
    public static Material White, LightGrey, MidGrey, Charcoal, Strap, Black, Leather, Fabric, Wool, Mesh, Paper, Linen, Sage, Sand;
    // Metal, glass, light
    public static Material Steel, Aluminium, Chrome, Glass, GlassFrost, Ceramic, Water, ScreenOff, LightPanel, Mirror;
    // Accents
    public static Material Red, Green, Amber, Blue, ExitSign, Coffee, Keys;

    public static void Build()
    {
        Directory.CreateDirectory(Folder);
        Directory.CreateDirectory(TextureFolder);

        Wall = Lit("Wall", new Color(0.93f, 0.92f, 0.89f), 0.16f, 0f);
        WallAccent = Lit("WallAccent", new Color(0.80f, 0.77f, 0.72f), 0.12f, 0f);
        Ceiling = Lit("Ceiling", new Color(0.93f, 0.93f, 0.925f), 0.06f, 0f);
        Carpet = Lit("Carpet", new Color(0.72f, 0.71f, 0.69f), 0.03f, 0f);
        Oak = Scan("Oak", "grey_oak_veneer_01", new Color(1.14f, 1.04f, 0.91f), 1.5f, 0.4f, 0.45f);
        OakFloor = Lit("OakFloor", new Color(1f, 0.95f, 0.88f), 0.5f, 0f, Planks(), 3f);
        Stone = Lit("Stone", new Color(0.90f, 0.87f, 0.82f), 0.72f, 0f);
        Marble = Lit("Marble", Color.white, 0.86f, 0f, MarbleSlab(), 3f);
        Terrazzo = Lit("Terrazzo", Color.white, 0.76f, 0f, TerrazzoTile(), 3f);
        Skirting = Lit("Skirting", new Color(0.7f, 0.7f, 0.69f), 0.4f, 0f);
        Grass = Lit("Grass", new Color(0.2f, 0.32f, 0.12f), 0.05f, 0f);
        Brass = Lit("Brass", new Color(0.83f, 0.66f, 0.42f), 0.8f, 1f);
        Foliage = Lit("Foliage", Color.white, 0.18f, 0f, LeafCards());
        Cutout(Foliage, 0.4f, true);
        if (AssetDatabase.LoadAssetAtPath<Material>("Assets/Resources/OfficeRuntimeLeaves.mat") == null)
        {
            AssetDatabase.CreateAsset(new Material(Foliage), "Assets/Resources/OfficeRuntimeLeaves.mat");     // the city is built while playing
        }
        Leaves = Lit("Leaves", new Color(0.2f, 0.34f, 0.12f), 0.1f, 0f);
        LeavesDark = Lit("LeavesDark", new Color(0.12f, 0.24f, 0.09f), 0.1f, 0f);
        Normal(WallAccent, "fabric_pattern_05", 0.3f, 0.7f);
        Normal(Carpet, "fabric_pattern_05", 0.4f, 1f);

        White = Lit("White", new Color(0.88f, 0.88f, 0.87f), 0.5f, 0f);
        LightGrey = Lit("LightGrey", new Color(0.62f, 0.63f, 0.64f), 0.42f, 0f);
        MidGrey = Lit("MidGrey", new Color(0.36f, 0.37f, 0.38f), 0.4f, 0f);
        Charcoal = Lit("Charcoal", new Color(0.11f, 0.112f, 0.116f), 0.42f, 0f);
        Strap = Lit("Strap", new Color(0.075f, 0.08f, 0.09f), 0f, 0f);
        Strap.SetFloat("_SpecularHighlights", 0f);
        Strap.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
        Strap.SetFloat("_EnvironmentReflections", 0f);
        Strap.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
        Black = Lit("Black", new Color(0.025f, 0.025f, 0.028f), 0.55f, 0f);
        Leather = Lit("Leather", new Color(0.78f, 0.72f, 0.63f), 0.38f, 0f);
        Normal(Leather, "brown_leather", 0.5f, 0.35f);
        Fabric = Lit("Fabric", new Color(0.74f, 0.73f, 0.7f), 0.05f, 0f);
        Wool = Lit("Wool", new Color(0.78f, 0.76f, 0.72f), 0.03f, 0f);
        Mesh = Lit("Mesh", new Color(0.66f, 0.665f, 0.67f), 0.12f, 0f);
        Normal(Fabric, "fabric_pattern_05", 0.3f, 0.9f);
        Normal(Wool, "fabric_pattern_05", 0.45f, 1.3f);
        Normal(Mesh, "fabric_pattern_05", 0.12f, 1.4f);
        Paper = Lit("Paper", new Color(0.9f, 0.89f, 0.86f), 0.1f, 0f);
        Linen = Lit("Linen", new Color(0.93f, 0.92f, 0.9f), 0.03f, 0f);
        Sage = Lit("Sage", new Color(0.5f, 0.57f, 0.49f), 0.35f, 0f);
        Sand = Lit("Sand", new Color(0.76f, 0.66f, 0.53f), 0.35f, 0f);

        Steel = Lit("Steel", new Color(0.72f, 0.73f, 0.74f), 0.74f, 0.95f);
        Aluminium = Lit("Aluminium", new Color(0.8f, 0.81f, 0.82f), 0.56f, 0.85f);
        Chrome = Lit("Chrome", new Color(0.86f, 0.87f, 0.88f), 0.93f, 1f);
        Ceramic = Lit("Ceramic", new Color(0.93f, 0.93f, 0.92f), 0.9f, 0f);
        Water = SeeThrough("Water", new Color(0.45f, 0.72f, 0.86f, 0.35f), 0.95f);
        Glass = SeeThrough("Glass", new Color(0.86f, 0.94f, 0.92f, 0.035f), 0.95f);
        GlassFrost = SeeThrough("GlassFrost", new Color(0.93f, 0.96f, 0.97f, 0.42f), 0.35f);
        Mirror = Lit("Mirror", new Color(0.95f, 0.96f, 0.97f), 0.99f, 1f);
        ScreenOff = Lit("ScreenOff", new Color(0.012f, 0.013f, 0.015f), 0.9f, 0f);
        LightPanel = Glow("LightPanel", new Color(1f, 0.985f, 0.955f), 2.4f);

        Red = Lit("Red", new Color(0.62f, 0.09f, 0.08f), 0.5f, 0f);
        Green = Lit("Green", new Color(0.12f, 0.36f, 0.2f), 0.4f, 0f);
        Amber = Lit("Amber", new Color(0.85f, 0.5f, 0.1f), 0.4f, 0f);
        Blue = Lit("Blue", new Color(0.1f, 0.27f, 0.5f), 0.4f, 0f);
        Coffee = Lit("Coffee", new Color(0.07f, 0.035f, 0.02f), 0.9f, 0f);
        Keys = Lit("Keys", new Color(0.86f, 0.86f, 0.86f), 0.3f, 0f);
        ExitSign = Glow("ExitSign", new Color(0.12f, 0.85f, 0.4f), 1.4f);
        AssetDatabase.SaveAssets();
    }

    public static Material Lit(string name, Color color, float smoothness, float metallic, Texture2D map = null, float tileMetres = 1f)
    {
        var path = $"{Folder}/{name}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(material, path);
        }
        material.SetColor("_BaseColor", color);
        material.SetFloat("_Smoothness", smoothness);
        material.SetFloat("_Metallic", metallic);
        material.enableInstancing = true;
        // Start clean, so nothing from an earlier look is left on the material.
        material.SetTexture("_BaseMap", map);
        material.SetTextureScale("_BaseMap", Vector2.one / tileMetres);
        material.SetTexture("_BumpMap", null);
        material.SetTexture("_MetallicGlossMap", null);
        material.DisableKeyword("_NORMALMAP");
        material.DisableKeyword("_METALLICSPECGLOSSMAP");
        EditorUtility.SetDirty(material);
        return material;
    }

    public static Material Glow(string name, Color color, float strength, Texture2D map = null)
    {
        var material = Lit(name, map ? Color.black : color, 0.3f, 0f, map);
        // Without an emissive flag URP switches the glow off again. "Realtime" keeps
        // it out of the light bake, where area lights already do the work.
        material.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeDirectEmission;
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", color * strength);
        if (map != null)
        {
            material.SetTexture("_EmissionMap", map);
        }
        return material;
    }

    static Material SeeThrough(string name, Color color, float smoothness)
    {
        var material = Lit(name, color, smoothness, 0f);
        material.SetFloat("_Surface", 1f);
        material.SetFloat("_Blend", 0f);
        material.SetFloat("_BlendModePreserveSpecular", 1f);
        material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.One);
        material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        material.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
        material.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        material.SetFloat("_ZWrite", 0f);
        material.SetOverrideTag("RenderType", "Transparent");
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.EnableKeyword("_ALPHAPREMULTIPLY_ON");
        material.SetShaderPassEnabled("ShadowCaster", false);
        material.SetShaderPassEnabled("DepthOnly", false);
        material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        return material;
    }

    // A scanned surface from Poly Haven, with its roughness and normal detail.
    static Material Scan(string name, string scan, Color tint, float tileMetres, float smoothnessScale, float bump)
    {
        var folder = $"{Scans}/{scan}/{scan}";
        var material = Lit(name, tint, smoothnessScale, 0f, AssetDatabase.LoadAssetAtPath<Texture2D>(folder + "_diffuse.jpg"), tileMetres);
        var mask = PackMask(folder + "_arm.jpg", null, $"{TextureFolder}/{scan}_mask.png", true);
        material.SetTexture("_MetallicGlossMap", mask);
        material.EnableKeyword("_METALLICSPECGLOSSMAP");
        material.SetFloat("_GlossMapScale", smoothnessScale);
        Normal(material, scan, tileMetres, bump, false);
        return material;
    }

    static void Normal(Material material, string scan, float tileMetres, float strength, bool setTiling = true)
    {
        material.SetTexture("_BumpMap", AssetDatabase.LoadAssetAtPath<Texture2D>($"{Scans}/{scan}/{scan}_nor_gl.jpg"));
        material.SetFloat("_BumpScale", strength);
        material.EnableKeyword("_NORMALMAP");
        if (setTiling)
        {
            material.SetTextureScale("_BaseMap", Vector2.one / tileMetres);
        }
    }

    // URP reads metallic from red and smoothness from alpha. Scans ship roughness
    // (alone, or in the green channel of an "arm" map), so convert once.
    public static Texture2D PackMask(string roughnessPath, string metalPath, string savePath, bool isArm)
    {
        var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(savePath);
        if (existing != null)
        {
            return existing;
        }
        var rough = Pixels(AssetDatabase.LoadAssetAtPath<Texture2D>(roughnessPath), out var width, out var height);
        var metal = metalPath == null ? null : Pixels(AssetDatabase.LoadAssetAtPath<Texture2D>(metalPath), out _, out _, width, height);
        var output = new Color[rough.Length];
        for (var i = 0; i < output.Length; i++)
        {
            var roughness = isArm ? rough[i].g : rough[i].r;
            var metallic = metal != null ? metal[i].r : isArm ? rough[i].b : 0f;
            output[i] = new Color(metallic, 0f, 0f, 1f - roughness);
        }
        return SavePng(output, width, height, savePath, false, true);
    }

    // Leaves and hair ship colour and outline as two files; URP wants the outline in alpha.
    public static Texture2D PackAlpha(string colorPath, string alphaPath, string savePath)
    {
        var existing = AssetDatabase.LoadAssetAtPath<Texture2D>(savePath);
        if (existing != null)
        {
            return existing;
        }
        var color = Pixels(AssetDatabase.LoadAssetAtPath<Texture2D>(colorPath), out var width, out var height);
        var alpha = Pixels(AssetDatabase.LoadAssetAtPath<Texture2D>(alphaPath), out _, out _, width, height);
        for (var i = 0; i < color.Length; i++)
        {
            var c = color[i].gamma;
            color[i] = new Color(c.r, c.g, c.b, alpha[i].r);
        }
        return SavePng(color, width, height, savePath, true, true);
    }

    // Hard-edged transparency. Both sides of a leaf or a lock of hair stay visible.
    public static void Cutout(Material material, float cutoff, bool doubleSided)
    {
        material.SetFloat("_AlphaClip", 1f);
        material.SetFloat("_Cutoff", cutoff);
        material.SetFloat("_AlphaToMask", 1f);
        material.SetFloat("_Cull", doubleSided ? 0f : 2f);
        material.doubleSidedGI = doubleSided;
        material.EnableKeyword("_ALPHATEST_ON");
        material.SetOverrideTag("RenderType", "TransparentCutout");
        material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
        EditorUtility.SetDirty(material);
    }

    static Color[] Pixels(Texture2D source, out int width, out int height, int forceWidth = 0, int forceHeight = 0)
    {
        width = forceWidth > 0 ? forceWidth : Mathf.Min(1024, source.width);
        height = forceHeight > 0 ? forceHeight : Mathf.Min(1024, source.height);
        var target = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
        Graphics.Blit(source, target);
        var previous = RenderTexture.active;
        RenderTexture.active = target;
        var copy = new Texture2D(width, height, TextureFormat.RGBAFloat, false, true);
        copy.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(target);
        var pixels = copy.GetPixels();
        Object.DestroyImmediate(copy);
        return pixels;
    }

    public static Texture2D SavePng(Color[] pixels, int width, int height, string path, bool color, bool alpha = false)
    {
        var texture = new Texture2D(width, height, alpha ? TextureFormat.RGBA32 : TextureFormat.RGB24, false, !color);
        texture.SetPixels(pixels);
        File.WriteAllBytes(path, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.sRGBTexture = color;
        importer.anisoLevel = 8;
        importer.wrapMode = TextureWrapMode.Repeat;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    // Four twigs full of leaves, each in its own green, on one sheet.
    static Texture2D LeafCards()
    {
        const string path = "Assets/Office/Textures/leaf_cards.png";
        var made = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (made != null)
        {
            return made;
        }
        const int size = 1024, half = size / 2;
        var random = new System.Random(11);
        float Pick(float from, float to) => Mathf.Lerp(from, to, (float)random.NextDouble());
        var greens = new[] { new Color(.20f, .33f, .11f), new Color(.27f, .41f, .14f), new Color(.35f, .46f, .17f), new Color(.17f, .30f, .13f) };
        var pixels = new Color[size * size];
        for (var i = 0; i < pixels.Length; i++)
        {
            var c = greens[(i % size < half ? 0 : 1) + (i / size < half ? 0 : 2)];
            pixels[i] = new Color(c.r, c.g, c.b, 0f);
        }
        for (var tile = 0; tile < 4; tile++)
        {
            var middle = new Vector2((tile % 2 + .5f) * half, (tile / 2 + .5f) * half);
            for (var n = 0; n < 150; n++)
            {
                // From the outside to the front, the later ones lighter.
                var turn = Pick(0f, Mathf.PI * 2f);
                var at = middle + new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * (Mathf.Sqrt(Pick(0f, 1f)) * half * .37f);
                var way = turn + Pick(-.9f, .9f);
                var along = new Vector2(Mathf.Cos(way), Mathf.Sin(way));
                var across = new Vector2(-along.y, along.x);
                float length = Pick(26f, 44f), wide = length * Pick(.36f, .5f);
                var tone = greens[tile] * (Mathf.Lerp(.6f, 1.25f, n / 150f) * Pick(.85f, 1.15f));
                var reach = Mathf.CeilToInt(length) + 1;
                for (var y = -reach; y <= reach; y++)
                {
                    for (var x = -reach; x <= reach; x++)
                    {
                        var u = Vector2.Dot(new Vector2(x, y), along) / length;
                        var v = Vector2.Dot(new Vector2(x, y), across) / wide;
                        if (Mathf.Abs(u) > 1f || Mathf.Abs(v) > (1f - u * u) * (1f - .35f * u))
                        {
                            continue;
                        }
                        var px = Mathf.Clamp((int)at.x + x, tile % 2 * half + 2, (tile % 2 + 1) * half - 3);
                        var py = Mathf.Clamp((int)at.y + y, tile / 2 * half + 2, (tile / 2 + 1) * half - 3);
                        var shade = tone * (Mathf.Abs(v) < .07f ? 1.25f : v > 0f ? 1.06f : .9f);
                        pixels[py * size + px] = new Color(shade.r, shade.g, shade.b, 1f);
                    }
                }
            }
        }
        SavePng(pixels, size, size, path, true, true);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.mipMapsPreserveCoverage = true;
        importer.alphaTestReferenceValue = 0.4f;
        importer.wrapMode = TextureWrapMode.Clamp;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    // White stone with soft grey veins. Each slab mirrors its neighbour, the way
    // stone is laid in good hotels.
    static Texture2D MarbleSlab()
    {
        const int size = 1024;
        var pixels = new Color[size * size];
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var u = x / (float)size;
                var v = y / (float)size;
                // Veins run diagonally, wander a little, and fade in and out.
                var along = u * 0.8f + v * 0.6f;
                var across = v * 0.8f - u * 0.6f + 2f;
                var bend = (Cloud(along * 2.5f + 3f, across * 2.5f + 9f) - 0.5f) * 0.55f;
                var broad = 1f - Mathf.Abs(Cloud(along * 0.9f + 11f, (across + bend) * 3.2f) * 2f - 1f) * 1.6f;
                var fine = 1f - Mathf.Abs(Cloud(along * 1.6f + 31f, (across + bend * 1.4f) * 7f + 5f) * 2f - 1f) * 1.6f;
                var strength = Mathf.SmoothStep(0f, 1f, Cloud(u * 2.4f + 41f, v * 2.4f + 7f) * 2.2f - 0.6f);
                var vein = (0.13f * Mathf.Pow(Mathf.Clamp01(broad), 22f) + 0.035f * Mathf.Pow(Mathf.Clamp01(broad), 4f)) * strength + 0.045f * Mathf.Pow(Mathf.Clamp01(fine), 26f);
                var tone = 0.925f + 0.035f * (Cloud(u * 4f, v * 4f) - 0.5f) - vein;
                if (x < 2 || y < 2)
                {
                    tone = 0.7f;
                }
                pixels[y * size + x] = new Color(tone, tone * 0.995f, tone * 0.98f);
            }
        }
        var path = $"{TextureFolder}/marble.png";
        SavePng(pixels, size, size, path, true);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.wrapMode = TextureWrapMode.Mirror;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    static float Cloud(float x, float y)
    {
        var sum = 0f;
        for (var i = 0; i < 5; i++)
        {
            sum += Mathf.PerlinNoise(x * (1 << i) + i * 17f, y * (1 << i) + i * 5f) / (2 << i);
        }
        return sum;
    }

    // Pale floor slabs with fine stone chips, 1.5 m each.
    static Texture2D TerrazzoTile()
    {
        const int size = 1024;
        var random = new System.Random(3);
        var pixels = new Color[size * size];
        for (var i = 0; i < pixels.Length; i++)
        {
            pixels[i] = new Color(0.83f, 0.825f, 0.805f) * (0.99f + 0.02f * (float)random.NextDouble());
        }
        var chips = new[] { new Color(0.9f, 0.895f, 0.88f), new Color(0.7f, 0.695f, 0.68f), new Color(0.79f, 0.755f, 0.71f), new Color(0.87f, 0.87f, 0.86f), new Color(0.75f, 0.745f, 0.73f) };
        for (var i = 0; i < 9000; i++)
        {
            var cx = random.Next(size);
            var cy = random.Next(size);
            var rx = 0.9f + (float)random.NextDouble() * (i % 12 == 0 ? 4.5f : 1.8f);
            var ry = rx * (0.5f + 0.5f * (float)random.NextDouble());
            var turn = (float)random.NextDouble() * Mathf.PI;
            var chip = chips[random.Next(chips.Length)];
            var reach = Mathf.CeilToInt(rx);
            for (var y = -reach; y <= reach; y++)
            {
                for (var x = -reach; x <= reach; x++)
                {
                    var u = (x * Mathf.Cos(turn) + y * Mathf.Sin(turn)) / rx;
                    var v = (y * Mathf.Cos(turn) - x * Mathf.Sin(turn)) / ry;
                    if (u * u + v * v < 1f)
                    {
                        pixels[(cy + y + size) % size * size + (cx + x + size) % size] = chip;
                    }
                }
            }
        }
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                if (x % 512 < 2 || y % 512 < 2)
                {
                    pixels[y * size + x] = new Color(0.64f, 0.635f, 0.62f);
                }
            }
        }
        return SavePng(pixels, size, size, $"{TextureFolder}/terrazzo.png", true);
    }

    // Floorboards cut from the oak scan: 19 cm wide, staggered, each a little different.
    static Texture2D Planks()
    {
        const int size = 2048;
        const int board = 128;
        var wood = Pixels(AssetDatabase.LoadAssetAtPath<Texture2D>($"{Scans}/grey_oak_veneer_01/grey_oak_veneer_01_diffuse.jpg"), out var width, out var height);
        var random = new System.Random(9);
        var pixels = new Color[size * size];
        for (var row = 0; row < size / board; row++)
        {
            var shift = random.Next(size);
            for (var half = 0; half < 2; half++)
            {
                var ox = random.Next(width);
                var oy = random.Next(height);
                var tone = 0.98f + 0.09f * (float)random.NextDouble();
                for (var y = 0; y < board; y++)
                {
                    for (var x = 0; x < size / 2; x++)
                    {
                        // The scan's grain runs along V, the boards along U.
                        var c = wood[(oy + x) % height * width + (ox + y) % width].gamma;
                        var seam = y < 2 || x < 2 ? 0.72f : 1f;
                        pixels[(row * board + y) * size + (shift + half * size / 2 + x) % size] = c * (tone * seam);
                    }
                }
            }
        }
        return SavePng(pixels, size, size, $"{TextureFolder}/planks.png", true);
    }
}
