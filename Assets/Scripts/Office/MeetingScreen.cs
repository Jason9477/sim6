using System.Globalization;
using System.Linq;
using TMPro;
using UnityEngine;

// The big screen in the meeting room. F fades to the next page.
public class MeetingScreen : Usable
{
    static readonly string[] Pages = { "Welcome", "Today", "The Team", "Ideas" };

    [SerializeField] OfficeFloor floor;
    [SerializeField] TMP_Text heading;
    [SerializeField] TMP_Text big;
    [SerializeField] TMP_Text small;
    [SerializeField] TMP_Text dots;
    [SerializeField] float fadeSeconds = 0.3f;

    int page;           // the page it should show
    int shown;          // the page it shows
    float clear = 1f;   // 0 = faded out
    float next;
    bool live;
    bool loading;
    float nextPicture;
    float nextUpdate;
    string picturePerson = "";
    GameObject picturePanel;
    Material pictureMaterial;
    Texture2D picture;
    Vector3 bigPosition, smallPosition;
    Vector2 bigSize, smallSize;
    float bigFont, smallFont;
    bool bigRich, smallRich;

    public override string Detail => Pages[page];

    public override string Prompt(BossController boss) => "Next page";

    public override void Use(BossController boss) => page = (page + 1) % Pages.Length;

    void Start()
    {
        heading.font = OfficeFonts.Text;
        big.font = OfficeFonts.Text;
        small.font = OfficeFonts.Text;
        dots.font = OfficeFonts.Text;
        bigPosition = big.rectTransform.localPosition;
        smallPosition = small.rectTransform.localPosition;
        bigSize = big.rectTransform.sizeDelta;
        smallSize = small.rectTransform.sizeDelta;
        bigFont = big.fontSize;
        smallFont = small.fontSize;
        bigRich = big.richText;
        smallRich = small.richText;
        Turn();
    }

    void Update()
    {
        if (floor.Meeting)
        {
            if (!live) BeginLive();
            WriteLive();
            return;
        }
        if (live)
        {
            EndLive();
            Turn();
        }
        if (page != shown || clear < 1f)
        {
            Fade();
        }
        if (Time.time >= next)
        {
            Write();
        }
    }

    void BeginLive()
    {
        live = true;
        clear = 1f;
        heading.alpha = big.alpha = small.alpha = dots.alpha = 1f;
        big.richText = small.richText = false;
        big.fontSize = bigFont * 0.55f;
        small.fontSize = smallFont * 0.8f;
        big.rectTransform.localPosition = new Vector3(-0.48f, 0.12f, bigPosition.z);
        small.rectTransform.localPosition = new Vector3(-0.48f, -0.27f, smallPosition.z);
        big.rectTransform.sizeDelta = new Vector2(0.86f, 0.48f);
        small.rectTransform.sizeDelta = new Vector2(0.86f, 0.19f);
        if (picturePanel == null)
        {
            picturePanel = GameObject.CreatePrimitive(PrimitiveType.Quad);
            picturePanel.name = "Live meeting screen";
            Destroy(picturePanel.GetComponent<Collider>());
            picturePanel.transform.SetParent(transform, false);
            picturePanel.transform.localPosition = new Vector3(0.47f, 0.03f, -0.006f);
            picturePanel.transform.localRotation = Quaternion.identity;
            picturePanel.transform.localScale = new Vector3(0.9f, 0.58f, 1f);
            pictureMaterial = OfficeMaterials.Unlit();
            picturePanel.GetComponent<MeshRenderer>().sharedMaterial = pictureMaterial;
            picturePanel.SetActive(false);
        }
        nextPicture = 0f;
    }

    void WriteLive()
    {
        if (Time.time < nextUpdate) return;
        nextUpdate = Time.time + 0.25f;
        var messages = floor.MeetingLines;
        heading.text = "MEETING  /  LIVE";
        big.text = messages.Count > 0 ? messages[messages.Count - 1] : "Waiting for updates…";
        var id = floor.MeetingSpeaker;
        var worker = string.IsNullOrEmpty(id) ? null : floor.Find(id);
        if (worker == null) worker = floor.Workers.FirstOrDefault(w => w.InMeeting);
        var selected = worker == null ? "" : worker.Info.id;
        if (selected != picturePerson)
        {
            picturePerson = selected;
            picturePanel.SetActive(false);
            nextPicture = 0f;
        }
        small.text = worker == null ? "Team discussion" :
            worker.Info.name + "  ·  " + worker.Info.activity + "\n" + worker.Info.detail;
        dots.text = "LIVE  •  Discussion and work screen";
        if (worker != null && floor.Connected && !loading && Time.time >= nextPicture)
        {
            nextPicture = Time.time + 4f;
            LoadPicture(worker.Info.id);
        }
    }

    async void LoadPicture(string id)
    {
        loading = true;
        var jpeg = await floor.Server.Picture(id);
        loading = false;
        if (this == null || !live || id != picturePerson) return;
        if (jpeg == null)
        {
            picturePanel.SetActive(false);
            return;
        }
        picture ??= new Texture2D(2, 2, TextureFormat.RGB24, false);
        if (picture.LoadImage(jpeg))
        {
            pictureMaterial.SetTexture("_BaseMap", picture);
            picturePanel.SetActive(true);
        }
    }

    void EndLive()
    {
        live = false;
        if (picturePanel != null) picturePanel.SetActive(false);
        big.rectTransform.localPosition = bigPosition;
        small.rectTransform.localPosition = smallPosition;
        big.rectTransform.sizeDelta = bigSize;
        small.rectTransform.sizeDelta = smallSize;
        big.fontSize = bigFont;
        small.fontSize = smallFont;
        big.richText = bigRich;
        small.richText = smallRich;
    }

    void OnDestroy()
    {
        if (picture != null) Destroy(picture);
        if (pictureMaterial != null) Destroy(pictureMaterial);
    }

    // The old page goes, then the new one comes.
    void Fade()
    {
        clear = Mathf.MoveTowards(clear, page == shown ? 1f : 0f, Time.deltaTime / fadeSeconds);
        if (clear == 0f)
        {
            shown = page;
            Turn();
        }
        var alpha = Mathf.SmoothStep(0f, 1f, clear);
        heading.alpha = alpha;
        big.alpha = alpha;
        small.alpha = alpha;
        dots.alpha = alpha;
    }

    void Turn()
    {
        heading.text = shown == 0 ? "Agent Office" : Pages[shown];
        var row = "";
        for (var i = 0; i < Pages.Length; i++)
        {
            row += $"<color={(i == shown ? "#F2F7FA" : "#465660")}>\u25CF</color>  ";
        }
        dots.text = row;
        Write();
    }

    void Write()
    {
        next = Time.time + 1f;
        switch (shown)
        {
            case 1:
                var now = System.DateTime.Now;
                Put(now.ToString("HH:mm", CultureInfo.InvariantCulture), now.ToString("dddd, d MMMM yyyy", CultureInfo.InvariantCulture));
                break;
            case 2:
                Team();
                break;
            case 3:
                Put("What if\u2026?", "Every good idea starts small");
                break;
            default:
                Put("Welcome", "Good to have you here");
                break;
        }
    }

    // Counted like the status in the boss's view: whoever is not idle is working.
    void Team()
    {
        var workers = floor.Workers;
        var idle = 0;
        for (var i = 0; i < workers.Count; i++)
        {
            idle += workers[i].Info.state == "idle" ? 1 : 0;
        }
        if (!floor.Connected)
        {
            Put("Server is off", "The team comes in when it starts");
        }
        else if (workers.Count == 0)
        {
            Put("Nobody is in", "It is quiet today");
        }
        else
        {
            Put(workers.Count == 1 ? "1 person in" : $"{workers.Count} people in", $"{workers.Count - idle} working   {idle} free");
        }
    }

    void Put(string first, string second)
    {
        big.text = first;
        small.text = second;
    }
}
