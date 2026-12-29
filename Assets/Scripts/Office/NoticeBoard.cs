using System.Threading.Tasks;
using TMPro;
using UnityEngine;

// A pin board in the snack room: up to eight paper notes with what goes on in the office, newest first.
// Asks the server every 30 seconds. Keeps what it has when the server is off.
public class NoticeBoard : MonoBehaviour
{
    static readonly Color[] Paper =
    {
        new Color(1f, 0.95f, 0.7f),
        new Color(0.78f, 0.9f, 1f),
        new Color(0.8f, 0.96f, 0.84f),
        new Color(1f, 0.84f, 0.88f),
        new Color(0.88f, 0.84f, 1f),
        new Color(1f, 0.9f, 0.8f),
        new Color(0.9f, 0.95f, 0.97f),
        new Color(0.96f, 0.96f, 0.9f),
    };
    static readonly int Tint = Shader.PropertyToID("_BaseColor");
    const int Seconds = 30;
    const int Most = 8;
    const int Words = 90;

    [SerializeField] OfficeServer server;
    [SerializeField] Renderer[] papers;   // one per note, in the same order as notes
    [SerializeField] TMP_Text[] notes;

    readonly MaterialPropertyBlock block = new MaterialPropertyBlock();

    async void Start()
    {
        for (var i = 0; i < notes.Length; i++)
        {
            notes[i].font = OfficeFonts.Text;
            notes[i].color = ScreenLook.Ink;
            block.SetColor(Tint, Paper[i % Paper.Length]);
            papers[i].SetPropertyBlock(block);
        }
        while (this != null)
        {
            await Refresh();
            await Task.Delay(Seconds * 1000);
        }
    }

    async Task Refresh()
    {
        var lines = await server.Life();
        if (this == null || lines == null)
        {
            return;
        }
        var count = Mathf.Min(lines.Length, Most, notes.Length);
        for (var i = 0; i < notes.Length; i++)
        {
            var on = i < count;
            notes[i].gameObject.SetActive(on);
            papers[i].gameObject.SetActive(on);
            if (on)
            {
                var line = lines[i];
                notes[i].text = "<b>" + line.who + "</b>\n" + StatusText.Short(line.text, Words)
                    + "\n<color=" + ScreenLook.SoftHex + "><size=70%>" + line.day + "</size></color>";
            }
        }
    }
}
