using System.Collections.Generic;
using UnityEngine;

// Two coworkers who pass each other in the corridor glance up and give a small nod or wave.
// Each pair does this at most once in three minutes.
public class Greeting : MonoBehaviour
{
    const float Reach = 1.8f;
    const float Cooldown = 180f;
    const float CorridorFrom = 9f;
    const float CorridorTo = 12f;

    readonly Dictionary<(Worker, Worker), float> greeted = new Dictionary<(Worker, Worker), float>();
    OfficeFloor floor;
    float nextCheck;

    public void Initialize(OfficeFloor owner) => floor = owner;

    void Update()
    {
        if (floor == null || Time.time < nextCheck)
        {
            return;
        }
        nextCheck = Time.time + 0.2f;
        var people = floor.Workers;
        for (var i = 0; i < people.Count; i++)
        {
            var a = people[i];
            if (!InCorridor(a))
            {
                continue;
            }
            for (var j = i + 1; j < people.Count; j++)
            {
                var b = people[j];
                if (InCorridor(b) && Flat(a, b) < Reach)
                {
                    Meet(a, b);
                }
            }
        }
    }

    static bool InCorridor(Worker worker)
    {
        var z = worker.transform.position.z;
        return worker.OnFeet && !worker.IsDown && z > CorridorFrom && z < CorridorTo;
    }

    static float Flat(Worker a, Worker b)
    {
        var way = a.transform.position - b.transform.position;
        way.y = 0f;
        return way.magnitude;
    }

    void Meet(Worker a, Worker b)
    {
        var pair = string.CompareOrdinal(a.Info.id, b.Info.id) < 0 ? (a, b) : (b, a);
        if (greeted.TryGetValue(pair, out var last) && Time.time < last + Cooldown)
        {
            return;
        }
        greeted[pair] = Time.time;
        var gesture = Random.value < 0.4f ? "wave" : "nod";
        a.Glance(b.HeadPosition, 1.5f);
        b.Glance(a.HeadPosition, 1.5f);
        a.Express(gesture);
        b.Express(gesture);
        Chat(a, b);
    }

    // Sometimes they stop for a few words. The server knows whether they have the time.
    async void Chat(Worker a, Worker b)
    {
        var answer = await floor.Server.Passing(a.Info.id, b.Info.id);
        if (this != null && a != null && b != null && answer == "" && Flat(a, b) < 4f)
        {
            a.StopFor(b);
            b.StopFor(a);
        }
    }
}
