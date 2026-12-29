using System.Collections.Generic;
using UnityEngine;

// Frames on a wall that show the latest photos the boss took with the phone, the newest first.
public class PhotoWall : MonoBehaviour
{
    [SerializeField] PhonePhoto phone;
    [SerializeField] Renderer[] pictures;   // one per frame, newest first; hidden while empty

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
        // The phone destroys its own last photo on the next shot, so the wall keeps a copy.
        var copy = new Texture2D(phone.Last.width, phone.Last.height, TextureFormat.RGB24, false);
        Graphics.CopyTexture(phone.Last, copy);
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
