using System.Collections.Generic;
using TMPro;
using UnityEngine;

// What is being said in the meeting, in large letters at the bottom of the view, with the name of
// who says it. Long answers come a few sentences at a time, slowly enough to read.
public class MeetingSubtitle : MonoBehaviour
{
    const int PageLength = 120;
    const float AfterLast = 2.5f;

    [SerializeField] OfficeFloor floor;
    [SerializeField] BossController boss;
    [SerializeField] CanvasGroup group;
    [SerializeField] TMP_Text person;
    [SerializeField] TMP_Text words;

    readonly Queue<(string who, string said)> pages = new Queue<(string, string)>();
    float until;

    void OnEnable()
    {
        floor.MeetingHeard += Heard;
        floor.Talked += OnTalked;
        group.alpha = 0f;
    }

    void OnDisable()
    {
        floor.MeetingHeard -= Heard;
        floor.Talked -= OnTalked;
    }

    // Somebody answers the boss in between.
    void OnTalked(Worker worker, bool mine, string said)
    {
        if (floor.Meeting && !mine && boss.Partner == null)
        {
            Heard(worker.Name, said);
        }
    }

    void Heard(string who, string said)
    {
        if (who == "You")
        {
            pages.Clear();      // the boss interrupts
            until = 0f;
        }
        var page = "";
        foreach (var sentence in Sentences(said))
        {
            if (page.Length > 0 && page.Length + sentence.Length > PageLength)
            {
                pages.Enqueue((who, page));
                page = "";
            }
            page += (page.Length > 0 ? " " : "") + sentence;
        }
        if (page.Length > 0)
        {
            pages.Enqueue((who, page));
        }
    }

    static IEnumerable<string> Sentences(string text)
    {
        var from = 0;
        for (var i = 0; i < text.Length; i++)
        {
            var ends = ".!?".IndexOf(text[i]) >= 0 && (i + 1 == text.Length || text[i + 1] == ' ');
            var pause = i - from > PageLength && text[i] == ' ';
            if (ends || pause || i + 1 == text.Length)
            {
                var part = text.Substring(from, i + 1 - from).Trim();
                from = i + 1;
                if (part.Length > 0)
                {
                    yield return part;
                }
            }
        }
    }

    void Update()
    {
        if (!floor.Meeting)
        {
            pages.Clear();
        }
        if (pages.Count > 0 && Time.time >= until)
        {
            var (who, said) = pages.Dequeue();
            person.text = who;
            words.text = said;
            until = Time.time + Mathf.Max(1.8f, 1f + said.Length * (pages.Count > 3 ? 0.04f : 0.055f));
        }
        var on = floor.Meeting && Time.time < until + AfterLast && !boss.Paused && !boss.AtComputer && boss.Partner == null && boss.Page == null;
        group.alpha = Mathf.MoveTowards(group.alpha, on ? 1f : 0f, Time.unscaledDeltaTime * 6f);
    }
}
