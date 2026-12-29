using System.Collections.Generic;
using UnityEngine;

// When it starts to rain, a few people who are free look up at the nearest window for a while.
// The server sends two friends to stand there and talk about it.
public class RainWatchers : MonoBehaviour
{
    const float RainFrom = 0.2f;
    const float Rest = 90f;

    OfficeFloor floor;
    bool wasRaining;
    float nextStart;
    float until;
    float nextLook;
    readonly List<Worker> watching = new List<Worker>();

    public void Initialize(OfficeFloor office) => floor = office;

    bool Free(Worker w) => w.Info != null && !w.InMeeting && !w.IsDown && !w.WithBoss && w.Info.state == "idle"
        && w.Info.activity == "ready" && w.Info.where.Length == 0 && w.Info.partner.Length == 0 && !w.Info.talking && w.Line.Length == 0;

    void Update()
    {
        var raining = OfficeTime.Rain > RainFrom;
        if (raining && !wasRaining && Time.time > nextStart && floor.Connected && !floor.Meeting)
        {
            Pick();
        }
        wasRaining = raining;
        if (watching.Count > 0 && Time.time > nextLook)
        {
            Watch(raining);
        }
    }

    void Pick()
    {
        foreach (var worker in floor.Everyone)
        {
            if (Free(worker))
            {
                watching.Insert(Random.Range(0, watching.Count + 1), worker);
            }
        }
        if (watching.Count > 3)
        {
            watching.RemoveRange(3, watching.Count - 3);
        }
        until = Time.time + Random.Range(25f, 45f);
        nextStart = until + Rest;
    }

    // Whoever starts work or is called away drops out.
    void Watch(bool raining)
    {
        nextLook = Time.time + 3f;
        if (!raining || Time.time > until)
        {
            watching.Clear();
            return;
        }
        watching.RemoveAll(w => w == null || !Free(w));
        foreach (var worker in watching)
        {
            var window = floor.NearestSpot("window", worker.transform.position);
            if (window != null)
            {
                worker.Glance(window.transform.TransformPoint(0f, 1.9f, 3f), 3.5f);
            }
        }
    }
}
