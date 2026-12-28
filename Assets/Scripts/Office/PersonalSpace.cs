using System.Collections.Generic;
using UnityEngine;

// Nobody stands inside anybody else: people on their feet step aside for each other and for the boss.
public class PersonalSpace : MonoBehaviour
{
    const float Between = 0.64f;
    const float FromBoss = 0.62f;
    const float FromSitting = 0.46f;

    readonly List<Worker> people = new List<Worker>();
    OfficeFloor floor;
    BossController boss;

    public void Initialize(OfficeFloor owner) => floor = owner;

    void LateUpdate()
    {
        people.Clear();
        foreach (var worker in floor.Everyone)
        {
            if (worker != null && worker.isActiveAndEnabled && !worker.IsDown)
            {
                people.Add(worker);
            }
        }
        for (var i = 0; i < people.Count; i++)
        {
            for (var j = i + 1; j < people.Count; j++)
            {
                Part(people[i], people[j]);
            }
        }
        boss = boss != null ? boss : FindFirstObjectByType<BossController>();
        if (boss == null || boss.Sitting != null)
        {
            return;
        }
        foreach (var worker in people)
        {
            if (worker.OnFeet && !worker.WithBoss)
            {
                var way = Gap(boss.transform.position, worker.transform.position, FromBoss, worker.GetHashCode());
                worker.Nudge(way);
            }
        }
    }

    static void Part(Worker a, Worker b)
    {
        if (!a.OnFeet && !b.OnFeet)
        {
            return;
        }
        var need = a.OnFeet && b.OnFeet ? Between : FromSitting;
        var way = Gap(a.transform.position, b.transform.position, need, a.GetHashCode());
        if (way == Vector3.zero)
        {
            return;
        }
        // Whoever is walking gives way. Two alike share it.
        var share = !b.OnFeet ? 0f : !a.OnFeet ? 1f : a.Goal.HasValue == b.Goal.HasValue ? 0.5f : b.Goal.HasValue ? 0.8f : 0.2f;
        a.Nudge(-way * (1f - share));
        b.Nudge(way * share);
    }

    // The step that takes b out of a's space, smoothly, with a little to the side so that nobody gets stuck head-on.
    static Vector3 Gap(Vector3 a, Vector3 b, float need, int odd)
    {
        var way = b - a;
        way.y = 0f;
        var distance = way.magnitude;
        if (distance >= need)
        {
            return Vector3.zero;
        }
        way = distance > 0.02f ? way / distance : Quaternion.Euler(0f, odd * 47f, 0f) * Vector3.forward;
        var side = Vector3.Cross(Vector3.up, way) * 0.35f;
        return (way + side) * ((need - distance) * (1f - Mathf.Exp(-9f * Time.deltaTime)));
    }
}
