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
    float lastHello = float.NegativeInfinity;
    bool bossNearby;

    void Awake() => self = GetComponent<Worker>();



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
        // The boss can approach reception from either side, or meet Vicky away from it.
        if (boss == null && Camera.main != null)
        {
            boss = Camera.main.transform;
        }
        if (boss != null)
        {
            var range = Vector3.Distance(self.HeadPosition, boss.position);
            if (range > notices + 1f)
            {
                bossNearby = false;
            }
            if (!bossNearby && range < notices && Time.time > lastHello + 30f)
            {
                bossNearby = true;
                lastHello = Time.time;
                self.Say($"{Greeting()}, boss! {News()}");
                self.Glance(boss.position, 3f);
                self.Greet();
            }
        }
    }
}
