using UnityEngine;

// The ground of the city: asphalt, lane marks, zebra crossings, trees and lamps along the pavements,
// benches and a bus stop. Marks, trees and lamps stop a few blocks out, where the haze begins.
public static class CityStreets
{
    const int Zone = 3;                          // blocks out from the office with marks and trees
    const float Half = CityMap.Road / 2f;
    const float Lamp = 10.5f;                    // from the middle of a street to a lamp post

    public static void Build(CityJoin join, System.Random random)
    {
        var ground = CityMap.Ground;
        var first = -CityBlocks.Edge;
        var last = CityBlocks.Edge + 1;
        for (var i = first; i <= last; i++)
        {
            var x = CityMap.StreetX(i);
            var z = CityMap.StreetZ(i);
            join.Box(CityPaint.Asphalt, new Vector3(x - Half, ground, CityMap.StreetZ(first)), new Vector3(x + Half, ground + 0.01f, CityMap.StreetZ(last)));
            join.Box(CityPaint.Asphalt, new Vector3(CityMap.StreetX(first), ground, z - Half), new Vector3(CityMap.StreetX(last), ground + 0.01f, z + Half));
        }

        for (var i = -Zone; i <= Zone + 1; i++)
        {
            for (var k = -Zone; k <= Zone; k++)
            {
                Dashes(join, true, CityMap.StreetX(i), CityMap.StreetZ(k) + Half, CityMap.StreetZ(k + 1) - Half);
                Dashes(join, false, CityMap.StreetZ(i), CityMap.StreetX(k) + Half, CityMap.StreetX(k + 1) - Half);
            }
        }

        // Zebra crossings on both sides of every crossing: bars run along the traffic and are spaced across it.
        for (var i = -2; i <= 3; i++)
        {
            for (var k = -2; k <= 3; k++)
            {
                var x = CityMap.StreetX(i);
                var z = CityMap.StreetZ(k);
                foreach (var side in new[] { -9.5f, 9.5f })
                {
                    for (var s = -4; s <= 4; s++)
                    {
                        var bar = x + s * 1.2f;
                        join.Box(CityPaint.Lane, new Vector3(bar - 0.3f, ground + 0.01f, z + side - 1.5f), new Vector3(bar + 0.3f, ground + 0.02f, z + side + 1.5f));
                        var across = z + s * 1.2f;
                        join.Box(CityPaint.Lane, new Vector3(x + side - 1.5f, ground + 0.01f, across - 0.3f), new Vector3(x + side + 1.5f, ground + 0.02f, across + 0.3f));
                    }
                }
            }
        }

        var pave = ground + CityMap.Kerb;
        for (var i = -Zone; i <= Zone + 1; i++)
        {
            for (var k = -Zone; k < Zone; k++)
            {
                foreach (var side in new[] { -1, 1 })
                {
                    var x = CityMap.StreetX(i) + side * CityMap.TreeLine;
                    for (var z = CityMap.StreetZ(k) + Half + 4f; z < CityMap.StreetZ(k + 1) - Half - 4f; z += CityMap.TreeGap * 1.5f)
                    {
                        Tree(join, random, new Vector3(x, pave, z));
                    }
                    var line = CityMap.StreetZ(i) + side * CityMap.TreeLine;
                    for (var x2 = CityMap.StreetX(k) + Half + 4f; x2 < CityMap.StreetX(k + 1) - Half - 4f; x2 += CityMap.TreeGap * 1.5f)
                    {
                        Tree(join, random, new Vector3(x2, pave, line));
                    }
                }
            }
        }

        for (var i = -2; i <= 3; i++)
        {
            for (var k = -2; k <= 2; k++)
            {
                foreach (var side in new[] { -1, 1 })
                {
                    var x = CityMap.StreetX(i) + side * Lamp;
                    for (var z = CityMap.StreetZ(k) + Half + 6f; z < CityMap.StreetZ(k + 1) - Half - 6f; z += 24f)
                    {
                        Post(join, new Vector3(x, ground, z), new Vector3(-side, 0f, 0f));
                    }
                    var line = CityMap.StreetZ(i) + side * Lamp;
                    for (var x2 = CityMap.StreetX(k) + Half + 6f; x2 < CityMap.StreetX(k + 1) - Half - 6f; x2 += 24f)
                    {
                        Post(join, new Vector3(x2, ground, line), new Vector3(0f, 0f, -side));
                    }
                }
            }
        }

        for (var i = -2; i <= 2; i++)
        {
            for (var k = -2; k <= 1; k++)
            {
                if (random.NextDouble() < 0.2)
                {
                    var side = random.Next(2) == 0 ? -1f : 1f;
                    Bench(join, new Vector3(CityMap.StreetX(i) + side * 9.8f, pave, CityMap.StreetZ(k) + 35f), false);
                }
            }
        }

        BusStop(join, new Vector3(16f, pave, CityMap.StreetZ(0) - 9.8f));
    }

    // Dashes down the middle and between the lanes of one street, along one block.
    static void Dashes(CityJoin join, bool northSouth, float line, float from, float to)
    {
        var ground = CityMap.Ground;
        foreach (var offset in new[] { -CityMap.Lane, 0f, CityMap.Lane })
        {
            var c = line + offset;
            for (var d = from + 2f; d + 3f < to; d += 7f)
            {
                if (northSouth)
                {
                    join.Box(CityPaint.Lane, new Vector3(c - 0.06f, ground + 0.01f, d), new Vector3(c + 0.06f, ground + 0.02f, d + 3f));
                }
                else
                {
                    join.Box(CityPaint.Lane, new Vector3(d, ground + 0.01f, c - 0.06f), new Vector3(d + 3f, ground + 0.02f, c + 0.06f));
                }
            }
        }
    }

    // A tree on the pavement: a trunk and two clusters of leaves in two shades.
    public static void Tree(CityJoin join, System.Random random, Vector3 at)
    {
        var tall = 2.6f + (float)random.NextDouble() * 0.8f;
        join.Box(CityPaint.Trunk, new Vector3(at.x - 0.11f, at.y, at.z - 0.11f), new Vector3(at.x + 0.11f, at.y + tall, at.z + 0.11f));
        var radius = 1.8f + (float)random.NextDouble() * 0.8f;
        var centre = new Vector3(at.x, at.y + tall + radius * 0.5f, at.z);
        join.Add(CityPaint.Leaves[random.Next(2)], Shapes.Ball(radius, 7), centre, new Vector3(1f, 0.85f, 1f), Quaternion.identity);
        join.Add(CityPaint.Leaves[random.Next(2)], Shapes.Ball(radius * 0.7f, 7), centre + new Vector3(radius * 0.6f, radius * 0.3f, -radius * 0.4f), Vector3.one, Quaternion.identity);
    }

    // A bench with a back, long along x or along z, with its feet on the ground at "at".
    public static void Bench(CityJoin join, Vector3 at, bool alongX)
    {
        var half = alongX ? new Vector3(0.9f, 0f, 0.25f) : new Vector3(0.25f, 0f, 0.9f);
        var back = alongX ? new Vector3(0f, 0f, 0.3f) : new Vector3(0.3f, 0f, 0f);
        join.Box(CityPaint.Wood, at + new Vector3(-half.x, 0.42f, -half.z), at + new Vector3(half.x, 0.48f, half.z));
        var rest = at + back + new Vector3(0f, 0.9f, 0f);
        var reach = alongX ? new Vector3(0.9f, 0.45f, 0.04f) : new Vector3(0.04f, 0.45f, 0.9f);
        join.Box(CityPaint.Wood, rest - reach, rest + reach);
        foreach (var side in new[] { -0.8f, 0.8f })
        {
            var foot = alongX ? new Vector3(side, 0f, 0f) : new Vector3(0f, 0f, side);
            join.Box(CityPaint.Metal, at + foot + new Vector3(-0.04f, 0f, -0.04f), at + foot + new Vector3(0.04f, 0.42f, 0.04f));
        }
    }

    // A glass shelter with a bench inside, and a sign on a post. Its open side faces north.
    static void BusStop(CityJoin join, Vector3 at)
    {
        var x = at.x;
        var y = at.y;
        var z = at.z;
        join.Box(CityPaint.Shelter, new Vector3(x - 1.3f, y, z - 0.94f), new Vector3(x + 1.3f, y + 2.3f, z - 0.86f));
        join.Box(CityPaint.Shelter, new Vector3(x - 1.3f, y, z - 0.94f), new Vector3(x - 1.26f, y + 2.3f, z + 0.04f));
        join.Box(CityPaint.Shelter, new Vector3(x + 1.26f, y, z - 0.94f), new Vector3(x + 1.3f, y + 2.3f, z + 0.04f));
        join.Box(CityPaint.Metal, new Vector3(x - 1.4f, y + 2.3f, z - 0.98f), new Vector3(x + 1.4f, y + 2.4f, z + 0.1f));
        Bench(join, new Vector3(x, y, z - 0.45f), true);
        join.Box(CityPaint.Metal, new Vector3(x + 1.8f, y, z - 0.05f), new Vector3(x + 1.9f, y + 2.8f, z + 0.05f));
        join.Box(CityPaint.Sign, new Vector3(x + 1.45f, y + 2.4f, z - 0.03f), new Vector3(x + 2.25f, y + 3f, z + 0.03f));
    }

    // A lamp post on the pavement, with its arm and head reaching out towards the street.
    static void Post(CityJoin join, Vector3 foot, Vector3 towards)
    {
        var pave = foot.y + CityMap.Kerb;
        join.Box(CityPaint.Metal, new Vector3(foot.x - 0.08f, pave, foot.z - 0.08f), new Vector3(foot.x + 0.08f, pave + 6.2f, foot.z + 0.08f));
        var a = new Vector3(foot.x, pave + 5.9f, foot.z);
        var b = new Vector3(foot.x + towards.x, pave + 6.05f, foot.z + towards.z);
        var thin = new Vector3(0.05f, 0f, 0.05f);
        join.Box(CityPaint.Metal, Vector3.Min(a, b) - thin, Vector3.Max(a, b) + thin);
        var head = new Vector3(foot.x + towards.x, pave + 5.95f, foot.z + towards.z);
        var size = new Vector3(Mathf.Abs(towards.x) * 0.3f + Mathf.Abs(towards.z) * 0.15f, 0.06f, Mathf.Abs(towards.z) * 0.3f + Mathf.Abs(towards.x) * 0.15f);
        join.Box(CityPaint.Lamp, head - size, head + size);
    }
}
