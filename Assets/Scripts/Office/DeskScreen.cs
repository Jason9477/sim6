using TMPro;
using UnityEngine;

// Displays the employee's current activity. Nearby screens also receive the
// server-rendered view of the actual tool, file, terminal or web activity.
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

    AgentInfo agent;
    string revision = "";
    Texture2D photo;
    MaterialPropertyBlock photoBlock, panelBlock;
    float photoUntil;
    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    static readonly int BaseMap = Shader.PropertyToID("_BaseMap");

    public AgentInfo Agent => agent;
    public string Revision => revision;

    void Awake() => TurnOff();

    void OnDestroy()
    {
        if (photo != null) Destroy(photo);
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
        revision = "";
        photoUntil = 0;
        ShowDrawing(true);
        panel.sharedMaterial = off;
        panel.SetPropertyBlock(null);
        if (sidePanel != null) sidePanel.sharedMaterial = off;
        title.text = body.text = footer.text = "";
    }

    public void Show(AgentInfo info)
    {
        if (info == null) return;
        agent = info;
        var key = string.Join("|", info.id, info.state, info.activity, info.tool, info.detail, info.task);
        if (key == revision) return;
        revision = key;
        ShowDrawing(true);
        panel.sharedMaterial = on;
        if (sidePanel != null) sidePanel.sharedMaterial = on;
        title.font = footer.font = OfficeFonts.Text;
        body.font = OfficeFonts.Text;
        title.richText = body.richText = footer.richText = false;
        title.text = StatusText.Short(info.name + "  /  " + StatusText.Words(info), 46);
        body.alignment = TextAlignmentOptions.TopLeft;
        body.maxVisibleCharacters = int.MaxValue;
        var task = string.IsNullOrEmpty(info.task) ? "" : "Task\n" + StatusText.Short(info.task, 115) + "\n\n";
        var detail = string.IsNullOrEmpty(info.detail) ? StatusText.Words(info) : info.detail;
        body.text = task + (string.IsNullOrEmpty(info.tool) ? "" : info.tool + "\n") + StatusText.Short(detail, 150);
        footer.text = StatusText.Updated(info);
        var color = info.state == "error" ? new Color(.25f, .045f, .04f)
            : info.state == "waiting" ? new Color(.25f, .14f, .025f) : new Color(.025f, .045f, .065f);
        panelBlock ??= new MaterialPropertyBlock();
        panelBlock.SetColor(BaseColor, color);
        panel.SetPropertyBlock(panelBlock);
    }

    public void ShowPicture(byte[] jpeg)
    {
        if (agent == null || jpeg == null) return;
        photo ??= new Texture2D(2, 2, TextureFormat.RGB24, true);
        if (!photo.LoadImage(jpeg)) return;
        photo.anisoLevel = 8;
        photoBlock ??= new MaterialPropertyBlock();
        photoBlock.SetTexture(BaseMap, photo);
        picture.SetPropertyBlock(photoBlock);
        photoUntil = Time.time + 10f;
        ShowDrawing(false);
    }

    void Update()
    {
        if (picture.enabled && Time.time > photoUntil) ShowDrawing(true);
    }
}
