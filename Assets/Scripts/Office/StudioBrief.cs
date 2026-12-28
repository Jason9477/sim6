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
    int page;

    public void Initialize(OfficeFloor office, string room)
    {
        floor = office;
        studio = room;
        backing = OfficeMaterials.Unlit();
        backing.color = new Color(0.025f, 0.055f, 0.075f);
        var panel = GameObject.CreatePrimitive(PrimitiveType.Quad);
        panel.name = "Studio brief display";
        Destroy(panel.GetComponent<Collider>());
        panel.transform.SetParent(transform, false);
        panel.transform.localPosition = new Vector3(0, 0, -0.035f);
        panel.transform.localScale = new Vector3(2.28f, 1.18f, 1);
        panel.GetComponent<MeshRenderer>().sharedMaterial = backing;
        title = Words("Title", 0.43f, 0.17f, 0.64f, new Color(0.72f, 0.91f, 1f));
        body = Words("Brief", -0.03f, 0.68f, 0.43f, Color.white);
        footer = Words("Footer", -0.48f, 0.13f, 0.33f, new Color(0.52f, 0.8f, 0.73f));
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
        text.richText = false;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.overflowMode = TextOverflowModes.Truncate;
        text.alignment = TextAlignmentOptions.MidlineLeft;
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
        var team = floor.Workers.Where(w => w != null && w.Info.seat.StartsWith(studio)).ToArray();
        var busy = team.Count(w => w.Info.state != "idle");
        title.text = "STUDIO " + studio + "  /  BRIEF";
        switch (page++ % 3)
        {
            case 0:
                body.text = team.Length == 0 ? "No one is in yet." :
                    string.Join("\n", team.Select(w => w.Info.name + "  ·  " + StatusText.Words(w.Info)));
                break;
            case 1:
                body.text = team.Length == 0 ? "No active assignments." :
                    string.Join("\n", team.Select(w => w.Info.name + "  ·  " +
                        (string.IsNullOrEmpty(w.Info.task) ? StatusText.Words(w.Info) : StatusText.Short(w.Info.task, 32))));
                break;
            default:
                body.text = string.IsNullOrEmpty(lastMessage) ? "No recent discussion recorded." : lastMessage;
                break;
        }
        footer.text = $"{busy} busy   /   {team.Length - busy} available   ·   {System.DateTime.Now:HH:mm}";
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
