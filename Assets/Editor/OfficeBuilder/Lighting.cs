using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Clear daylight, glowing ceiling panels, and a clean, neutral camera look. The soft light is
// baked; the sun and one spotlight per area stay live so people cast shadows.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class Lighting
{
    // Glowing ceiling panels: centre x, centre z, width, depth.
    static readonly Vector4[] Panels =
    {
        new Vector4(5.25f, 16.5f, 6f, 1.5f), new Vector4(11.25f, 16.5f, 1.5f, 6f),
        new Vector4(21.75f, 16.5f, 6f, 1.5f), new Vector4(15.75f, 16.5f, 1.5f, 6f),
        new Vector4(33.2f, 17.25f, 4.5f, 1.5f), new Vector4(29.25f, 15.75f, 1.5f, 4.5f),
        new Vector4(6f, 4.5f, 7.5f, 1.5f), new Vector4(15f, 4.5f, 1.5f, 6f),
        new Vector4(21f, 5.4f, 1.5f, 4.5f), new Vector4(25.5f, 4.5f, 0.3f, 6f),
        new Vector4(33.6f, 4.5f, 4.5f, 6f), new Vector4(29.25f, 4.5f, 0.3f, 6f),
        new Vector4(18.75f, 10.5f, 36f, 0.15f),
        new Vector4(18.75f, 0.95f, 0.6f, 0.6f), new Vector4(20.25f, 0.95f, 0.6f, 0.6f), new Vector4(21.75f, 0.95f, 0.6f, 0.6f), new Vector4(23.25f, 0.95f, 0.6f, 0.6f)
    };

    // Centre x, centre z, for the live lights that throw people's shadows.
    static readonly Vector2[] ShadowLights =
    {
        new Vector2(3.5f, 16.5f), new Vector2(7f, 16.5f), new Vector2(11.2f, 16.5f),
        new Vector2(20f, 16.5f), new Vector2(23.5f, 16.5f), new Vector2(15.8f, 16.5f),
        new Vector2(33.2f, 16.8f), new Vector2(29.3f, 15f),
        new Vector2(5f, 10.5f), new Vector2(14.5f, 10.5f), new Vector2(27f, 10.5f),
        new Vector2(6f, 4.5f), new Vector2(15f, 4.5f), new Vector2(21f, 5.4f), new Vector2(31.5f, 4.5f)
    };

    static readonly (string name, Vector3 center, Vector3 size)[] ReflectionRooms =
    {
        ("Work Room A", new Vector3(6.75f, 1.8f, 16.5f), new Vector3(13.5f, 3.6f, 9f)),
        ("Work Room B", new Vector3(20.25f, 1.8f, 16.5f), new Vector3(13.5f, 3.6f, 9f)),
        ("Boss Office", new Vector3(32.25f, 1.8f, 16.5f), new Vector3(10.5f, 3.6f, 9f)),
        ("Corridor", new Vector3(13.5f, 1.8f, 10.5f), new Vector3(27f, 3.6f, 3f)),
        ("Meeting Room", new Vector3(6f, 1.8f, 4.5f), new Vector3(12f, 3.6f, 9f)),
        ("Snack Room", new Vector3(15f, 1.8f, 4.5f), new Vector3(6f, 3.6f, 9f)),
        ("Bathroom", new Vector3(21f, 1.7f, 5.4f), new Vector3(6f, 3.6f, 7.2f)),
        ("Storage", new Vector3(25.5f, 1.8f, 4.5f), new Vector3(3f, 3.6f, 9f)),
        ("Reception", new Vector3(32.25f, 1.8f, 6f), new Vector3(10.5f, 3.6f, 12f))
    };

    public static void Build(Transform root)
    {
        Sky();
        var sun = NewLight(root, "Sun", LightType.Directional, new Color(1f, 0.965f, 0.9f), 3f, LightmapBakeType.Mixed);
        sun.transform.rotation = Quaternion.Euler(40f, 152f, 0f);
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = 1f;
        RenderSettings.sun = sun;

        var panels = new GameObject("Ceiling Panels").transform;
        panels.SetParent(root, false);
        var made = new Dictionary<string, GameObject>();
        foreach (var p in Panels)
        {
            var id = $"LightPanel{p.z * 100:0}x{p.w * 100:0}";
            var piece = new Piece(id);
            piece.Box(Mats.LightPanel, Vector3.zero, new Vector3(p.z, 0.012f, p.w), 0f);
            const float edge = 0.012f;
            piece.Box(Mats.White, new Vector3(0, 0, p.w / 2 + edge / 2), new Vector3(p.z + edge * 2, 0.02f, edge), 0f);
            piece.Box(Mats.White, new Vector3(0, 0, -p.w / 2 - edge / 2), new Vector3(p.z + edge * 2, 0.02f, edge), 0f);
            piece.Box(Mats.White, new Vector3(p.z / 2 + edge / 2, 0, 0), new Vector3(edge, 0.02f, p.w), 0f);
            piece.Box(Mats.White, new Vector3(-p.z / 2 - edge / 2, 0, 0), new Vector3(edge, 0.02f, p.w), 0f);
            var panel = (GameObject)PrefabUtility.InstantiatePrefab(made.TryGetValue(id, out var prefab) ? prefab : made[id] = piece.Save(false, false), panels);
            panel.transform.position = new Vector3(p.x, Building.Height - 0.004f, p.y);
            GameObjectUtility.SetStaticEditorFlags(panel, StaticEditorFlags.BatchingStatic | StaticEditorFlags.ReflectionProbeStatic);
            panel.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;

            // The restrooms and the printing room have no windows, so their panels give more light.
            var inner = p.x > 18f && p.x < 27f && p.y < 9f;
            // Long strips are split, so their light stays even from end to end.
            var parts = Mathf.CeilToInt(p.z / 6f);
            for (var i = 0; i < parts; i++)
            {
                var area = NewLight(panels, "Panel Light", LightType.Rectangle, new Color(1f, 0.985f, 0.955f), (p.w < 0.5f || p.z < 0.7f ? 13f : 4.2f) * (inner ? 1.8f : 1f), LightmapBakeType.Baked);
                area.areaSize = new Vector2(p.z / parts, p.w);
                area.range = 14f;
                area.shadows = LightShadows.Soft;
                area.transform.SetPositionAndRotation(new Vector3(p.x - p.z / 2 + p.z / parts * (i + 0.5f), Building.Height - 0.03f, p.y), Quaternion.Euler(90, 0, 0));
            }
        }

        var live = new GameObject("Shadow Lights").transform;
        live.SetParent(root, false);
        live.gameObject.AddComponent<NearShadows>();
        foreach (var at in ShadowLights)
        {
            var spot = NewLight(live, "Shadow Light", LightType.Spot, new Color(1f, 0.98f, 0.95f), 5f, LightmapBakeType.Mixed);
            spot.spotAngle = 142f;
            spot.innerSpotAngle = 60f;
            spot.range = 6.5f;
            spot.shadows = LightShadows.Soft;
            spot.shadowStrength = 0.6f;
            spot.transform.SetPositionAndRotation(new Vector3(at.x, Building.Height - 0.06f, at.y), Quaternion.Euler(90, 0, 0));
        }
        var car = NewLight(live, "Elevator Light", LightType.Point, new Color(1f, 0.98f, 0.95f), 3f, LightmapBakeType.Realtime);
        car.range = 3f;
        car.transform.position = new Vector3(38.6f, 2.3f, 4.5f);

        Probes(root);
        Look(root);
        Wire.Set(root.gameObject.AddComponent<DayNight>(), ("sun", sun), ("reflections", root.GetComponentsInChildren<ReflectionProbe>()), ("view", SkyView()));
        Bake();
    }

    static Light NewLight(Transform parent, string name, LightType type, Color color, float intensity, LightmapBakeType bake)
    {
        var light = new GameObject(name).AddComponent<Light>();
        light.transform.SetParent(parent, false);
        light.type = type;
        light.color = color;
        light.intensity = intensity;
        light.lightmapBakeType = bake;
        light.gameObject.AddComponent<UniversalAdditionalLightData>();
        return light;
    }

    static void Sky()
    {
        const string path = "Assets/Office/Materials/Sky.mat";
        var sky = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (sky == null)
        {
            sky = new Material(Shader.Find("Skybox/Procedural"));
            AssetDatabase.CreateAsset(sky, path);
        }
        sky.SetFloat("_SunSize", 0.03f);
        sky.SetFloat("_AtmosphereThickness", 0.75f);
        sky.SetColor("_SkyTint", new Color(0.42f, 0.5f, 0.62f));
        sky.SetColor("_GroundColor", new Color(0.6f, 0.61f, 0.6f));
        sky.SetFloat("_Exposure", 1.5f);
        RenderSettings.skybox = sky;
        RenderSettings.ambientMode = AmbientMode.Skybox;
        RenderSettings.ambientIntensity = 1f;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 70f;
        RenderSettings.fogEndDistance = 620f;
        RenderSettings.fogColor = new Color(0.78f, 0.85f, 0.91f);
    }

    static void Probes(Transform root)
    {
        var holder = new GameObject("Light Probes");
        holder.transform.SetParent(root, false);
        var group = holder.AddComponent<LightProbeGroup>();
        var points = new List<Vector3>();
        for (var x = 0.4f; x < Building.Width; x += 1.31f)
        {
            for (var z = 0.4f; z < Building.Depth; z += 1.12f)
            {
                foreach (var y in new[] { 0.15f, 1.1f, 2f, 3.3f })
                {
                    points.Add(new Vector3(x, y, z));
                }
            }
        }
        points.AddRange(new[] { new Vector3(38.6f, 0.3f, 4.5f), new Vector3(38.6f, 2.2f, 4.5f), new Vector3(39.3f, 0.3f, 3.8f), new Vector3(39.3f, 2.2f, 5.2f) });
        group.probePositions = points.ToArray();

        foreach (var (name, center, size) in ReflectionRooms)
        {
            var probe = new GameObject("Reflections " + name).AddComponent<ReflectionProbe>();
            probe.transform.SetParent(root, false);
            probe.transform.position = center;
            probe.size = size;
            probe.boxProjection = true;
            probe.mode = ReflectionProbeMode.Baked;
            probe.resolution = name == "Bathroom" ? 512 : 256;
            probe.blendDistance = 0.1f;
            probe.nearClipPlane = 0.05f;
            probe.farClipPlane = 400f;
        }
    }

    static void Look(Transform root)
    {
        const string path = "Assets/Office/OfficeLook.asset";
        AssetDatabase.DeleteAsset(path);
        var profile = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(profile, path);

        var tone = Add<Tonemapping>(profile);
        tone.mode.Override(TonemappingMode.Neutral);
        var bloom = Add<Bloom>(profile);
        bloom.threshold.Override(1.3f);
        bloom.intensity.Override(0.16f);
        bloom.scatter.Override(0.62f);
        bloom.highQualityFiltering.Override(true);
        var color = Add<ColorAdjustments>(profile);
        color.postExposure.Override(0.5f);
        color.contrast.Override(8f);
        color.saturation.Override(4f);
        AssetDatabase.SaveAssets();

        var volume = new GameObject("Office Look").AddComponent<Volume>();
        volume.transform.SetParent(root, false);
        volume.isGlobal = true;
        volume.sharedProfile = profile;
    }

    static T Add<T>(VolumeProfile profile) where T : VolumeComponent
    {
        var component = profile.Add<T>();
        AssetDatabase.AddObjectToAsset(component, profile);
        return component;
    }

    // Call Lightmapping.BakeAsync() after this to render the soft light.
    static void Bake()
    {
        const string path = "Assets/Office/OfficeLighting.lighting";
        AssetDatabase.DeleteAsset(path);
        var settings = new LightingSettings
        {
            bakedGI = true,
            lightmapper = LightingSettings.Lightmapper.ProgressiveGPU,
            mixedBakeMode = MixedLightingMode.IndirectOnly,
            directionalityMode = LightmapsMode.CombinedDirectional,
            lightmapResolution = 18f,
            lightmapPadding = 4,
            lightmapMaxSize = 2048,
            directSampleCount = 32,
            indirectSampleCount = 224,
            environmentSampleCount = 128,
            maxBounces = 4,
            ao = true,
            aoMaxDistance = 0.25f,
            aoExponentIndirect = 1.1f
        };
        AssetDatabase.CreateAsset(settings, path);
        UnityEditor.Lightmapping.lightingSettings = settings;
    }

    // The sky people see while playing.
    static Material SkyView()
    {
        const string path = "Assets/Office/Materials/CitySky.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Office/City Sky"));
            AssetDatabase.CreateAsset(material, path);
        }
        return material;
    }
}
