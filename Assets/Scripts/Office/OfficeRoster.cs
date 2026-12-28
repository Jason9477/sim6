using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// Read-only overview of the live feed. Opening it never starts an agent.
public class OfficeRoster : MonoBehaviour
{
    OfficeFloor floor;
    bool open;
    GUIStyle heading, text, muted;
    readonly Color ink = new Color(.77f, .84f, .88f);

    public void Initialize(OfficeFloor office) => floor = office;

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.f8Key.wasPressedThisFrame)
            open = !open;
    }

    void OnGUI()
    {
        if (floor == null) return;
        var scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
        if (scale <= 0) return;
        var matrix = GUI.matrix;
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
        if (text == null)
        {
            heading = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold };
            text = new GUIStyle(GUI.skin.label) { fontSize = 16, wordWrap = false };
            muted = new GUIStyle(text);
            muted.normal.textColor = ink;
        }
        if (!open)
        {
            GUI.Label(new Rect(18, 12, 250, 26), "F8  Team status", muted);
            GUI.matrix = matrix;
            return;
        }
        var people = floor.Everyone.Where(w => w != null && w.Info != null)
            .OrderBy(w => w == floor.Secretary ? 0 : 1)
            .ThenBy(w => w.Info.state == "waiting" || w.Info.state == "error" ? 0 : 1)
            .ThenBy(w => w.Info.seat).ToArray();
        GUI.Box(new Rect(30, 42, 1220, 636), "");
        GUI.Label(new Rect(52, 54, 750, 32), "Office  /  Team status", heading);
        GUI.Label(new Rect(895, 58, 330, 28), floor.Connected ? "Live feed  ·  F8 to close" : "Feed offline  ·  F8 to close", muted);
        var rows = Mathf.Max(7, Mathf.CeilToInt(people.Length / 2f));
        var rowHeight = Mathf.Min(79f, 558f / rows);
        for (var i = 0; i < people.Length; i++)
        {
            var info = people[i].Info;
            var x = 52 + (i / rows) * 600;
            var y = 96 + (i % rows) * rowHeight;
            GUI.Label(new Rect(x, y, 565, 23), info.name + "  ·  " +
                (people[i] == floor.Secretary ? "Office coordination" : StatusText.Words(info)), text);
            GUI.Label(new Rect(x, y + 22, 565, 22), StatusText.Short(
                string.IsNullOrEmpty(info.task) ? info.role : info.task, 65), muted);
            var detail = string.IsNullOrEmpty(info.detail) ? "" : StatusText.Short(info.detail, 42) + "  ·  ";
            GUI.Label(new Rect(x, y + 43, 565, 22), detail + StatusText.Updated(info), muted);
        }
        GUI.matrix = matrix;
    }
}
