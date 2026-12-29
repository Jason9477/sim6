using UnityEngine;

// Soft white steam rising from three grates in the street. More of it in the early morning and when it rains.
// Puffs are crossed quads, one mesh, drawn instanced. Grates out of view are skipped.
public class StreetSteam : MonoBehaviour
{
    const int Grates = 3;
    const int PerGrate = 36;
    const int Puffs = Grates * PerGrate;     // one call draws at most 1023 instances
    const float Sight = 120f;                // metres from the camera in which steam is drawn
    const float Fade = 0.2f;                 // full change in five seconds
    const float Margin = CityMap.Road / 2f + CityMap.Corner + 2f;   // keep clear of the crossings
    const float Lift = 0.01f;                // just above the asphalt
    const float Alpha = 0.5f;                // see-through, so the puffs are soft

    static readonly Color Tint = new Color(0.93f, 0.95f, 0.97f);

    readonly Vector3[] grates = new Vector3[Grates];
    readonly bool[] seen = new bool[Grates];
    readonly int[] grateOf = new int[Puffs];
    readonly Vector2[] offsets = new Vector2[Puffs];
    readonly float[] phases = new float[Puffs];
    readonly float[] rises = new float[Puffs];
    readonly float[] sizes = new float[Puffs];
    readonly float[] paces = new float[Puffs];
    readonly Matrix4x4[] matrices = new Matrix4x4[Puffs];

    Mesh mesh;
    Material material;
    RenderParams render;
    float shown;

    void Awake()
    {
        for (var g = 0; g < Grates; g++)
        {
            grates[g] = Spot(g);
        }
        for (var i = 0; i < Puffs; i++)
        {
            grateOf[i] = i / PerGrate;
            offsets[i] = Random.insideUnitCircle * 0.4f;
            phases[i] = Random.value;
            rises[i] = Random.Range(2.5f, 4f);
            sizes[i] = Random.Range(0.5f, 0.9f);
            paces[i] = Random.Range(0.08f, 0.14f);
        }

        mesh = Puff();
        material = OfficeMaterials.Unlit();
        material.enableInstancing = true;
        material.SetFloat("_Surface", 1f);
        material.SetFloat("_Blend", 0f);
        material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        material.SetFloat("_ZWrite", 0f);
        material.SetOverrideTag("RenderType", "Transparent");
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.SetShaderPassEnabled("ShadowCaster", false);
        material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
        var area = new Bounds(new Vector3(CityMap.StreetX(0) + CityMap.BlockX / 2f, CityMap.Ground + 3f, CityMap.StreetZ(0) + CityMap.BlockZ / 2f),
            new Vector3(CityMap.BlockX + 4f, 8f, CityMap.BlockZ + 4f));
        render = new RenderParams(material)
        {
            layer = gameObject.layer,
            worldBounds = area,
            shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off,
            receiveShadows = false
        };
    }

    void OnDestroy()
    {
        if (material != null) Destroy(material);
        if (mesh != null) Destroy(mesh);
    }

    void Update()
    {
        var hour = OfficeTime.Hour;
        var early = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(4.5f, 6f, hour)) * Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(8f, 10f, hour));
        var target = Mathf.Clamp01(0.25f + 0.5f * early + 0.4f * OfficeTime.Rain);
        shown = Mathf.MoveTowards(shown, target, Fade * Time.deltaTime);
        if (shown <= 0.01f) return;

        var camera = Camera.main;
        if (camera == null) return;
        var eye = camera.transform.position;
        var forward = camera.transform.forward;
        var any = false;
        for (var g = 0; g < Grates; g++)
        {
            seen[g] = CityView.Seen(grates[g], eye, forward, Sight);
            any |= seen[g];
        }
        if (!any) return;

        var colour = Tint * Mathf.Lerp(0.3f, 1f, OfficeTime.Daylight);
        colour.a = Alpha;
        material.color = colour;
        var level = Mathf.SmoothStep(0f, 1f, shown);
        var time = Time.time;
        var count = 0;
        for (var i = 0; i < Puffs; i++)
        {
            var grate = grateOf[i];
            if (!seen[grate]) continue;
            var age = Mathf.Repeat(phases[i] + time * paces[i], 1f);
            var sway = Mathf.Sin(time * 0.5f + phases[i] * 6.28f) * 0.25f * age;
            var at = new Vector3(grates[grate].x + offsets[i].x + sway, Lift + age * rises[i], grates[grate].z + offsets[i].y);
            var grow = Mathf.Lerp(0.5f, 1.5f, age) * sizes[i] * level;
            grow *= Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0f, 0.15f, age)) * Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(0.7f, 1f, age));
            matrices[count++] = Matrix4x4.TRS(at, Quaternion.identity, new Vector3(grow, grow, grow));
        }
        if (count > 0) Graphics.RenderMeshInstanced(render, mesh, 0, matrices, count);
    }

    // A grate in the road of one of the streets, away from the crossings.
    static Vector3 Spot(int index)
    {
        var street = Random.Range(0, 2);
        var lateral = Random.Range(-3f, 3f);
        var y = CityMap.Ground + Lift;
        if (index % 2 == 0)
            return new Vector3(CityMap.StreetX(street) + lateral, y, CityMap.StreetZ(0) + Random.Range(Margin, CityMap.BlockZ - Margin));
        return new Vector3(CityMap.StreetX(0) + Random.Range(Margin, CityMap.BlockX - Margin), y, CityMap.StreetZ(street) + lateral);
    }

    // Two thin crossed quads, one metre tall, base at the origin, drawn from both sides.
    static Mesh Puff()
    {
        var w = 0.5f;
        var vertices = new Vector3[]
        {
            new Vector3(-w, 0f, 0f), new Vector3(w, 0f, 0f), new Vector3(w, 1f, 0f), new Vector3(-w, 1f, 0f),
            new Vector3(0f, 0f, -w), new Vector3(0f, 0f, w), new Vector3(0f, 1f, w), new Vector3(0f, 1f, -w)
        };
        var triangles = new int[]
        {
            0, 1, 2, 0, 2, 3, 4, 5, 6, 4, 6, 7,
            0, 2, 1, 0, 3, 2, 4, 6, 5, 4, 7, 6
        };
        var result = new Mesh { name = "Steam" };
        result.vertices = vertices;
        result.triangles = triangles;
        result.RecalculateBounds();
        return result;
    }
}
