using System.Collections.Generic;
using UnityEngine;

// What the secretary does at the reception desk between orders: greets the boss with
// the news, and says hello to people coming in.
[RequireComponent(typeof(Worker))]
public class Receptionist : MonoBehaviour
{
    [SerializeField] OfficeFloor floor;
    [SerializeField] float notices = 5.5f;

    readonly HashSet<Worker> greeted = new HashSet<Worker>();
    Worker self;
    Transform boss;
    float bossSeenAt = float.NegativeInfinity;

    void Awake() => self = GetComponent<Worker>();

    void Start() => boss = Camera.main.transform;

    string News()
    {
        if (!floor.Connected)
        {
            return "The office system is still offline. I'll let everyone in once it's running.";
        }
        var idle = 0;
        var waiting = "";
        foreach (var worker in floor.Workers)
        {
            idle += worker.Info.state == "idle" ? 1 : 0;
            waiting = worker.Info.state == "waiting" ? worker.Info.name : waiting;
        }
        if (floor.Workers.Count == 0)
        {
            return "Nobody is in yet.";
        }
        var words = idle == floor.Workers.Count ? "Everyone's in, nice and quiet so far." : $"{floor.Workers.Count - idle} busy, {idle} free right now.";
        return waiting.Length > 0 ? $"{words} {waiting} needs your approval." : words;
    }

    static string Greeting()
    {
        var hour = System.DateTime.Now.Hour;
        return hour < 5 ? "Still up" : hour < 12 ? "Morning" : hour < 18 ? "Afternoon" : "Evening";
    }

    void Update()
    {
        if (!self.AtPost)
        {
            return;
        }
        if (InFront(boss.position, notices))
        {
            if (Time.time > bossSeenAt + 90f)
            {
                self.Say($"{Greeting()}, boss! {News()}");
            }
            bossSeenAt = Time.time;
            self.Greet();
        }
        foreach (var worker in floor.Workers)
        {
            if (!worker.IsSeated && InFront(worker.HeadPosition, 6.5f) && greeted.Add(worker))
            {
                self.Glance(worker.HeadPosition, 3f);
                if (self.Line.Length == 0)
                {
                    self.Say($"{Greeting()}, {worker.Info.name}!");
                }
            }
        }
        greeted.RemoveWhere(worker => worker == null);
    }

    bool InFront(Vector3 point, float distance)
    {
        var to = point - transform.position;
        to.y = 0f;
        return to.magnitude < distance && Vector3.Dot(to.normalized, transform.forward) > -0.1f;
    }
}
