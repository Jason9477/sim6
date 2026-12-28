using System.Collections.Generic;
using UnityEngine;

// The road crossings of the city and their lights. The two directions take turns, cars and people alike.
public class Crossings : MonoBehaviour
{
    public const float Green = 20f;
    const float Turn = 25f;         // green, then five seconds in which the crossing empties

    // One crossing on somebody's way, in metres from where the way starts.
    public struct Gate
    {
        public float From, To;
        public int Crossing;
    }

    [HideInInspector] public Vector3[] middles;
    [HideInInspector] public Vector3[] halves;      // half of the roadway: x of the road going north, z of the road going east
    [HideInInspector] public float sidewalk = 4f;

    public static bool IsEastWest(Vector3 way) => Mathf.Abs(way.x) > Mathf.Abs(way.z);

    // Seconds of green left for this direction. Zero or less: stop.
    public float GreenLeft(int crossing, bool eastWest)
    {
        return Green - Mathf.Repeat(Time.time + crossing * 7.3f + (eastWest ? 0f : Turn), Turn * 2f);
    }

    // The crossings on a straight way, in the order one meets them.
    public Gate[] On(Vector3 from, Vector3 to, float before)
    {
        var way = (to - from).normalized;
        var length = Vector3.Distance(from, to);
        var eastWest = IsEastWest(way);
        var gates = new List<Gate>();
        for (var i = 0; i < middles.Length; i++)
        {
            var apart = middles[i] - from;
            apart.y = 0f;
            var along = Vector3.Dot(apart, way);
            var half = (eastWest ? halves[i].x : halves[i].z) + before;
            var beside = (eastWest ? halves[i].z : halves[i].x) + sidewalk;
            if ((apart - way * along).magnitude < beside && along > half && along < length)
            {
                gates.Add(new Gate { From = along - half, To = along + half, Crossing = i });
            }
        }
        gates.Sort((a, b) => a.From.CompareTo(b.From));
        return gates.ToArray();
    }
}
