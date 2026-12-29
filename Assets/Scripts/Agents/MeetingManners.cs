using UnityEngine;
using System.Collections.Generic;

// Small things the listeners do in a meeting: a nod, or two of them look at each other for a moment.
// Never the speaker, and never more than one of these every four seconds in the whole room.
public class MeetingManners : MonoBehaviour
{
    [SerializeField] float gap = 4f;
    [SerializeField] float jitter = 2f;
    [SerializeField] float lookFor = 1.5f;

    OfficeFloor floor;
    float nextAt;
    readonly List<Worker> listeners = new List<Worker>();

    public void Initialize(OfficeFloor office)
    {
        floor = office;
    }

    void Update()
    {
        if (floor == null || !floor.Meeting)
        {
            nextAt = Time.time + gap;
            return;
        }
        if (Time.time < nextAt)
        {
            return;
        }
        nextAt = Time.time + gap + Random.Range(0f, jitter);
        listeners.Clear();
        foreach (var worker in floor.Workers)
        {
            if (worker != floor.Speaker && worker.AtMeeting && worker.IsSeated && !worker.IsDown)
            {
                listeners.Add(worker);
            }
        }
        if (listeners.Count == 0)
        {
            return;
        }
        var first = listeners[Random.Range(0, listeners.Count)];
        if (listeners.Count < 2 || Random.value < 0.6f)
        {
            first.Express("nod");
            return;
        }
        var offset = Random.Range(1, listeners.Count);
        var second = listeners[(listeners.IndexOf(first) + offset) % listeners.Count];
        first.Glance(second.HeadPosition, lookFor);
        second.Glance(first.HeadPosition, lookFor);
    }
}
