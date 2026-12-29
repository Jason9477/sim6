using System.Linq;
using TMPro;
using UnityEngine;

// A local, read-only studio display. It reads the same employee state and chat
// events as the office, so refreshing a brief never starts an agent.
public class StudioBrief : MonoBehaviour
{
    OfficeFloor floor;
    string studio;
    TextMeshPro title, body, footer;
    Material backing;
    string lastMessage = "";
    float next;
    int turn, showing;
    int page;
    ChartView chart;

    public void Initialize(OfficeFloor office, string room)
    {
        floor = office;
        studio = room;
        backing = OfficeMaterials.Unlit();
        backing.color = ScreenLook.Page;
        var panel = GameObject.CreatePrimitive(PrimitiveType.Quad);
        panel.name = "Studio brief display";
        Destroy(panel.GetComponent<Collider>());
        panel.transform.SetParent(transform, false);
        panel.transform.localPosition = new Vector3(0, 0, -0.035f);
        panel.transform.localScale = new Vector3(2.28f, 1.18f, 1);
        panel.GetComponent<MeshRenderer>().sharedMaterial = backing;
        title = Words("Title", 0.46f, 0.17f, 1f, ScreenLook.Ink);
        body = Words("Brief", -0.02f, 0.76f, 0.88f, ScreenLook.Ink);
        footer = Words("Footer", -0.49f, 0.11f, 0.6f, ScreenLook.Soft);
        chart = ChartView.Make(transform, new Vector3(0f, 0.01f, -0.045f), 2.06f, 1.02f, 0.92f);
        floor.Spoken += Spoken;
        floor.Posted += Posted;
    }

    TextMeshPro Words(string label, float y, float height, float size, Color color)
    {
        var item = new GameObject(label);
        item.transform.SetParent(transform, false);
        item.transform.localPosition = new Vector3(0, y, -0.04f);
        var text = item.AddComponent<TextMeshPro>();
        text.font = OfficeFonts.Text;
        text.rectTransform.sizeDelta = new Vector2(2.08f, height);
        text.fontSize = size;
        text.color = color;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.overflowMode = TextOverflowModes.Truncate;
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.enableAutoSizing = true;
        text.fontSizeMin = size * 0.6f;
        text.fontSizeMax = size;
        item.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return text;
    }

    void Spoken(AgentMessage message)
    {
        if (message.agents.Length == 0) return;
        var person = message.agents[0];
        if (person.seat.StartsWith(studio) || message.@event == "meeting")
        {
            lastMessage = person.name + ": " + message.say;
        }
    }

    void Posted(AgentMessage message)
    {
        if (message.room == studio || message.room == "all")
            lastMessage = message.sender + ": " + message.say;
    }

    void Update()
    {
        if (floor == null || body == null || Time.time < next) return;
        next = Time.time + 5f;
        // The team's figures most of the time, then who is here and what was said.
        var figures = turn++ % 5 < 3 && OfficeCharts.Current != null ? OfficeCharts.Current.Next(showing, studio == "A" ? "tw" : "us", "game") : null;
        if (figures != null)
        {
            next = Time.time + 12f;
            showing++;
        }
        chart.Show(figures);
        title.enabled = body.enabled = footer.enabled = figures == null;
        if (figures != null) return;
        var team = floor.Workers.Where(w => w != null && w.Info.seat.StartsWith(studio)).ToArray();
        var busy = team.Count(w => w.Info.state != "idle");
        title.text = "<b>Studio " + studio + "</b>";
        if (page++ % 3 == 2 && lastMessage.Length > 0)
        {
            body.text = "\u201C<noparse>" + StatusText.Short(lastMessage, 130) + "</noparse>\u201D";
        }
        else
        {
            body.text = team.Length == 0 ? "Nobody is in yet" :
                string.Join("\n", team.Select(w => $"<color={StatusText.Hex(w.Info.state)}>\u25CF</color> {w.Info.name}   <color={ScreenLook.SoftHex}>{StatusText.Short(StatusText.Words(w.Info), 28)}</color>"));
        }
        footer.text = $"{busy} working   {team.Length - busy} free   {OfficeTime.Clock}";
    }

    void OnDestroy()
    {
        if (floor != null)
        {
            floor.Spoken -= Spoken;
            floor.Posted -= Posted;
        }
        if (backing != null) Destroy(backing);
    }
}
