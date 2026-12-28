using System.Collections;
using UnityEngine;

// Flies past now and then: the airliner high up, and the helicopter, which keeps going round its loop.
public class Aircraft : MonoBehaviour
{
    const float Gravity = 9.8f;

    [HideInInspector] public GameObject model;
    [HideInInspector] public Transform mainRotor;       // none on the airliner
    [HideInInspector] public Transform tailRotor;
    [HideInInspector] public AudioSource engine;
    [HideInInspector] public Vector3[] routes;          // four points each: from, two that bend the way, to
    [HideInInspector] public bool loop;                 // the routes one after the other, with no pause
    [HideInInspector] public float speed = 32f;
    [HideInInspector] public float noseUp = -4f;
    [HideInInspector] public float loudness = 0.3f;
    [HideInInspector] public float firstPause = 40f;
    [HideInInspector] public float shortPause = 120f;
    [HideInInspector] public float longPause = 300f;

    int route = -1;
    bool back;

    IEnumerator Start()
    {
        model.SetActive(false);
        yield return new WaitForSeconds(firstPause);
        while (true)
        {
            route = loop ? (route + 1) % (routes.Length / 4) : Random.Range(0, routes.Length / 4);
            back = !loop && Random.value < 0.5f;
            yield return Fly();
            if (!loop)
            {
                yield return new WaitForSeconds(Random.Range(shortPause, longPause));
            }
        }
    }

    IEnumerator Fly()
    {
        var t = 0f;
        Place(t);
        model.SetActive(true);
        if (engine != null && !engine.isPlaying)
        {
            engine.Play();
        }
        while (t < 1f)
        {
            var length = Place(t);
            if (mainRotor != null)
            {
                mainRotor.Rotate(0f, 900f * Time.deltaTime, 0f);
                tailRotor.Rotate(1500f * Time.deltaTime, 0f, 0f);
            }
            yield return null;
            t += speed * Time.deltaTime / length;
        }
        if (!loop)
        {
            model.SetActive(false);
            if (engine != null)
            {
                engine.Stop();
            }
        }
    }

    Vector3 Point(int i) => routes[route * 4 + (back ? 3 - i : i)];

    // Puts it at t on the curve, leaning into the bend. Returns how many metres a whole t is here.
    float Place(float t)
    {
        Vector3 a = Point(0), b = Point(1), c = Point(2), d = Point(3);
        var s = 1f - t;
        var way = 3f * (s * s * (b - a) + 2f * s * t * (c - b) + t * t * (d - c));
        var bend = 6f * (s * (a - 2f * b + c) + t * (b - 2f * c + d));
        var flat = new Vector2(way.x, way.z).magnitude;
        var turn = (bend.x * way.z - way.x * bend.z) / (flat * flat * flat);
        var lean = -Mathf.Atan(speed * speed * turn / Gravity) * Mathf.Rad2Deg;
        transform.SetPositionAndRotation(s * s * s * a + 3f * s * s * t * b + 3f * s * t * t * c + t * t * t * d,
            Quaternion.LookRotation(way) * Quaternion.Euler(-noseUp, 0f, lean));

        // It comes out of the haze and goes back into it. A loop stays in view all the way round.
        var shown = loop ? 1f : Mathf.SmoothStep(0f, 1f, Mathf.Min(t, s) * 12f);
        transform.localScale = Vector3.one * shown;
        if (engine != null)
        {
            engine.volume = loudness * shown;
        }
        return way.magnitude;
    }
}
