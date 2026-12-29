using System.Collections.Generic;
using UnityEngine;

// Frames on a wall that show the latest photos the boss took with the phone, the newest first.
public class PhotoWall : MonoBehaviour
{
    [SerializeField] PhonePhoto phone;
    [SerializeField] Renderer[] pictures;   // one per frame, newest first; hidden while empty
    [SerializeField] int longest = 512;     // longest side of a copy, in pixels

    readonly List<Texture2D> shots = new List<Texture2D>();

    void OnEnable() => phone.Taken += Add;

    void OnDisable() => phone.Taken -= Add;

    void Start() => Show();

    void OnDestroy()
    {
        foreach (var shot in shots)
        {
            Destroy(shot);
        }
        shots.Clear();
    }

    void Add()
    {
        // The phone destroys its own last photo on the next shot, so the wall keeps a small copy.
        var scale = Mathf.Min(1f, longest / (float)Mathf.Max(phone.Last.width, phone.Last.height));
        var width = Mathf.Max(1, Mathf.RoundToInt(phone.Last.width * scale));
        var height = Mathf.Max(1, Mathf.RoundToInt(phone.Last.height * scale));
        var small = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
        Graphics.Blit(phone.Last, small);
        var previous = RenderTexture.active;
        RenderTexture.active = small;
        var copy = new Texture2D(width, height, TextureFormat.RGB24, false);
        copy.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        copy.Apply();
        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(small);
        shots.Insert(0, copy);
        Show();
        while (shots.Count > pictures.Length)
        {
            var old = shots[shots.Count - 1];
            shots.RemoveAt(shots.Count - 1);
            Destroy(old);
        }
    }

    void Show()
    {
        for (var i = 0; i < pictures.Length; i++)
        {
            var has = i < shots.Count;
            pictures[i].enabled = has;
            if (has)
            {
                pictures[i].material.mainTexture = shots[i];
            }
        }
    }
}
