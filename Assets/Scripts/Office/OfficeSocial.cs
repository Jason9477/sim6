using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Proximity is local. The employees' conversation agents supply every line.
public class OfficeSocial : MonoBehaviour
{
    OfficeFloor floor;
    float nextScan;
    bool pending;
    readonly Dictionary<string, float> nextAvailable = new Dictionary<string, float>();

    public void Initialize(OfficeFloor office) => floor = office;

    bool Free(Worker w) => w != null && w.Info != null && !w.InMeeting
        && w.Info.state == "idle" && w.Info.where.Length == 0 && w.Info.activity == "ready"
        && w.Line.Length == 0
        && (!nextAvailable.TryGetValue(w.Info.id, out var at) || Time.time >= at);

    void Update()
    {
        if (floor == null || !floor.Connected || floor.Meeting || pending || Time.time < nextScan) return;
        nextScan = Time.time + Random.Range(3f, 6f);
        var people = floor.Everyone.Where(Free).OrderBy(w => Random.value).ToArray();
        for (var i = 0; i < people.Length; i++)
            for (var j = i + 1; j < people.Length; j++)
            {
                var a = people[i];
                var b = people[j];
                if ((a.HeadPosition - b.HeadPosition).sqrMagnitude > 6.25f) continue;
                if (Physics.Linecast(a.HeadPosition, b.HeadPosition, out var hit, ~0, QueryTriggerInteraction.Ignore)
                    && !hit.transform.IsChildOf(a.transform) && !hit.transform.IsChildOf(b.transform)) continue;
                Request(a.Info.id, b.Info.id);
                return;
            }
    }

    async void Request(string a, string b)
    {
        pending = true;
        var result = await floor.Server.Nearby(a, b);
        pending = false;
        if (this == null) return;
        var until = Time.time + (string.IsNullOrEmpty(result) ? 120f : 15f);
        nextAvailable[a] = nextAvailable[b] = until;
    }
}
