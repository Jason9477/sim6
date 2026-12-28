using System;
using UnityEngine;

// The ceiling lights all light the rooms, but only the ones nearest to the boss throw shadows.
// Shadows of people three rooms away cost a lot, and nobody sees them.
public class NearShadows : MonoBehaviour
{
    [SerializeField] int most = 4;

    Light[] lights;
    float[] distances;
    float next;

    void Start()
    {
        lights = Array.FindAll(GetComponentsInChildren<Light>(), l => l.type == LightType.Spot);
        distances = new float[lights.Length];
    }

    void Update()
    {
        if (Time.time < next || Camera.main == null)
        {
            return;
        }
        next = Time.time + 0.25f;
        // What lies ahead counts more than what is behind.
        var view = Camera.main.transform;
        var middle = view.position + view.forward * 2f;
        for (var i = 0; i < lights.Length; i++)
        {
            distances[i] = (lights[i].transform.position - middle).sqrMagnitude;
        }
        Array.Sort(distances, lights);
        for (var i = 0; i < lights.Length; i++)
        {
            var want = i < most ? LightShadows.Soft : LightShadows.None;
            if (lights[i].shadows != want)
            {
                lights[i].shadows = want;
            }
        }
    }
}
