using UnityEditor;
using UnityEngine;

// The buildings. Near ones have windows set back 0.25 m behind frames, ledges, shops with awnings,
// and things on the roof. Middle ones use a picture for the windows. Far ones are plain towers
// that fade into the haze.
public static class CityBuildings
{
    const float Set = 0.25f;                 // the windows sit this far behind the frames
    const float Bay = 3.2f, Floor = 3.6f;    // the facade picture: four bays and four floors
    static readonly int[] MaxFloors = { 22, 14, 10, 14, 18 };   // glass, stone, brick, concrete, dark metal

    sealed class Look
    {
        public Material Facade, Frame, Cap;
        public Vector2 Shift;
        public bool Detailed, Roof;
    }

    // The office's own tower, from the podium up to the office floor. The office floor is at y 0.
    public static void Office(CityJoin join, System.Random random)
    {
        var ground = CityMap.Ground;
        join.Box(CityPaint.Stone, new Vector3(-2f, ground, -2f), new Vector3(40f, ground + 4.6f, 23f));
        Tower(join, random, 0f, 0f, 37.5f, 21f, ground + 4.6f, -0.15f, 0, true, false);
    }

    // A house near the office: five kinds, set-back frames, ledges, shops, awnings and roof things.
    public static void Near(CityJoin join, System.Random random, float x0, float z0, float x1, float z1)
    {
        var kind = random.Next(5);
        var bottom = CityMap.Ground + CityMap.Kerb;
        var top = bottom + random.Next(6, MaxFloors[kind] + 1) * Floor;
        Tower(join, random, x0, z0, x1, z1, bottom, top, kind, true, true);
    }

    // A house further out: the windows come from the picture, with a roof and a shop front.
    public static void Middle(CityJoin join, System.Random random, float x0, float z0, float x1, float z1)
    {
        var kind = random.Next(5);
        var bottom = CityMap.Ground + CityMap.Kerb;
        var top = bottom + random.Next(8, 25) * Floor;
        Tower(join, random, x0, z0, x1, z1, bottom, top, kind, false, true);
    }

    // A tower on the horizon: one or two blocks of different heights, in the haze.
    public static void Far(CityJoin join, System.Random random, float x0, float z0, float x1, float z1)
    {
        var bottom = CityMap.Ground + CityMap.Kerb;
        var top = bottom + random.Next(10, 60) * Floor;
        var material = CityPaint.Far[random.Next(CityPaint.Far.Length)];
        var shift = new Vector2(random.Next(4) * Bay, random.Next(4) * Floor);
        join.Box(material, new Vector3(x0, bottom, z0), new Vector3(x1, top, z1), shift);
        if (random.NextDouble() < 0.5)
        {
            var insetX = (x1 - x0) * 0.2f;
            var insetZ = (z1 - z0) * 0.2f;
            var higher = top + random.Next(1, 8) * Floor;
            join.Box(material, new Vector3(x0 + insetX, top, z0 + insetZ), new Vector3(x1 - insetX, higher, z1 - insetZ), shift);
        }
    }

    static void Tower(CityJoin join, System.Random random, float x0, float z0, float x1, float z1, float bottom, float top, int kind, bool detailed, bool roof)
    {
        var look = new Look
        {
            Facade = CityPaint.Facades[kind * 2 + random.Next(2)],
            Frame = CityPaint.Frames[kind],
            Cap = kind == 1 ? CityPaint.Stone : CityPaint.Concrete,
            Shift = new Vector2(random.Next(4) * Bay, random.Next(4) * Floor),
            Detailed = detailed,
            Roof = roof
        };
        if (bottom < CityMap.Ground + 1f)
        {
            Shops(join, random, x0, z0, x1, z1, bottom);
        }
        // A tall house may step back once, so its top is smaller than its base.
        var step = roof && top - bottom > 30f && random.NextDouble() < 0.5
            ? bottom + (top - bottom) * (0.5f + 0.2f * (float)random.NextDouble())
            : top;
        Volume(join, random, look, x0, z0, x1, z1, bottom, step);
        if (step < top)
        {
            Volume(join, random, look, x0 + 3f, z0 + 3f, x1 - 3f, z1 - 3f, step, top);
        }
    }

    static void Volume(CityJoin join, System.Random random, Look look, float x0, float z0, float x1, float z1, float bottom, float top)
    {
        var inset = look.Detailed ? Set : 0f;
        join.Box(look.Facade, new Vector3(x0 + inset, bottom, z0 + inset), new Vector3(x1 - inset, top, z1 - inset), look.Shift);
        if (look.Detailed)
        {
            Frames(join, look.Frame, x0, z0, x1, z1, bottom, top);
        }
        if (!look.Roof)
        {
            return;
        }
        // A parapet round the roof, and a roof inside it.
        Ring(join, look.Cap, x0, z0, x1, z1, top, top + 0.8f, 0f, 0.3f);
        join.Box(look.Cap, new Vector3(x0 + 0.3f, top, z0 + 0.3f), new Vector3(x1 - 0.3f, top + 0.06f, z1 - 0.3f));
        Crown(join, random, x0, z0, x1, z1, top + 0.06f);
    }

    // Floor lines in front of the windows, and a pillar at every bay. A ledge comes out further every fourth floor.
    static void Frames(CityJoin join, Material frame, float x0, float z0, float x1, float z1, float bottom, float top)
    {
        var floors = Mathf.FloorToInt((top - bottom) / Floor);
        for (var k = 1; k <= floors; k++)
        {
            var y = bottom + k * Floor;
            if (y > top - 0.2f) break;
            var ledge = k % 4 == 0;
            Ring(join, frame, x0, z0, x1, z1, y - 0.15f, y + 0.15f, ledge ? -0.3f : 0f, ledge ? 0.45f : Set);
        }
        var from = bottom < CityMap.Ground + 1f ? bottom + 3.4f : bottom;
        if (top - from < 0.2f) return;
        var nx = Mathf.Max(1, Mathf.RoundToInt((x1 - x0) / Bay));
        var nz = Mathf.Max(1, Mathf.RoundToInt((z1 - z0) / Bay));
        for (var i = 0; i <= nx; i++)
        {
            var x = x0 + (x1 - x0) * i / nx;
            join.Box(frame, new Vector3(x - 0.2f, from, z0), new Vector3(x + 0.2f, top, z0 + Set));
            join.Box(frame, new Vector3(x - 0.2f, from, z1 - Set), new Vector3(x + 0.2f, top, z1));
        }
        for (var j = 0; j <= nz; j++)
        {
            var z = z0 + (z1 - z0) * j / nz;
            join.Box(frame, new Vector3(x0, from, z - 0.2f), new Vector3(x0 + Set, top, z + 0.2f));
            join.Box(frame, new Vector3(x1 - Set, from, z - 0.2f), new Vector3(x1, top, z + 0.2f));
        }
    }

    // Glass shops along the ground floor, with an awning over them that comes out 1.2 m.
    static void Shops(CityJoin join, System.Random random, float x0, float z0, float x1, float z1, float bottom)
    {
        Ring(join, CityPaint.Shop, x0, z0, x1, z1, bottom, bottom + 3.2f, -0.05f, 0.2f);
        var awning = CityPaint.Awnings[random.Next(CityPaint.Awnings.Length)];
        Ring(join, awning, x0, z0, x1, z1, bottom + 3.2f, bottom + 3.32f, -1.2f, 0f);
    }

    // Air conditioning, a water tank on a stand, a stair house and a small roof garden.
    static void Crown(CityJoin join, System.Random random, float x0, float z0, float x1, float z1, float y)
    {
        for (var i = 0; i < 3; i++)
        {
            var at = new Vector3(Pick(random, x0 + 2.5f, x1 - 2.5f), y, Pick(random, z0 + 2.5f, z1 - 2.5f));
            join.Box(CityPaint.Metal, at + new Vector3(-0.7f, 0f, -0.5f), at + new Vector3(0.7f, 0.9f, 0.5f));
        }
        if (random.NextDouble() < 0.6)
        {
            var at = new Vector3(Pick(random, x0 + 3f, x1 - 3f), y, Pick(random, z0 + 3f, z1 - 3f));
            join.Box(CityPaint.Metal, at + new Vector3(-0.8f, 0f, -0.8f), at + new Vector3(0.8f, 1f, 0.8f));
            join.Add(CityPaint.Tank, Shapes.Cylinder(1.2f, 2.4f, 12), at + new Vector3(0f, 2.2f, 0f), Vector3.one, Quaternion.identity);
        }
        if (random.NextDouble() < 0.5)
        {
            join.Box(CityPaint.Concrete, new Vector3(x1 - 4.5f, y, z0 + 0.5f), new Vector3(x1 - 1.5f, y + 3f, z0 + 3.5f));
        }
        if (random.NextDouble() < 0.3 && x1 - x0 > 14f)
        {
            join.Box(CityPaint.Grass, new Vector3(x0 + 1.2f, y, z0 + 1.2f), new Vector3(x0 + 7.2f, y + 0.3f, z0 + 5.2f));
            join.Add(CityPaint.Leaves[0], Shapes.Ball(1.4f, 7), new Vector3(x0 + 3f, y + 1.6f, z0 + 2.8f), Vector3.one, Quaternion.identity);
            join.Add(CityPaint.Leaves[1], Shapes.Ball(1f, 7), new Vector3(x0 + 5.6f, y + 1.4f, z0 + 3.6f), Vector3.one, Quaternion.identity);
        }
    }

    // A band round a footprint, from lo to hi metres inside its edge (outside if negative), between two heights.
    static void Ring(CityJoin join, Material material, float x0, float z0, float x1, float z1, float y0, float y1, float lo, float hi)
    {
        join.Box(material, new Vector3(x0, y0, z0 + lo), new Vector3(x1, y1, z0 + hi));
        join.Box(material, new Vector3(x0, y0, z1 - hi), new Vector3(x1, y1, z1 - lo));
        join.Box(material, new Vector3(x0 + lo, y0, z0), new Vector3(x0 + hi, y1, z1));
        join.Box(material, new Vector3(x1 - hi, y0, z0), new Vector3(x1 - lo, y1, z1));
    }

    static float Pick(System.Random random, float from, float to) => from + (to - from) * (float)random.NextDouble();
}
