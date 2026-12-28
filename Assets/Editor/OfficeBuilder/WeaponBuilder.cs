using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// The boss's baseball bat and handgun, hung from the camera at the lower right and wired to BossWeapons.
public static class WeaponBuilder
{
    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    public static BossWeapons Build(Transform camera, BossController boss, OfficeFloor floor, LayerMask people, LayerMask blocks)
    {
        // Light ash bat, 0.84 m, handle at the origin.
        var batPrefab = new Piece("BossBat")
            .Add(Shapes.Cylinder(0.02f, 0.55f, 24, 0.03f), Mats.Oak, V(0, 0.565f, 0))
            .Add(Shapes.Cylinder(0.0145f, 0.07f, 20, 0.02f), Mats.Oak, V(0, 0.255f, 0))
            .Add(Shapes.Cylinder(0.0145f, 0.22f, 20), Mats.Black, V(0, 0.11f, 0))
            .Add(Shapes.Ball(0.0175f), Mats.Black, V(0, 0f, 0))
            .Save(false, false);

        // Matte dark pistol, 0.19 m, grip at the origin, barrel along +Z.
        var gunPrefab = new Piece("BossGun")
            .Box(Mats.Black, V(0, 0.035f, 0f), V(0.03f, 0.03f, 0.18f), 0.005f)
            .Box(Mats.Charcoal, V(0, 0f, -0.01f), V(0.03f, 0.03f, 0.13f), 0.005f)
            .Rod(Mats.Black, V(0, 0.03f, 0.07f), V(0, 0.03f, 0.095f), 0.007f)
            .Box(Mats.Charcoal, V(0, -0.06f, -0.03f), V(0.03f, 0.09f, 0.035f), 0.008f, V(-12f, 0f, 0f))
            .Box(Mats.Black, V(0, -0.024f, 0.02f), V(0.008f, 0.02f, 0.05f), 0.003f)
            .Box(Mats.Black, V(0, -0.04f, -0.03f), V(0.034f, 0.004f, 0.038f), 0.001f)
            .Box(Mats.Black, V(0, -0.06f, -0.03f), V(0.034f, 0.004f, 0.038f), 0.001f)
            .Box(Mats.Black, V(0, -0.08f, -0.03f), V(0.034f, 0.004f, 0.038f), 0.001f)
            .Save(false, false);

        var bat = Place(batPrefab, camera, V(0.3f, -0.34f, 0.55f), V(60f, 0f, -6f));
        var gun = Place(gunPrefab, camera, V(0.22f, -0.24f, 0.45f), V(0f, -3f, 0f));

        var muzzle = new GameObject("Flash").AddComponent<Light>();
        muzzle.gameObject.AddComponent<UniversalAdditionalLightData>();
        muzzle.transform.SetParent(gun, false);
        muzzle.transform.localPosition = V(0f, 0.03f, 0.1f);
        muzzle.type = LightType.Point;
        muzzle.color = new Color(1f, 0.85f, 0.6f);
        muzzle.intensity = 3f;
        muzzle.range = 1.5f;
        muzzle.shadows = LightShadows.None;
        muzzle.lightmapBakeType = LightmapBakeType.Realtime;
        muzzle.enabled = false;

        var hole = Mats.Lit("BulletHole", new Color(0.02f, 0.02f, 0.02f), 0.2f, 0f);
        var sound = camera.gameObject.AddComponent<AudioSource>();
        sound.playOnAwake = false;
        sound.spatialBlend = 0f;

        return Wire.Set(camera.gameObject.AddComponent<BossWeapons>(), ("boss", boss), ("floor", floor), ("bat", bat), ("gun", gun),
            ("flash", muzzle), ("sound", sound), ("swing", Sounds.Load("BatSwing")), ("thump", Sounds.Load("BatThump")),
            ("shot", Sounds.Load("GunShot")), ("click", Sounds.Load("GunClick")), ("people", people), ("blocks", blocks), ("hole", hole));
    }

    static Transform Place(GameObject prefab, Transform parent, Vector3 position, Vector3 rotation)
    {
        var item = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        item.transform.SetLocalPositionAndRotation(position, Quaternion.Euler(rotation));
        GameObjectUtility.SetStaticEditorFlags(item, 0);
        return item.transform;
    }
}
