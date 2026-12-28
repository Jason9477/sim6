using UnityEngine;

// Small flocks that circle above the streets, flap for a while and glide, and pass the windows.
// A flock that is out of view keeps its place but is not drawn.
public class Birds : MonoBehaviour
{
    const float Gravity = 9.8f;
    const float Shoulder = 0.05f;
    const float Sight = 300f;

    struct Bird
    {
        public int Flock;
        public float Behind, Aside, Above, Size;    // its place in the flock, in metres
        public float Beat, Rate, Mood;
    }

    [HideInInspector] public Mesh body;
    [HideInInspector] public Mesh leftWing;
    [HideInInspector] public Mesh rightWing;
    [HideInInspector] public Material material;
    [HideInInspector] public Vector3[] ways;        // closed loops, one after the other, in steps of the same length
    [HideInInspector] public int steps = 96;        // in each loop
    [HideInInspector] public int birdsInFlock = 14;
    [HideInInspector] public float speed = 10f;

    Bird[] birds;
    float[] lean;       // degrees, at every step
    float[] stride;     // metres in a step, for each loop
    float[] at;         // the step each flock has come to
    Vector3[] middles;  // the middle of each loop
    Matrix4x4[] bodies;
    Matrix4x4[] lefts;
    Matrix4x4[] rights;
    RenderParams look;

    void Awake()
    {
        var flocks = ways.Length / steps;
        at = new float[flocks];
        stride = new float[flocks];
        middles = new Vector3[flocks];
        for (var i = 0; i < flocks; i++)
        {
            at[i] = Random.Range(0f, steps);
            stride[i] = Vector3.Distance(ways[i * steps], ways[i * steps + 1]);
            for (var k = 0; k < steps; k++)
            {
                middles[i] += ways[i * steps + k] / steps;
            }
        }

        lean = new float[ways.Length];
        var area = new Bounds(ways[0], Vector3.zero);
        for (var i = 0; i < ways.Length; i++)
        {
            var turn = Vector3.SignedAngle(Flat(ways[i] - Near(i, -1)), Flat(Near(i, 1) - ways[i]), Vector3.up) * Mathf.Deg2Rad;
            lean[i] = -Mathf.Atan(speed * speed * turn / stride[i / steps] / Gravity) * Mathf.Rad2Deg;
            area.Encapsulate(ways[i]);
        }
        area.Expand(20f);
        look = new RenderParams(material) { layer = gameObject.layer, worldBounds = area };

        birds = new Bird[flocks * birdsInFlock];
        bodies = new Matrix4x4[birds.Length];
        lefts = new Matrix4x4[birds.Length];
        rights = new Matrix4x4[birds.Length];
        for (var i = 0; i < birds.Length; i++)
        {
            birds[i] = new Bird
            {
                Flock = i / birdsInFlock,
                Behind = i % birdsInFlock * 1.1f + Random.Range(0f, 0.8f),
                Aside = Random.Range(-2.6f, 2.6f),
                Above = Random.Range(-1.3f, 1.3f),
                Size = Random.Range(0.9f, 1.1f),
                Beat = Random.Range(0f, Mathf.PI * 2f),
                Rate = Random.Range(17f, 21f),
                Mood = Random.Range(0f, 4f)
            };
        }
    }

    void Update()
    {
        for (var i = 0; i < at.Length; i++)
        {
            at[i] = Mathf.Repeat(at[i] + speed * Time.deltaTime / stride[i], steps);
        }
        var camera = Camera.main;
        var eye = camera != null ? camera.transform.position : Vector3.zero;
        var forward = camera != null ? camera.transform.forward : Vector3.forward;
        var shown = 0;
        for (var flock = 0; flock < at.Length; flock++)
        {
            if (!CityView.Seen(middles[flock], eye, forward, Sight))
            {
                continue;
            }
            for (var j = 0; j < birdsInFlock; j++)
            {
                Fly(flock * birdsInFlock + j, shown++);
            }
        }
        if (shown == 0)
        {
            return;
        }
        Graphics.RenderMeshInstanced(look, body, 0, bodies, shown);
        Graphics.RenderMeshInstanced(look, leftWing, 0, lefts, shown);
        Graphics.RenderMeshInstanced(look, rightWing, 0, rights, shown);
    }

    void Fly(int i, int slot)
    {
        ref var bird = ref birds[i];
        var along = Mathf.Repeat(at[bird.Flock] - bird.Behind / stride[bird.Flock], steps);
        var step = Mathf.Min((int)along, steps - 1);
        var f = along - step;
        step += bird.Flock * steps;

        // A smooth curve through the four nearest steps.
        Vector3 p0 = Near(step, -1), p1 = ways[step], p2 = Near(step, 1), p3 = Near(step, 2);
        var a = p2 - p0;
        var b = 2f * p0 - 5f * p1 + 4f * p2 - p3;
        var c = 3f * p1 - p0 - 3f * p2 + p3;
        var place = p1 + 0.5f * f * (a + f * (b + f * c));
        var ahead = a + f * (2f * b + 3f * f * c);

        // The whole flock flaps and glides at about the same time.
        var time = Time.time + bird.Mood;
        var flap = Mathf.SmoothStep(0f, 1f, Mathf.Sin(time * 0.5f + bird.Flock * 2f) * 1.5f + 0.5f);
        bird.Beat = Mathf.Repeat(bird.Beat + bird.Rate * Time.deltaTime, Mathf.PI * 2f);
        var beat = Mathf.Sin(bird.Beat) * flap;
        var aside = Vector3.Cross(Vector3.up, ahead).normalized;
        place += aside * (bird.Aside + 0.6f * Mathf.Sin(time * 0.61f + i));
        place.y += bird.Above + 0.4f * Mathf.Sin(time * 0.43f + i * 2f) - 0.02f * beat;

        var facing = Quaternion.LookRotation(ahead) * Quaternion.AngleAxis(Mathf.Lerp(lean[step], lean[Index(step, 1)], f), Vector3.forward);
        var size = Vector3.one * bird.Size;
        var shoulder = facing * new Vector3(Shoulder * bird.Size, 0f, 0f);
        var wing = 8f + 34f * beat;
        bodies[slot] = Matrix4x4.TRS(place, facing, size);
        lefts[slot] = Matrix4x4.TRS(place - shoulder, facing * Quaternion.AngleAxis(-wing, Vector3.forward), size);
        rights[slot] = Matrix4x4.TRS(place + shoulder, facing * Quaternion.AngleAxis(wing, Vector3.forward), size);
    }

    // The loops are closed: after the last step comes the first.
    int Index(int i, int further)
    {
        var first = i / steps * steps;
        return first + (i - first + further + steps) % steps;
    }

    Vector3 Near(int i, int further) => ways[Index(i, further)];

    static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
}
