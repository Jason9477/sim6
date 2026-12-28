using UnityEngine;

// Whether a point of the city is in front of the camera, or just beside it, and close enough to see.
public static class CityView
{
    const float Behind = 15f;

    public static bool Seen(Vector3 at, Vector3 eye, Vector3 forward, float reach)
    {
        var away = at - eye;
        return away.sqrMagnitude < reach * reach && Vector3.Dot(away, forward) > -Behind;
    }
}
