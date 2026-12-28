using System.Collections.Generic;
using UnityEngine;

// Cars, taxis, vans and buses. They keep their lane and their distance, and stop at red lights.
public class Traffic : MonoBehaviour
{
    const float Pull = 1.7f;            // m/s2
    const float Hardest = 5f;           // braking
    const float Decides = 3.5f;         // who would have to brake harder than this drives on
    const float Headway = 1.3f;         // seconds behind the one in front
    const float Standing = 2.2f;        // metres between two cars in a queue
    const float Haze = 14f;             // metres in which they come and go at the ends of a lane

    struct Lane
    {
        public Vector3 From, Way;
        public Quaternion Facing;
        public float Length;
        public bool EastWest;
        public Crossings.Gate[] Gates;
    }

    struct Car
    {
        public int Lane, Lead, Kind, Slot;
        public float At, Speed, Wish, Length;
    }

    [HideInInspector] public Crossings crossings;
    [HideInInspector] public Material material;
    [HideInInspector] public Mesh[] models;
    [HideInInspector] public int[] counts;              // how many of each model
    [HideInInspector] public Vector3[] lanes;           // two each: where it starts and where it ends
    [HideInInspector] public float speed = 12f;
    [HideInInspector] public float stopBefore = 5f;     // from the roadway to the stop line: room for the zebra crossing

    Lane[] roads;
    Car[] cars;
    Matrix4x4[][] places;
    RenderParams look;

    void Awake()
    {
        roads = new Lane[lanes.Length / 2];
        var area = new Bounds(lanes[0], Vector3.zero);
        for (var i = 0; i < roads.Length; i++)
        {
            var from = lanes[i * 2];
            var to = lanes[i * 2 + 1];
            var way = (to - from).normalized;
            roads[i] = new Lane
            {
                From = from, Way = way, Facing = Quaternion.LookRotation(way), Length = Vector3.Distance(from, to),
                EastWest = Crossings.IsEastWest(way), Gates = crossings.On(from, to, stopBefore)
            };
            area.Encapsulate(from);
            area.Encapsulate(to);
        }
        area.Expand(10f);
        look = new RenderParams(material) { layer = gameObject.layer, worldBounds = area };
        Fill();
    }

    // Mixes the models and spreads them over the lanes. Long lanes get more.
    void Fill()
    {
        var kinds = new List<int>();
        places = new Matrix4x4[models.Length][];
        for (var kind = 0; kind < models.Length; kind++)
        {
            places[kind] = new Matrix4x4[counts[kind]];
            for (var i = 0; i < counts[kind]; i++)
            {
                kinds.Insert(Random.Range(0, kinds.Count + 1), kind);
            }
        }
        var total = 0f;
        foreach (var road in roads)
        {
            total += road.Length;
        }

        cars = new Car[kinds.Count];
        var slots = new int[models.Length];
        var first = 0;
        var passed = 0f;
        for (var lane = 0; lane < roads.Length; lane++)
        {
            var length = roads[lane].Length;
            passed += length;
            var end = Mathf.RoundToInt(kinds.Count * passed / total);
            for (var i = first; i < end; i++)
            {
                // The first one is the farthest along, and follows the last one around.
                var kind = kinds[i];
                var wish = speed * Random.Range(0.85f, 1.15f);
                cars[i] = new Car
                {
                    Lane = lane, Kind = kind, Slot = slots[kind]++, Lead = i == first ? end - 1 : i - 1,
                    At = length * (end - i - Random.Range(0.1f, 0.6f)) / (end - first),
                    Speed = wish, Wish = wish, Length = models[kind].bounds.size.z
                };
            }
            first = end;
        }
    }

    void Update()
    {
        var time = Mathf.Min(Time.deltaTime, 0.05f);
        for (var i = 0; i < cars.Length; i++)
        {
            Drive(i, time);
        }
        for (var kind = 0; kind < models.Length; kind++)
        {
            if (places[kind].Length > 0)
            {
                Graphics.RenderMeshInstanced(look, models[kind], 0, places[kind]);
            }
        }
    }

    void Drive(int i, float time)
    {
        ref var car = ref cars[i];
        ref var lead = ref cars[car.Lead];
        ref var lane = ref roads[car.Lane];
        var gap = car.Lead == i ? lane.Length : Mathf.Repeat(lead.At - car.At, lane.Length) - (lead.Length + car.Length) / 2f;
        var push = Follow(car.Speed, car.Wish, gap, lead.Speed);
        foreach (var gate in lane.Gates)
        {
            var left = gate.From - car.Length / 2f - car.At;
            if (left <= 0f)
            {
                continue;
            }
            // Only the next light counts. Somebody who cannot stop in time drives on.
            if (crossings.GreenLeft(gate.Crossing, lane.EastWest) <= 0f && car.Speed * car.Speed < 2f * Decides * left)
            {
                push = Mathf.Min(push, Follow(car.Speed, car.Wish, left + 1.5f, 0f));
            }
            break;
        }

        car.Speed = Mathf.Max(0f, car.Speed + Mathf.Max(push, -Hardest) * time);
        car.At += car.Speed * time;
        if (car.At > lane.Length)
        {
            car.At -= lane.Length;
        }
        var shown = Mathf.SmoothStep(0f, 1f, Mathf.Min(car.At, lane.Length - car.At) / Haze);
        places[car.Kind][car.Slot] = Matrix4x4.TRS(lane.From + lane.Way * car.At, lane.Facing, Vector3.one * shown);
    }

    // The "intelligent driver model": pull away gently, and brake in time for whoever is in front.
    static float Follow(float speed, float wish, float gap, float leadSpeed)
    {
        var keep = Standing + Mathf.Max(0f, speed * Headway + speed * (speed - leadSpeed) * 0.25f);
        var free = speed / wish;
        var near = keep / Mathf.Max(gap, 0.1f);
        return Pull * (1f - free * free * free * free - near * near);
    }
}
