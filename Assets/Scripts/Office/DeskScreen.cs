using System.Text;
using TMPro;
using UnityEngine;

// What a worker's monitor shows: the real picture from the office server while the
// boss is close enough to see it, otherwise a simple drawing. The drawing's title
// has the agent's real tool and file; the lines underneath are only for looks.
public class DeskScreen : MonoBehaviour
{
    [SerializeField] MeshRenderer panel;
    [SerializeField] MeshRenderer sidePanel;
    [SerializeField] MeshRenderer picture;
    [SerializeField] TMP_Text title;
    [SerializeField] TMP_Text body;
    [SerializeField] TMP_Text footer;
    [SerializeField] Material off;
    [SerializeField] Material on;
    [SerializeField] Material[] sideArt;

    static readonly string[] Code =
    {
        "<color=#C586C0>import</color> { load, save } <color=#C586C0>from</color> <color=#CE9178>'./store'</color>",
        "",
        "<color=#C586C0>export async function</color> <color=#DCDCAA>sync</color>(items) {",
        "  <color=#569CD6>const</color> seen = <color=#569CD6>new</color> <color=#4EC9B0>Map</color>()",
        "  <color=#C586C0>for</color> (<color=#569CD6>const</color> item <color=#C586C0>of</color> items) {",
        "    <color=#C586C0>if</color> (seen.<color=#DCDCAA>has</color>(item.id)) <color=#C586C0>continue</color>",
        "    seen.<color=#DCDCAA>set</color>(item.id, item)",
        "    <color=#C586C0>await</color> <color=#DCDCAA>save</color>(item)",
        "  }",
        "  <color=#C586C0>return</color> [...seen.<color=#DCDCAA>values</color>()]",
        "}",
        "",
        "<color=#6A9955>// keep the newest copy of each item</color>",
        "<color=#569CD6>const</color> <color=#DCDCAA>newest</color> = (a, b) =>",
        "  a.updated > b.updated ? a : b",
        "",
        "<color=#C586C0>export function</color> <color=#DCDCAA>merge</color>(left, right) {",
        "  <color=#569CD6>const</color> out = { ...left }",
        "  <color=#C586C0>for</color> (<color=#569CD6>const</color> key <color=#C586C0>in</color> right) {",
        "    out[key] = out[key]",
        "      ? <color=#DCDCAA>newest</color>(out[key], right[key])",
        "      : right[key]",
        "  }",
        "  <color=#C586C0>return</color> out",
        "}"
    };

    static readonly string[] Shell =
    {
        "<color=#7EC699>$</color> run checks", "collecting ...", "<color=#7EC699>ok</color>  store.load", "<color=#7EC699>ok</color>  store.save",
        "<color=#7EC699>ok</color>  merge.newest", "<color=#7EC699>ok</color>  merge.empty", "<color=#E5C07B>slow</color>  sync.large", "<color=#7EC699>ok</color>  sync.retry",
        "", "<color=#7EC699>$</color> build", "compiling modules", "bundling", "<color=#7EC699>done</color>", ""
    };

    readonly StringBuilder text = new StringBuilder();
    AgentInfo agent;
    string look = "";
    string[] lines = Code;
    int firstLine;
    float shown;
    float nextStep;
    int total;
    Color background = Color.black;
    MaterialPropertyBlock block;
    Transform eye;
    Texture2D photo;
    MaterialPropertyBlock photoBlock;
    float photoUntil;

    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    static readonly int BaseMap = Shader.PropertyToID("_BaseMap");

    public AgentInfo Agent => agent;

    void Awake()
    {
        TurnOff();
    }

    void OnDestroy()
    {
        if (photo != null)
        {
            Destroy(photo);
        }
    }

    // A JPEG of this employee's screen. It is shown for a few seconds, so it goes
    // away by itself when no newer one arrives.
    public void ShowPicture(byte[] jpeg)
    {
        photo ??= new Texture2D(2, 2, TextureFormat.RGB24, true);
        if (agent == null || !photo.LoadImage(jpeg))
        {
            return;
        }
        photo.anisoLevel = 8;
        photoBlock ??= new MaterialPropertyBlock();
        photoBlock.SetTexture(BaseMap, photo);
        picture.SetPropertyBlock(photoBlock);
        photoUntil = Time.time + 8f;
        ShowDrawing(false);
    }

    void ShowDrawing(bool visible)
    {
        picture.enabled = !visible;
        title.enabled = visible;
        body.enabled = visible;
        footer.enabled = visible;
    }

    public void TurnOff()
    {
        agent = null;
        look = "";
        photoUntil = 0f;
        ShowDrawing(true);
        panel.sharedMaterial = off;
        panel.SetPropertyBlock(null);
        if (sidePanel != null)
        {
            sidePanel.sharedMaterial = off;
        }
        title.text = "";
        body.text = "";
        footer.text = "";
    }

    public void Show(AgentInfo info)
    {
        var first = agent == null;
        if (!first && info == agent)
        {
            return;
        }
        agent = info;
        if (first)
        {
            title.font = OfficeFonts.Text;
            footer.font = OfficeFonts.Text;
            body.font = OfficeFonts.Code;
            panel.sharedMaterial = on;
            if (sidePanel != null && sideArt.Length > 0)
            {
                sidePanel.sharedMaterial = sideArt[Mathf.Abs(info.id.GetHashCode()) % sideArt.Length];
            }
            firstLine = Mathf.Abs(info.id.GetHashCode()) % Code.Length;
        }

        var heading = string.IsNullOrEmpty(info.tool) ? info.name : $"{info.tool}  {info.detail}";
        title.text = StatusText.Short(heading, 46);
        footer.text = $"{info.name}   {StatusText.Short(info.task, 30)}";

        var next = info.state == "waiting" || info.state == "error" || info.state == "thinking" || info.state == "arriving" ? info.state : info.activity;
        if (next != look)
        {
            look = next;
            Restart();
        }
    }

    void Restart()
    {
        shown = 0f;
        body.font = OfficeFonts.Code;
        body.alignment = TextAlignmentOptions.TopLeft;
        switch (look)
        {
            case "waiting":
                background = new Color(0.36f, 0.21f, 0.03f);
                Message("Waiting for approval");
                return;
            case "error":
                background = new Color(0.34f, 0.05f, 0.05f);
                Message("Something went wrong");
                return;
            case "ready":
            case "arriving":
            case "tidy":
                background = new Color(0.05f, 0.14f, 0.2f);
                Message(agent.name);
                return;
            case "terminal":
                background = new Color(0.012f, 0.016f, 0.02f);
                lines = Shell;
                firstLine = 0;
                break;
            case "reading":
            case "searching":
            case "browsing":
            case "browse":
                background = new Color(0.62f, 0.63f, 0.64f);
                lines = null;
                break;
            default:
                background = new Color(0.03f, 0.034f, 0.044f);
                lines = Code;
                break;
        }
        Paint();
        Fill();
    }

    void Message(string words)
    {
        lines = null;
        Paint();
        body.alignment = TextAlignmentOptions.Center;
        body.font = OfficeFonts.Text;
        body.text = $"<size=170%>{words}</size>";
        body.maxVisibleCharacters = int.MaxValue;
        total = 0;
    }

    void Paint()
    {
        block ??= new MaterialPropertyBlock();
        block.SetColor(BaseColor, background);
        panel.SetPropertyBlock(block);
    }

    // Writes the next page of lines. They then appear a few letters at a time.
    void Fill()
    {
        text.Clear();
        if (lines == null)
        {
            // A document: grey bars like paragraphs seen from across the room.
            text.Append("<color=#30343A>");
            var random = new System.Random(firstLine * 31 + look.Length);
            for (var i = 0; i < 13; i++)
            {
                text.Append(i % 5 == 0 ? "<color=#1F5FA8>" : "<color=#565B63>");
                text.Append('\u2588', i % 5 == 0 ? 10 + random.Next(8) : i % 5 == 4 ? 0 : 26 + random.Next(16));
                text.Append("</color>\n");
            }
        }
        else
        {
            for (var i = 0; i < 13; i++)
            {
                text.Append(lines[(firstLine + i) % lines.Length]).Append('\n');
            }
        }
        body.text = text.ToString();
        body.ForceMeshUpdate();
        total = body.textInfo.characterCount;
        body.maxVisibleCharacters = lines == null ? int.MaxValue : (int)shown;
    }

    void Update()
    {
        if (picture.enabled && Time.time > photoUntil)
        {
            ShowDrawing(true);
        }
        if (picture.enabled || agent == null || total == 0 || Time.time < nextStep)
        {
            return;
        }
        nextStep = Time.time + 0.09f;
        if (eye == null)
        {
            eye = Camera.main != null ? Camera.main.transform : null;
        }
        if (eye == null || (eye.position - transform.position).sqrMagnitude > 90f || look == "thinking")
        {
            return;
        }

        if (lines == null)
        {
            shown += 0.09f;
            if (shown > 2.2f)
            {
                shown = 0f;
                firstLine += 1;
                Fill();
            }
            return;
        }
        shown += Random.value < 0.16f ? 0f : Random.Range(0.6f, look == "terminal" ? 5f : 2.4f);
        body.maxVisibleCharacters = (int)shown;
        if (shown > total + 14f)
        {
            firstLine = (firstLine + 5) % lines.Length;
            shown = total * 0.62f;
            Fill();
        }
    }
}
