using UnityEngine;

// The street grid outside. Our tower stands in block (0, 0), between streets 0 and 1 in both
// directions. Every street has four lanes, a sidewalk on each side, and cars drive on the right.
public static class CityMap
{
    public const float Ground = -42f;                   // the asphalt
    public const float Kerb = 0.15f;                    // sidewalks and squares are this much higher
    public const float BlockX = 88f, BlockZ = 70f;      // from the middle of one street to the next
    public const float FirstX = -24f, FirstZ = -24f;    // the crossing south-west of our tower
    public const float Road = 14f;                      // from kerb to kerb
    public const float Lane = 3.5f;
    public const float Sidewalk = 5f;
    public const float Corner = 3f;                     // radius of the kerb at a crossing
    public const float Zebra = 3f;                      // its middle is the middle line of the sidewalk
    public const float StopLine = 12.5f;                // from the middle of a crossing to the front of the first waiting car
    public const float TreeLine = 8.2f;                 // from the middle of a street to its trees
    public const float TreeGap = 8f;
    public const int Reach = 4;                         // lanes run this many blocks past ours, into the haze

    // A straight line on the ground. In a lane, cars drive from From to To.
    public readonly struct Line
    {
        public readonly Vector3 From, To;

        public Line(Vector3 from, Vector3 to)
        {
            From = from;
            To = to;
        }

        public Vector3 Direction => (To - From).normalized;
        public float Length => Vector3.Distance(From, To);
    }

    // The middle of a street that runs north, and of one that runs east.
    public static float StreetX(int index) => FirstX + index * BlockX;
    public static float StreetZ(int index) => FirstZ + index * BlockZ;

    // Rings = 1 is the four streets around our block. Every further ring adds one on each side.
    public static Line[] Lanes(int rings) => Lines(rings, Ground, -1.5f * Lane, -0.5f * Lane, 0.5f * Lane, 1.5f * Lane);

    // Middle lines of the sidewalks. They run straight on over the zebra crossings: see Height.
    public static Line[] Sidewalks(int rings) => Lines(rings, Ground + Kerb, -(Road + Sidewalk) / 2f, (Road + Sidewalk) / 2f);

    // The asphalt, or the sidewalk above it.
    public static float Height(float x, float z)
    {
        var onRoad = Mathf.Abs(FromStreet(x - FirstX, BlockX)) < Road / 2f || Mathf.Abs(FromStreet(z - FirstZ, BlockZ)) < Road / 2f;
        return onRoad ? Ground : Ground + Kerb;
    }

    static float FromStreet(float at, float block) => Mathf.Repeat(at + block / 2f, block) - block / 2f;

    static Line[] Lines(int rings, float height, params float[] beside)
    {
        var lines = new Line[rings * 4 * beside.Length];
        var count = 0;
        var south = StreetZ(-Reach) - BlockZ / 2f;
        var north = StreetZ(Reach + 1) + BlockZ / 2f;
        var west = StreetX(-Reach) - BlockX / 2f;
        var east = StreetX(Reach + 1) + BlockX / 2f;
        for (var street = 1 - rings; street <= rings; street++)
        {
            foreach (var side in beside)
            {
                // North on the east side of a street, and west on the north side.
                var x = StreetX(street) + side;
                var z = StreetZ(street) + side;
                lines[count++] = side > 0f
                    ? new Line(new Vector3(x, height, south), new Vector3(x, height, north))
                    : new Line(new Vector3(x, height, north), new Vector3(x, height, south));
                lines[count++] = side > 0f
                    ? new Line(new Vector3(east, height, z), new Vector3(west, height, z))
                    : new Line(new Vector3(west, height, z), new Vector3(east, height, z));
            }
        }
        return lines;
    }
}
