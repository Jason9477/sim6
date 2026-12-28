using System.Globalization;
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

    public override string Detail => Pages[page];

    public override string Prompt(BossController boss) => "Next page";

    public override void Use(BossController boss) => page = (page + 1) % Pages.Length;

    void Start()
    {
        heading.font = OfficeFonts.Text;
        big.font = OfficeFonts.Text;
        small.font = OfficeFonts.Text;
        dots.font = OfficeFonts.Text;
        Turn();
    }

    void Update()
    {
        if (page != shown || clear < 1f)
        {
            Fade();
        }
        if (Time.time >= next)
        {
            Write();
        }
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
