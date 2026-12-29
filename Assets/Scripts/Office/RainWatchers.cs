using System.Collections.Generic;
using UnityEngine;

// When it starts to rain, two or three free people look out of the glass together for a while.
public class RainWatchers : MonoBehaviour
{
    [SerializeField] Transform[] glass;
    [SerializeField] float rainFrom = 0.2f;

    OfficeFloor floor;
    bool wasRaining;
    float nextStart;
    float until;
    float nextLook;
    readonly List<Worker> candidates = new List<Worker>();
    readonly List<Worker> chosen = new List<Worker>();

    public void Initialize(OfficeFloor office) => floor = office;

    bool Free(Worker w) => w != null && w.Info != null && !w.IsSecretary && !w.InMeeting && !w.IsDown && !w.WithBoss
        && w.Info.state == "idle" && w.Info.where.Length == 0 && w.Info.activity == "ready"
        && w.Info.errand.Length == 0 && w.Info.partner.Length == 0 && !w.Info.talking && w.Line.Length == 0;

    void Update()
    {
        var raining = OfficeTime.Rain > rainFrom;
        var started = raining && !wasRaining;
        wasRaining = raining;
        if (chosen.Count > 0)
        {
            Watch(raining);
        }
        else if (started && floor != null && floor.Connected && !floor.Meeting && glass.Length > 0 && Time.time >= nextStart)
        {
            Pick();
        }
    }

    void Pick()
    {
        candidates.Clear();
        foreach (var w in floor.Everyone)
        {
            if (Free(w))
            {
                candidates.Add(w);
            }
        }
        if (candidates.Count < 2)
        {
            nextStart = Time.time + 20f;
            return;
        }
        for (var i = candidates.Count - 1; i > 0; i--)
        {
            var j = Random.Range(0, i + 1);
            (candidates[i], candidates[j]) = (candidates[j], candidates[i]);
        }
        var count = Mathf.Min(candidates.Count, Random.Range(2, 4));
        chosen.Clear();
        for (var i = 0; i < count; i++)
        {
            chosen.Add(candidates[i]);
        }
        until = Time.time + Random.Range(25f, 45f);
        nextLook = Time.time;
    }

    // Each of them looks at a pane of glass. Anyone who starts work or is called away drops out.
    void Watch(bool raining)
    {
        if (Time.time >= until || !raining)
        {
            chosen.Clear();
            nextStart = Time.time + 90f;
            return;
        }
        if (Time.time < nextLook)
        {
            return;
        }
        nextLook = Time.time + 3f;
        for (var i = chosen.Count - 1; i >= 0; i--)
        {
            if (!Free(chosen[i]))
            {
                chosen.RemoveAt(i);
                continue;
            }
            chosen[i].Glance(glass[i % glass.Length].position, 3.5f);
        }
    }
}
