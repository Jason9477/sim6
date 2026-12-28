using UnityEngine;

// Very simple people, far below. They walk along the sidewalks, wait at the curb and cross when it is green.
// Some walk in pairs, side by side. Everybody keeps walking; only the ones in view are sent to the GPU.
public class Pedestrians : MonoBehaviour
{
    const float Hip = 0.86f;
    const float Pace = 0.72f;       // metres in a step
    const float Swing = 27f;        // degrees, each leg
    const float Ease = 1.6f;        // m/s2, slowing down for the curb
    const float Haze = 6f;          // metres in which they come and go at the ends of a sidewalk
    const float Sight = 250f;       // metres from the camera in which people are drawn
    const float PairChance = 0.3f;  // for every second person

    struct Line
    {
        public Vector3 From, Way, Right;
        public Quaternion Facing;
        public float Length;
        public bool EastWest;
        public Crossings.Gate[] Gates;
    }

    struct Walker
    {
        public int Line;
        public float At, Speed, Wish, Step;
        public float Aside, Hold, Size;     // right of the middle, how far from the curb they wait, how tall
    }

    [HideInInspector] public Crossings crossings;
    [HideInInspector] public Material material;
    [HideInInspector] public Mesh[] bodies;
    [HideInInspector] public Mesh[] legs;
    [HideInInspector] public Vector3[] sidewalks;   // two each: one end and the other
    [HideInInspector] public int people = 150;
    [HideInInspector] public float width = 1.2f;    // how far from the middle of the sidewalk they walk

    Line[] lines;
    Walker[] walkers;
    Matrix4x4[][] places;
    Matrix4x4[][] steps;
    int[] bodyCount, legCount;
    RenderParams look;

    void Awake()
    {
        // Every sidewalk is walked both ways, and everybody keeps to the right.
        lines = new Line[sidewalks.Length];
        var area = new Bounds(sidewalks[0], Vector3.zero);
        var total = 0f;
        for (var i = 0; i < lines.Length; i++)
        {
            var from = sidewalks[i];
            var to = sidewalks[i % 2 == 0 ? i + 1 : i - 1];
            var way = (to - from).normalized;
            lines[i] = new Line
            {
                From = from, Way = way, Right = Vector3.Cross(Vector3.up, way), Facing = Quaternion.LookRotation(way),
                Length = Vector3.Distance(from, to), EastWest = Crossings.IsEastWest(way), Gates = crossings.On(from, to, 0f)
            };
            total += lines[i].Length;
            area.Encapsulate(from);
        }
        area.Expand(10f);
        look = new RenderParams(material) { layer = gameObject.layer, worldBounds = area };

        places = Room(bodies.Length, 1);
        steps = Room(legs.Length, 2);
        bodyCount = new int[bodies.Length];
        legCount = new int[legs.Length];
        walkers = new Walker[people];
        var line = 0;
        var passed = 0f;
        for (var i = 0; i < people; i++)
        {
            var at = total * (i + Random.value) / people;
            while (line < lines.Length - 1 && at > passed + lines[line].Length)
            {
                passed += lines[line].Length;
                line++;
            }
            var wish = Random.Range(1.2f, 1.6f);
            walkers[i] = new Walker
            {
                Line = line, At = at - passed, Speed = wish, Wish = wish, Step = Random.Range(0f, Mathf.PI * 2f),
                Aside = Random.Range(0.2f, width), Hold = Random.Range(0.3f, 2f), Size = Random.Range(0.93f, 1.07f)
            };
        }
        // A partner walks at the same place, beside the one before, with the same pace and steps.
        for (var i = 1; i < people; i += 2)
        {
            if (Random.value < PairChance)
            {
                walkers[i] = walkers[i - 1];
                walkers[i].Aside -= 0.55f;
                walkers[i].Size = Random.Range(0.93f, 1.07f);
            }
        }
    }

    // The matrices for each model, when the models are handed out one after the other.
    Matrix4x4[][] Room(int models, int each)
    {
        var room = new Matrix4x4[models][];
        for (var i = 0; i < models; i++)
        {
            room[i] = new Matrix4x4[(people + models - 1 - i) / models * each];
        }
        return room;
    }

    void Update()
    {
        var time = Mathf.Min(Time.deltaTime, 0.05f);
        var camera = Camera.main;
        var eye = camera != null ? camera.transform.position : Vector3.zero;
        var forward = camera != null ? camera.transform.forward : Vector3.forward;
        for (var i = 0; i < bodyCount.Length; i++)
        {
            bodyCount[i] = 0;
        }
        for (var i = 0; i < legCount.Length; i++)
        {
            legCount[i] = 0;
        }
        for (var i = 0; i < walkers.Length; i++)
        {
            Walk(i, time, eye, forward);
        }
        for (var i = 0; i < bodies.Length; i++)
        {
            if (bodyCount[i] > 0)
            {
                Graphics.RenderMeshInstanced(look, bodies[i], 0, places[i], bodyCount[i]);
            }
        }
        for (var i = 0; i < legs.Length; i++)
        {
            if (legCount[i] > 0)
            {
                Graphics.RenderMeshInstanced(look, legs[i], 0, steps[i], legCount[i]);
            }
        }
    }

    void Walk(int i, float time, Vector3 eye, Vector3 forward)
    {
        ref var walker = ref walkers[i];
        ref var line = ref lines[walker.Line];
        var wish = walker.Wish;
        foreach (var gate in line.Gates)
        {
            var left = gate.From - walker.Hold - walker.At;
            if (left < 0f)
            {
                continue;
            }
            // Only the next curb counts. They set off when there is time to reach the other side.
            var needs = Mathf.Clamp((gate.To - gate.From) / walker.Wish - 3f, 0f, Crossings.Green - 4f);
            if (crossings.GreenLeft(gate.Crossing, line.EastWest) <= needs)
            {
                wish = Mathf.Min(wish, Mathf.Sqrt(2f * Ease * Mathf.Max(0f, left - 0.1f)));
            }
            break;
        }

        walker.Speed = Mathf.MoveTowards(walker.Speed, wish, Ease * 1.5f * time);
        walker.At += walker.Speed * time;
        if (walker.At > line.Length)
        {
            walker.At -= line.Length;
        }
        walker.Step = Mathf.Repeat(walker.Step + walker.Speed * time / Pace * Mathf.PI, Mathf.PI * 2f);

        var size = walker.Size * Mathf.SmoothStep(0f, 1f, Mathf.Min(walker.At, line.Length - walker.At) / Haze);
        var at = line.From + line.Way * walker.At + line.Right * walker.Aside;
        if (size < 0.01f || !CityView.Seen(at, eye, forward, Sight))
        {
            return;
        }
        var scale = new Vector3(size, size, size);
        var body = i % bodies.Length;
        places[body][bodyCount[body]++] = Matrix4x4.TRS(at, line.Facing, scale);

        var swing = Mathf.Sin(walker.Step) * Swing * Mathf.Clamp01(walker.Speed / walker.Wish);
        var hip = at + Vector3.up * (Hip * size);
        var pair = i % legs.Length;
        var first = legCount[pair];
        steps[pair][first] = Matrix4x4.TRS(hip - line.Right * (0.09f * size), line.Facing * Quaternion.AngleAxis(swing, Vector3.right), scale);
        steps[pair][first + 1] = Matrix4x4.TRS(hip + line.Right * (0.09f * size), line.Facing * Quaternion.AngleAxis(-swing, Vector3.right), scale);
        legCount[pair] += 2;
    }
}
