using System.Text;
using TMPro;
using UnityEngine;

// The big screen in the meeting room. Outside a meeting it shows the pages; F fades to the next page.
// In a meeting it shows the slide, or the agenda when nobody shows one.
public class MeetingScreen : Usable
{
    static readonly string[] Pages = { "Welcome", "Today", "The Team", "Ideas" };
    const int MeetingScene = 4;
    const float PointGap = 0.8f;    // seconds between points
    const float PointFade = 0.5f;   // seconds one point takes to appear

    [SerializeField] OfficeFloor floor;
    [SerializeField] TMP_Text heading;
    [SerializeField] TMP_Text big;
    [SerializeField] TMP_Text small;
    [SerializeField] TMP_Text dots;
    [SerializeField] TMP_Text slideTitle;
    [SerializeField] TMP_Text[] points;
    [SerializeField] TMP_Text speaker;
    [SerializeField] TMP_Text agenda;
    [SerializeField] TMP_Text steps;
    [SerializeField] GameObject bar;
    [SerializeField] Transform fill;
    [SerializeField] float barLength = 1.7f;
    [SerializeField] float fadeSeconds = 0.3f;

    int page;           // the page it should show
    int shown;          // the scene it shows: a page, or MeetingScene
    int layout = -1;    // 0 pages, 1 agenda, 2 slide
    float clear = 1f;   // 0 = faded out
    float opacity = 1f;
    float next;
    string slide = "";
    float slideAt;
    bool revealing;
    readonly float[] reveal = new float[4];

    public override string Detail => Pages[page];

    public override string Prompt(BossController boss) => floor.Meeting ? "" : "Next page";

    public override void Use(BossController boss)
    {
        if (!floor.Meeting)
        {
            page = (page + 1) % Pages.Length;
        }
    }

    void Start()
    {
        heading.font = big.font = small.font = dots.font = OfficeFonts.Text;
        slideTitle.font = speaker.font = agenda.font = steps.font = OfficeFonts.Text;
        for (var i = 0; i < points.Length; i++)
        {
            points[i].font = OfficeFonts.Text;
        }
        Turn();
    }

    void Update()
    {
        var want = floor.Meeting ? MeetingScene : page;
        if (want != shown || clear < 1f)
        {
            Fade(want);
        }
        if (revealing)
        {
            Reveal();
        }
        if (Time.time >= next)
        {
            Write();
        }
    }

    // The old scene goes, then the new one comes.
    void Fade(int want)
    {
        clear = Mathf.MoveTowards(clear, want == shown ? 1f : 0f, Time.deltaTime / fadeSeconds);
        if (clear == 0f)
        {
            shown = want;
            Turn();
        }
        opacity = Mathf.SmoothStep(0f, 1f, clear);
        Paint();
    }

    void Turn()
    {
        if (shown != MeetingScene)
        {
            Layout(0);
            heading.text = shown == 0 ? "Agent Office" : Pages[shown];
            var row = "";
            for (var i = 0; i < Pages.Length; i++)
            {
                row += $"<color={(i == shown ? "#F2F7FA" : "#465660")}>\u25CF</color>  ";
            }
            dots.text = row;
        }
        Write();
    }

    void Write()
    {
        next = Time.time + (shown == MeetingScene ? 0.25f : 1f);
        switch (shown)
        {
            case MeetingScene:
                WriteMeeting();
                break;
            case 1:
                Put(OfficeTime.Clock, OfficeTime.Day);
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

    void WriteMeeting()
    {
        SyncSlide();
        Set(heading, layout == 2 ? "MEETING  /  UPDATE" : floor.Summary.Length > 0 ? "MEETING  /  SUMMARY" : floor.Brief.Count > 0 ? "MEETING  /  SO FAR" : "MEETING  /  AGENDA");
        var total = floor.Turns;
        var done = floor.TurnsDone;
        Set(dots, total > 0 ? $"{done} of {total} have spoken" : "Nobody has spoken yet");
        var part = total > 0 ? Mathf.Clamp01(done / (float)total) : 0f;
        var length = barLength * part;
        fill.localScale = new Vector3(length, fill.localScale.y, 1f);
        fill.localPosition = new Vector3(-barLength * 0.5f + length * 0.5f, fill.localPosition.y, fill.localPosition.z);
        if (layout == 2)
        {
            Set(speaker, Who());
        }
        else
        {
            Set(agenda, Agenda());
            Set(steps, Steps());
        }
    }

    // Reads the slide when it changes: the title, then up to four points, which appear one after another.
    void SyncSlide()
    {
        var now = floor.Slide ?? "";
        if (now != slide)
        {
            slide = now;
            slideAt = Time.time;
            revealing = true;
            var lines = slide.Split('\n');
            slideTitle.text = lines[0].Trim();
            for (var i = 0; i < points.Length; i++)
            {
                points[i].text = i + 1 < lines.Length ? lines[i + 1].Trim() : "";
            }
        }
        Layout(slide.Trim().Length > 0 ? 2 : 1);
    }

    void Reveal()
    {
        var done = true;
        for (var i = 0; i < points.Length; i++)
        {
            var t = Mathf.Clamp01((Time.time - slideAt - i * PointGap) / PointFade);
            reveal[i] = Mathf.SmoothStep(0f, 1f, t);
            done &= t >= 1f;
        }
        revealing = !done;
        Paint();
    }

    // Shows only what the current scene uses. 0 pages, 1 agenda, 2 slide.
    void Layout(int state)
    {
        if (state == layout)
        {
            return;
        }
        layout = state;
        var meeting = state > 0;
        big.gameObject.SetActive(!meeting);
        small.gameObject.SetActive(!meeting);
        bar.SetActive(meeting);
        slideTitle.gameObject.SetActive(state == 2);
        speaker.gameObject.SetActive(state == 2);
        agenda.gameObject.SetActive(state == 1);
        steps.gameObject.SetActive(state == 1);
        foreach (var point in points)
        {
            point.gameObject.SetActive(state == 2);
        }
    }

    void Paint()
    {
        heading.alpha = big.alpha = small.alpha = dots.alpha = opacity;
        slideTitle.alpha = speaker.alpha = agenda.alpha = steps.alpha = opacity;
        for (var i = 0; i < points.Length; i++)
        {
            points[i].alpha = opacity * reveal[i];
        }
    }

    string Who()
    {
        var who = floor.Speaker;
        return who == null ? "" : who.Info.name + "  \u00B7  " + who.Info.role;
    }

    // Who reports, and what each of them had to say. At the end, the meeting in a few points above it.
    string Agenda()
    {
        if (floor.Agenda.Length == 0)
        {
            return floor.AtTheTable == 0 ? "Everybody is on the way" : $"{floor.AtTheTable} at the table";
        }
        var text = new StringBuilder();
        foreach (var point in floor.Summary.Split('\n'))
        {
            if (point.Length > 0)
            {
                text.Append("\u2022  <b>").Append(point).Append("</b>\n");
            }
        }
        if (text.Length > 0)
        {
            text.Append("<size=45%>\n</size>");
        }
        var size = floor.Summary.Length > 0 ? "<size=78%>" : "<size=100%>";
        for (var i = 0; i < floor.Agenda.Length; i++)
        {
            var name = floor.Agenda[i];
            var said = floor.Brief.TryGetValue(name, out var line);
            text.Append(size).Append(said ? "<color=#FFFFFF>" : "<color=#8FA0AA>").Append(name).Append("</color>   <color=#B9C6CE>")
                .Append(said ? line : i == floor.TurnsDone && floor.Speaker != null ? "speaking" : "").Append("</color></size>\n");
        }
        return text.ToString().TrimEnd();
    }

    string Steps()
    {
        var actions = (floor.Actions ?? "").Trim();
        return actions.Length == 0 ? "" : "<b>Next steps</b>\n" + actions;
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
        Set(big, first);
        Set(small, second);
    }

    static void Set(TMP_Text text, string words)
    {
        if (text.text != words)
        {
            text.text = words;
        }
    }
}
