using System.Text;
using TMPro;
using UnityEngine;

// The big screen in the meeting room. Outside a meeting it shows the pages; F fades to the next page.
// In a meeting it shows the slide, or the agenda when nobody shows one.
public class MeetingScreen : Usable
{
    static readonly string[] Pages = { "Welcome", "Today", "The Team", "Ideas" };
    const int MeetingScene = 4;
    const int MostLines = 4;        // no more on one page, or it cannot be read from the table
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

    ChartView chart;    // the speaker's own figures, beside the slide

    bool OnScreen => floor.Meeting || floor.Presenting;

    public override string Detail => Pages[page];

    public override string Prompt(BossController boss) => OnScreen ? "" : "Next page";

    public override void Use(BossController boss)
    {
        if (!OnScreen)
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
        chart = ChartView.Make(transform, new Vector3(barLength * 0.24f, -0.09f, -0.004f), barLength * 0.54f, 0.6f, 0.62f);
        Turn();
    }

    void Update()
    {
        var want = OnScreen ? MeetingScene : page;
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
            chart.Show(null);
            Layout(0);
            heading.text = shown == 0 ? "Agent Office" : Pages[shown];
            var row = "";
            for (var i = 0; i < Pages.Length; i++)
            {
                row += $"<color={(i == shown ? "#17181B" : "#B9BEC6")}>\u25CF</color>  ";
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
        var figures = layout == 2 && floor.Speaker != null && OfficeCharts.Current != null && clear > 0.5f ? OfficeCharts.Current.Of(floor.Speaker.Info.name) : null;
        chart.Show(figures);
        Narrow(figures != null);
        Set(heading, layout == 2 ? floor.Presenting ? "For you" : "Update" : floor.Summary.Length > 0 ? "Summary" : floor.Brief.Count > 0 ? "So far" : "Meeting");
        var total = floor.Turns;
        var done = floor.TurnsDone;
        Set(dots, total > 0 ? $"{done} of {total} have spoken" : "");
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
            Widen(steps.text.Length == 0);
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

    // Only what matters now: who is up first, the last few reports, or at the end the main points.
    string Agenda()
    {
        if (floor.Agenda.Length == 0)
        {
            return floor.AtTheTable == 0 ? "Everybody is\non the way" : $"{floor.AtTheTable} at the table";
        }
        var text = new StringBuilder();
        if (floor.Summary.Length > 0)
        {
            var count = 0;
            foreach (var point in floor.Summary.Split('\n'))
            {
                if (point.Length > 0 && count++ < MostLines)
                {
                    text.Append("\u2022 ").Append(point).Append('\n');
                }
            }
            return text.ToString().TrimEnd();
        }
        if (floor.Brief.Count > 0)
        {
            // The newest reports, in the order they were given.
            var from = floor.Agenda.Length;
            for (var left = MostLines; from > 0 && left > 0;)
            {
                left -= floor.Brief.ContainsKey(floor.Agenda[--from]) ? 1 : 0;
            }
            for (var i = from; i < floor.Agenda.Length; i++)
            {
                if (floor.Brief.TryGetValue(floor.Agenda[i], out var line))
                {
                    text.Append("<b>").Append(floor.Agenda[i]).Append("</b>  <color=").Append(ScreenLook.SoftHex).Append('>')
                        .Append(StatusText.Short(line, 64)).Append("</color>\n");
                }
            }
            return text.ToString().TrimEnd();
        }
        return "<size=150%><b>" + floor.Agenda[0] + "</b></size>  is up first\n<color=" + ScreenLook.SoftHex + "><size=80%>Then "
            + string.Join(", ", floor.Agenda, 1, floor.Agenda.Length - 1) + "</size></color>";
    }

    string Steps()
    {
        var actions = (floor.Actions ?? "").Trim();
        if (actions.Length == 0)
        {
            return "";
        }
        var lines = actions.Split('\n');
        return "<b>Next steps</b>\n" + string.Join("\n", lines, 0, Mathf.Min(MostLines + 1, lines.Length));
    }

    // The points make room for the chart.
    void Narrow(bool half)
    {
        var width = half ? barLength * 0.42f : barLength;
        if (Mathf.Approximately(points[0].rectTransform.sizeDelta.x, width))
        {
            return;
        }
        foreach (var point in points)
        {
            point.rectTransform.sizeDelta = new Vector2(width, point.rectTransform.sizeDelta.y);
            point.transform.localPosition = new Vector3((width - barLength) * 0.5f, point.transform.localPosition.y, point.transform.localPosition.z);
        }
    }

    // Without next steps beside them, the points get the whole width.
    void Widen(bool whole)
    {
        var area = agenda.rectTransform;
        var width = whole ? barLength : barLength * 0.5f;
        if (!Mathf.Approximately(area.sizeDelta.x, width))
        {
            area.sizeDelta = new Vector2(width, area.sizeDelta.y);
            area.localPosition = new Vector3((width - barLength) * 0.5f, area.localPosition.y, area.localPosition.z);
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
