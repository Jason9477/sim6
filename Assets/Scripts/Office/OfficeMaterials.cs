using UnityEngine;

// Resource references keep the runtime shaders available in player builds.
public static class OfficeMaterials
{
    public static Material Lit()
    {
        var material = new Material(Resources.Load<Material>("OfficeRuntimeLit"));
        material.SetColor("_BaseColor", Color.white);
        material.SetFloat("_Metallic", 0f);
        material.SetFloat("_Smoothness", 0.36f);
        material.enableInstancing = true;
        return material;
    }

    public static Material Unlit()
    {
        var material = new Material(Resources.Load<Material>("OfficeRuntimeUnlit"));
        material.SetColor("_BaseColor", Color.white);
        return material;
    }
}
