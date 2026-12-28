using System.Collections.Generic;
using UnityEditor.Build;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

// The office uses baked lighting and conventional reflection probes. Avoid
// compiling variants for rendering features the scene does not use.
public class OfficeShaderStripping : IPreprocessShaders
{
    public int callbackOrder => 10;
    static ShaderKeyword[] unused;

    public void OnProcessShader(Shader shader, ShaderSnippetData snippet, IList<ShaderCompilerData> data)
    {
        if (!OfficePlayerBuild.Building || shader.name != "Universal Render Pipeline/Lit") return;
        if (unused == null)
        {
            var names = new[] {
                "_LIGHT_COOKIES", "_LIGHT_LAYERS", "_DBUFFER_MRT1", "_DBUFFER_MRT2", "_DBUFFER_MRT3",
                "_VOLUMETRIC_FOG", "_FOG_VOLUMETRIC", "_SCREEN_SPACE_IRRADIANCE",
                "DYNAMICLIGHTMAP_ON", "PROBE_VOLUMES_L1", "PROBE_VOLUMES_L2", "REFLECTION_PROBE_ROTATION"
            };
            unused = new ShaderKeyword[names.Length];
            for (var i = 0; i < names.Length; i++) unused[i] = new ShaderKeyword(names[i]);
        }
        for (var i = data.Count - 1; i >= 0; i--)
        {
            foreach (var keyword in unused)
            {
                if (!data[i].shaderKeywordSet.IsEnabled(keyword)) continue;
                data.RemoveAt(i);
                break;
            }
        }
    }
}
