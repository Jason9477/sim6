using System.Collections.Generic;
using UnityEngine;

// A few still people on the pavement at the kerb of the crossings. They wait for their light, facing the road.
// While the light is red for them they turn their heads a little from side to side; when it is green they look
// straight at the road. Drawn with RenderMeshInstanced.
public class CrosswalkWaits : MonoBehaviour
{
    const float Hip = 0.86f;
    const float Gap = 0.5f;          // metres from the edge of the road to the pavement where they stand
    const float Spread = 1.5f;       // metres along the kerb in which they stand
    const float Chance = 0.35f;      // for each corner and each way of crossing
    const int Max = 500;             // people in all, so that each model fits in one draw call
    const float Turn = 12f;          // degrees to each side
    const float Glance = 0.6f;       // radians per second of the head turn
    const float Ease = 0.8f;         // how fast they start and stop looking around
    const float Sight = 250f;        // metres from the camera in which people are drawn

    struct Waiter
    {
        public Vector3 At;
        public Quaternion Facing;
        public int Crossing;
        public bool EastWest;
        public float Phase, Look, Size;
    }

    [HideInInspector] public Crossings crossings;
    [HideInInspector] public Material material;
    [HideInInspector] public Mesh[] bodies;
    [HideInInspector] public Mesh[] legs;

    Waiter[] waiters;
    Matrix4x4[][] places;
    Matrix4x4[][] steps;
    int[] bodyCount, legCount;
    RenderParams look;

    void Awake()
    {
        var found = new List<Waiter>();
        for (var i = 0; i < crossings.middles.Length && found.Count < Max; i++)
        {
            var middle = crossings.middles[i];
            var half = crossings.halves[i];
            var y = CityMap.Ground + CityMap.Kerb;
            foreach (var sx in new[] { -1f, 1f })
                foreach (var sz in new[] { -1f, 1f })
                    for (var across = 0; across < 2; across++)
                    {
                        if (Random.value > Chance || found.Count >= Max) continue;
                        // Waiting to cross the north-south road, they stand beside it and face across it.
                        // Waiting to cross the east-west road, they stand beside that one and face across it.
                        var eastWest = across == 0;
                        var toward = eastWest ? new Vector3(-sx, 0f, 0f) : new Vector3(0f, 0f, -sz);
                        var spread = Random.Range(Gap, Gap + Spread);
                        var at = eastWest
                            ? new Vector3(middle.x + sx * (half.x + Gap), y, middle.z + sz * (half.z + spread))
                            : new Vector3(middle.x + sx * (half.x + spread), y, middle.z + sz * (half.z + Gap));
                        found.Add(new Waiter
                        {
                            At = at, Facing = Quaternion.LookRotation(toward), Crossing = i, EastWest = eastWest,
                            Phase = Random.Range(0f, Mathf.PI * 2f), Look = 0f, Size = Random.Range(0.93f, 1.07f)
                        });
                    }
        }
        waiters = found.ToArray();
        if (waiters.Length == 0)
        {
            enabled = false;
            return;
        }

        var area = new Bounds(waiters[0].At, Vector3.zero);
        foreach (var waiter in waiters) area.Encapsulate(waiter.At);
        area.Expand(4f);
        look = new RenderParams(material) { layer = gameObject.layer, worldBounds = area };

        places = new Matrix4x4[bodies.Length][];
        bodyCount = new int[bodies.Length];
        for (var m = 0; m < bodies.Length; m++) places[m] = new Matrix4x4[waiters.Length];
        steps = new Matrix4x4[legs.Length][];
        legCount = new int[legs.Length];
        for (var m = 0; m < legs.Length; m++) steps[m] = new Matrix4x4[waiters.Length * 2];
    }

    // Where they stand and which way they face.
    public (Vector3[] feet, Quaternion[] facings) Standing() => (System.Array.ConvertAll(waiters, w => w.At), System.Array.ConvertAll(waiters, w => w.Facing));

    void Update()
    {
        var time = Mathf.Min(Time.deltaTime, 0.05f);
        var camera = Camera.main;
        var eye = camera != null ? camera.transform.position : Vector3.zero;
        var forward = camera != null ? camera.transform.forward : Vector3.forward;
        for (var m = 0; m < bodyCount.Length; m++) bodyCount[m] = 0;
        for (var m = 0; m < legCount.Length; m++) legCount[m] = 0;
        for (var i = 0; i < waiters.Length; i++)
        {
            Wait(i, time, eye, forward);
        }
        for (var m = 0; m < bodies.Length; m++)
        {
            if (bodyCount[m] > 0) Graphics.RenderMeshInstanced(look, bodies[m], 0, places[m], bodyCount[m]);
        }
        for (var m = 0; m < legs.Length; m++)
        {
            if (legCount[m] > 0) Graphics.RenderMeshInstanced(look, legs[m], 0, steps[m], legCount[m]);
        }
    }

    void Wait(int i, float time, Vector3 eye, Vector3 forward)
    {
        ref var waiter = ref waiters[i];
        var red = crossings.GreenLeft(waiter.Crossing, waiter.EastWest) <= 0f;
        waiter.Look = Mathf.MoveTowards(waiter.Look, red ? 1f : 0f, Ease * time);
        if (!CityView.Seen(waiter.At, eye, forward, Sight))
        {
            return;
        }

        var yaw = Mathf.Sin(Time.time * Glance + waiter.Phase) * Turn * waiter.Look;
        var facing = waiter.Facing * Quaternion.Euler(0f, yaw, 0f);
        var size = waiter.Size;
        var scale = new Vector3(size, size, size);
        var body = i % bodies.Length;
        places[body][bodyCount[body]++] = Matrix4x4.TRS(waiter.At, facing, scale);

        var right = facing * Vector3.right;
        var hip = waiter.At + Vector3.up * (Hip * size);
        var pair = i % legs.Length;
        var first = legCount[pair];
        steps[pair][first] = Matrix4x4.TRS(hip - right * (0.09f * size), facing, scale);
        steps[pair][first + 1] = Matrix4x4.TRS(hip + right * (0.09f * size), facing, scale);
        legCount[pair] += 2;
    }
}
