using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// The boss's desk lamp: a round foot, a thin post, and a flat arm with a strip of light under it.
public static class DeskLampBuilder
{
    static readonly Color Warm = new Color(1f, 0.8f, 0.56f);

    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    // top: the desk top it stands on.
    public static void Build(Transform top)
    {
        new Piece("BossLamp")
            .Add(Shapes.Cylinder(0.075f, 0.012f, 48), Mats.Aluminium, V(0, 0.006f, 0))
            .Rod(Mats.Aluminium, V(0, 0.01f, 0), V(0, 0.42f, 0), 0.006f, 20)
            .Box(Mats.Aluminium, V(0, 0.42f, -0.17f), V(0.026f, 0.01f, 0.38f), 0.004f)
            .Save(false, false);
        var glow = Mats.Glow("LampStrip", Warm, 3f);
        glow.SetColor("_BaseColor", new Color(0.9f, 0.89f, 0.86f));     // white while it is off
        AssetDatabase.SaveAssetIfDirty(glow);
        new Piece("BossLampStrip").Box(glow, V(0, 0.4145f, -0.2f), V(0.018f, 0.003f, 0.3f), 0.001f).Save(false, false);

        var lamp = SitStandDeskBuilder.Put("BossLamp", top, V(-1.1f, 0, 0.4f), -74f);
        lamp.name = "Lamp";
        SitStandDeskBuilder.Trigger(lamp, V(0, 0.2f, 0), V(0.17f, 0.42f, 0.17f));
        SitStandDeskBuilder.Trigger(lamp, V(0, 0.415f, -0.17f), V(0.08f, 0.07f, 0.42f));
        var strip = SitStandDeskBuilder.Put("BossLampStrip", lamp.transform, Vector3.zero);

        // Live, small and without shadows: it only has to reach the desk.
        var bulb = new GameObject("Bulb").AddComponent<Light>();
        bulb.gameObject.AddComponent<UniversalAdditionalLightData>();
        bulb.transform.SetParent(lamp.transform, false);
        bulb.transform.SetLocalPositionAndRotation(V(0, 0.405f, -0.2f), Quaternion.Euler(90, 0, 0));
        bulb.type = LightType.Spot;
        bulb.color = Warm;
        bulb.intensity = 0f;
        bulb.spotAngle = 125f;
        bulb.innerSpotAngle = 40f;
        bulb.range = 0.9f;
        bulb.shadows = LightShadows.None;
        bulb.lightmapBakeType = LightmapBakeType.Realtime;
        Wire.Set(lamp.AddComponent<DeskLamp>(), ("title", "Desk Lamp"), ("bulb", bulb), ("strip", strip.GetComponent<MeshRenderer>()), ("click", Life.Sound(lamp, "Click", 0.35f, 4f)));
    }
}
