using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Opt-in player smoke test. Normal game launches do not create this component.
public class OfficeSmokeTest : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void StartIfRequested()
    {
        if (!Environment.GetCommandLineArgs().Contains("--office-smoke")) return;
        new GameObject("Office smoke test").AddComponent<OfficeSmokeTest>();
    }

    IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(5);
        var floor = FindAnyObjectByType<OfficeFloor>();
        var city = GameObject.Find("Living City");
        var valid = floor != null && city != null && Camera.main != null;
        Debug.Log($"Office smoke test: floor={floor != null}, city={city != null}, camera={Camera.main != null}");
        var path = Environment.GetCommandLineArgs().FirstOrDefault(a => a.StartsWith("--office-screenshot="));
        if (path != null && valid)
        {
            Capture(Camera.main, path.Substring("--office-screenshot=".Length));
        }
        Application.Quit(valid ? 0 : 1);
    }

    static void Capture(Camera camera, string path)
    {
        var target = RenderTexture.GetTemporary(1600, 900, 24, RenderTextureFormat.ARGB32);
        var previous = RenderTexture.active;
        Texture2D image = null;
        try
        {
            var request = new UniversalRenderPipeline.SingleCameraRequest { destination = target };
            if (!RenderPipeline.SupportsRenderRequest(camera, request)) return;
            RenderPipeline.SubmitRenderRequest(camera, request);
            RenderTexture.active = target;
            image = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            image.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
            image.Apply();
            File.WriteAllBytes(path, image.EncodeToPNG());
        }
        finally
        {
            RenderTexture.active = previous;
            if (image != null) Destroy(image);
            RenderTexture.ReleaseTemporary(target);
        }
    }
}
