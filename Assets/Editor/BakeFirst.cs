using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Play during a light bake would throw the bake away. So Play waits for it, and starts by itself.
[InitializeOnLoad]
static class BakeFirst
{
    const string Waiting = "AgentOffice.PlayAfterBake";

    static BakeFirst()
    {
        EditorApplication.playModeStateChanged += change =>
        {
            if (change == PlayModeStateChange.ExitingEditMode && Lightmapping.isRunning)
            {
                EditorApplication.isPlaying = false;
                SessionState.SetBool(Waiting, true);
                Debug.Log("The light is still being baked. The game starts by itself as soon as it is done.");
            }
        };
        Lightmapping.bakeCompleted += () => EditorApplication.delayCall += () =>
        {
            if (LightmapSettings.lightmaps.Length > 0 && !EditorApplication.isPlaying)
            {
                EditorSceneManager.SaveOpenScenes();
            }
            if (SessionState.GetBool(Waiting, false))
            {
                SessionState.EraseBool(Waiting);
                EditorApplication.EnterPlaymode();
            }
        };
    }
}
