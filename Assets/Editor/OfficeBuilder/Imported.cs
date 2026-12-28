using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Gives the downloaded people and props proper URP materials: roughness, metal,
// normal detail, and see-through edges on leaves and hair.
public static class Imported
{
    const string PropFolder = "Assets/ThirdParty/PolyHaven/Models";
    const string PeopleFolder = "Assets/ThirdParty/Rocketbox/People";
    const string TextureFolder = "Assets/Office/Textures/Props";

    static readonly string[] UsedProps =
    {
        "pachira_aquatica_01", "calathea_orbifolia_01", "korean_fire_extinguisher_01"
    };

    public static void Build()
    {
        Directory.CreateDirectory("Assets/Office/Materials/Props");
        Directory.CreateDirectory("Assets/Office/Materials/People");
        Directory.CreateDirectory(TextureFolder);
        foreach (var id in UsedProps)
        {
            Remap($"{PropFolder}/{id}/{id}.fbx", material => PropMaterial(id, material));
        }
        People();
    }

    public static void People()
    {
        Directory.CreateDirectory("Assets/Office/Materials/People");
        foreach (var folder in AssetDatabase.GetSubFolders(PeopleFolder))
        {
            Remap($"{folder}/{Path.GetFileName(folder)}.fbx", material => PersonMaterial(folder, material));
        }
    }

    static void Remap(string modelPath, System.Func<string, Material> convert)
    {
        var importer = (ModelImporter)AssetImporter.GetAtPath(modelPath);
        var used = importer.GetExternalObjectMap();
        // Materials that were replaced before are no longer inside the model.
        var names = AssetDatabase.LoadAllAssetsAtPath(modelPath).OfType<Material>().Select(m => m.name)
            .Union(used.Keys.Where(key => key.type == typeof(Material)).Select(key => key.name)).ToArray();
        var changed = false;
        foreach (var name in names)
        {
            var place = new AssetImporter.SourceAssetIdentifier(typeof(Material), name);
            var material = convert(name);
            if (material != null && (!used.TryGetValue(place, out var now) || now != material))
            {
                importer.AddRemap(place, material);
                changed = true;
            }
        }
        if (changed)
        {
            importer.SaveAndReimport();
        }
    }

    static Material PropMaterial(string id, string source)
    {
        if (source.EndsWith("_glass"))
        {
            return Mats.Glass;
        }
        var files = Directory.GetFiles($"{PropFolder}/{id}", "*", SearchOption.AllDirectories).Where(f => !f.EndsWith(".meta")).ToArray();
        var prefix = Find(files, source, "diff") != null ? source : id;
        var color = Find(files, prefix, "diff");
        if (color == null)
        {
            return null;
        }

        var alpha = Find(files, prefix, "alpha");
        var map = alpha == null
            ? AssetDatabase.LoadAssetAtPath<Texture2D>(color)
            : Mats.PackAlpha(color, alpha, $"{TextureFolder}/{prefix}_cutout.png");
        var material = Mats.Lit("Props/" + source.Replace(' ', '_'), Color.white, 0.3f, 0f, map);
        SetNormal(material, Find(files, prefix, "nor_gl"), 1f);

        var rough = Find(files, prefix, "rough") ?? Find(files, prefix, "roughness");
        if (rough != null)
        {
            var metal = Find(files, prefix, "metal") ?? Find(files, prefix, "metallic");
            material.SetTexture("_MetallicGlossMap", Mats.PackMask(rough, metal, $"{TextureFolder}/{prefix}_mask.png", false));
            material.EnableKeyword("_METALLICSPECGLOSSMAP");
            material.SetFloat("_GlossMapScale", 0.9f);
            // Leaves have a soft sheen; at full strength they turn white under the ceiling panels.
            material.SetFloat("_Smoothness", prefix.Contains("leaves") || prefix.Contains("calathea") ? 0.45f : 0.9f);
        }
        if (alpha != null)
        {
            Mats.Cutout(material, 0.45f, true);
        }
        if (source == "modern_ceiling_globe")
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", new Color(1f, 0.82f, 0.58f) * 2.2f);
        }
        return material;
    }

    static Material PersonMaterial(string folder, string source)
    {
        var path = $"{folder}/Textures/{source}_color.tga";
        var map = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (map == null)
        {
            path = $"{folder}/Textures/{source}_opacity_color.tga";
            map = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
        if (map == null)
        {
            return null;
        }
        var isHead = source.EndsWith("_head");
        var isHair = source.EndsWith("_opacity");
        var material = Mats.Lit("People/" + source, Color.white, isHead ? 0.36f : isHair ? 0.16f : 0.2f, 0f, map);
        SetNormal(material, $"{folder}/Textures/{source}_normal.tga", 1f);
        if (isHair)
        {
            // Flat hair cards mirror the sky, which turns black hair grey, so they reflect nothing.
            material.SetFloat("_WorkflowMode", 0f);
            material.EnableKeyword("_SPECULAR_SETUP");
            material.SetColor("_SpecColor", Color.black);
            material.SetFloat("_Smoothness", 0f);
        }
        else
        {
            SetShine(material, folder, source, isHead ? 0.42f : 0.3f);
        }
        if (path.Contains("opacity"))
        {
            Mats.Cutout(material, source.EndsWith("_glasses") ? 0.25f : 0.38f, true);
            if (isHair)
            {
                material.SetFloat("_EnvironmentReflections", 0f);
                material.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
                material.SetFloat("_SpecularHighlights", 0f);
                material.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            }
        }
        return material;
    }

    // The same person's material in other colors: purple clothes turn blue, black hair turns brown.
    public static Material Recolored(string folder, Material original)
    {
        const string textures = "Assets/Office/Textures/People";
        Directory.CreateDirectory(textures);
        var target = $"{textures}/{original.name}_blue.png";
        if (!File.Exists(target))
        {
            var isHair = original.name.EndsWith("_opacity");
            var hair = isHair ? 1f : original.name.EndsWith("_head") ? 0.8f : 0f;
            Convert($"{folder}/Textures/{original.name}{(File.Exists($"{folder}/Textures/{original.name}_color.tga") ? "" : "_opacity")}_color.tga",
                target, 1, isHair, color => Recolor(color, hair));
        }
        var path = $"Assets/Office/Materials/People/{original.name}_blue.mat";
        AssetDatabase.DeleteAsset(path);
        var material = new Material(original);
        material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(target));
        AssetDatabase.CreateAsset(material, path);
        return material;
    }

    // Saves a changed copy of a plain TGA picture. every: 2 keeps a quarter of the pixels.
    static void Convert(string source, string target, int every, bool cutout, System.Func<Color, Color> change, string beside = null)
    {
        var other = beside != null ? File.ReadAllBytes(beside) : null;
        Directory.CreateDirectory(Path.GetDirectoryName(target));
        var file = File.ReadAllBytes(source);
        // A header, then blue, green, red (and alpha), bottom row first.
        var width = file[12] | file[13] << 8;
        var height = file[14] | file[15] << 8;
        var size = file[16] / 8;
        if (file[2] != 2)
        {
            throw new System.InvalidOperationException($"{source}: only uncompressed pictures can be changed.");
        }
        var picture = new Texture2D(width / every, height / every, TextureFormat.RGBA32, false);
        var pixels = new Color[picture.width * picture.height];
        for (var i = 0; i < pixels.Length; i++)
        {
            var at = 18 + file[0] + (i / picture.width * every * width + i % picture.width * every) * size;
            var color = change(new Color32(file[at + 2], file[at + 1], file[at], size == 4 ? file[at + 3] : (byte)255));
            if (other != null)
            {
                // Dark parts of the other picture, such as the hair painted on a head, become black.
                color *= Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.12f, 0.27f, Mathf.Max(other[at], other[at + 1], other[at + 2]) / 255f));
            }
            pixels[i] = color;
        }
        picture.SetPixels(pixels);
        File.WriteAllBytes(target, picture.EncodeToPNG());
        Object.DestroyImmediate(picture);
        AssetDatabase.ImportAsset(target);
        var importer = (TextureImporter)AssetImporter.GetAtPath(target);
        importer.alphaIsTransparency = cutout;
        importer.maxTextureSize = 2048;
        importer.anisoLevel = 8;
        importer.SaveAndReimport();
    }

    // Skin shines a little, hair and the inside of the mouth do not: the model's own picture says where.
    static void SetShine(Material material, string folder, string name, float smoothness)
    {
        var source = $"{folder}/Textures/{name}_specular.tga";
        if (!File.Exists(source))
        {
            return;
        }
        var target = $"Assets/Office/Textures/People/{name}_shine.png";
        if (!File.Exists(target))
        {
            Convert(source, target, 2, false, color =>
            {
                color.a = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.03f, 0.16f, color.maxColorComponent));
                return color;
            }, name.EndsWith("_head") ? $"{folder}/Textures/{name}_color.tga" : null);
        }
        material.SetFloat("_WorkflowMode", 0f);
        material.EnableKeyword("_SPECULAR_SETUP");
        material.SetTexture("_SpecGlossMap", AssetDatabase.LoadAssetAtPath<Texture2D>(target));
        material.EnableKeyword("_METALLICSPECGLOSSMAP");
        material.SetFloat("_Smoothness", smoothness);
    }

    static Color Recolor(Color color, float hair)
    {
        Color.RGBToHSV(color, out var hue, out var strength, out var bright);
        var clothes = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.14f, 0.3f, strength)) * (hue > 0.7f && hue < 0.93f ? 1f : 0f);
        var blue = Color.HSVToRGB(0.585f, strength * 0.62f, Mathf.Clamp01(bright * 1.15f));
        var dark = hair * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.16f, 0.42f, bright)));
        var brown = new Color(bright * 2.5f + 0.09f, bright * 1.6f + 0.045f, bright * 1f + 0.02f);
        var result = Color.Lerp(Color.Lerp(color, blue, clothes), brown, dark);
        result.a = color.a;
        return result;
    }

    static void SetNormal(Material material, string path, float strength)
    {
        var normal = path == null ? null : AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (normal != null)
        {
            material.SetTexture("_BumpMap", normal);
            material.SetFloat("_BumpScale", strength);
            material.EnableKeyword("_NORMALMAP");
        }
    }

    static string Find(IEnumerable<string> files, string prefix, string kind)
    {
        return files.FirstOrDefault(f => Path.GetFileName(f).StartsWith($"{prefix}_{kind}_1k."))?.Replace('\\', '/');
    }
}
