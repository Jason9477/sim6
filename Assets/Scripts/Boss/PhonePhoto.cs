using System;
using System.Collections;
using System.IO;
using UnityEngine;

// The boss takes a photo with the phone in hand: the interface steps aside for one frame,
// what the camera sees is saved as a PNG, and the screen flashes white.
public class PhonePhoto : MonoBehaviour
{
    [SerializeField] BossController boss;
    [SerializeField] CanvasGroup interfaces;    // everything the phone shows, left out of the picture
    [SerializeField] CanvasGroup flash;         // white, on top of everything
    [SerializeField] float flashSeconds = 0.35f;

    bool taking;
    readonly WaitForEndOfFrame frameEnd = new WaitForEndOfFrame();

    public Texture2D Last { get; private set; }
    public int Count { get; private set; }
    public event Action Taken;

    void OnDestroy() => Destroy(Last);

    public void Take()
    {
        if (taking || !boss.PhoneOut)
        {
            return;
        }
        StartCoroutine(Shoot());
    }

    IEnumerator Shoot()
    {
        taking = true;
        var shown = interfaces.alpha;
        interfaces.alpha = 0f;
        yield return frameEnd;
        var shot = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        shot.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
        shot.Apply();
        interfaces.alpha = shown;
        var folder = Path.Combine(Application.persistentDataPath, "Photos");
        Directory.CreateDirectory(folder);
        File.WriteAllBytes(Path.Combine(folder, $"Photo_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png"), shot.EncodeToPNG());
        Destroy(Last);
        Last = shot;
        Count++;
        taking = false;
        Taken?.Invoke();
        for (var time = 0f; time < flashSeconds; time += Time.unscaledDeltaTime)
        {
            flash.alpha = 1f - Mathf.SmoothStep(0f, 1f, time / flashSeconds);
            yield return null;
        }
        flash.alpha = 0f;
    }
}
