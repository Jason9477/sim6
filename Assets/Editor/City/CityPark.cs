using UnityEngine;

// A small park inside the pavements: grass, two crossing paths, a pond with a stone rim, benches and trees.
public static class CityPark
{
    public static void Build(CityJoin join, System.Random random, Vector2 centre)
    {
        var top = CityMap.Ground + CityMap.Kerb;
        var w = CityBlocks.Width;
        var d = CityBlocks.Depth;
        var cx = centre.x;
        var cz = centre.y;
        join.Box(CityPaint.Grass, new Vector3(cx - w / 2f, top, cz - d / 2f), new Vector3(cx + w / 2f, top + 0.05f, cz + d / 2f));
        join.Box(CityPaint.Paving, new Vector3(cx - w / 2f, top + 0.05f, cz - 1.7f), new Vector3(cx + w / 2f, top + 0.09f, cz + 1.7f));
        join.Box(CityPaint.Paving, new Vector3(cx - 1.7f, top + 0.05f, cz - d / 2f), new Vector3(cx + 1.7f, top + 0.09f, cz + d / 2f));

        var px = cx + 12f;
        var pz = cz + 9f;
        join.Box(CityPaint.Stone, new Vector3(px - 6f, top, pz - 4f), new Vector3(px + 6f, top + 0.1f, pz + 4f));
        join.Box(CityPaint.Water, new Vector3(px - 5.5f, top + 0.02f, pz - 3.5f), new Vector3(px + 5.5f, top + 0.12f, pz + 3.5f));

        for (var i = 0; i < 40; i++)
        {
            var x = cx + Pick(random, -0.46f, 0.46f) * w;
            var z = cz + Pick(random, -0.46f, 0.46f) * d;
            if (Mathf.Abs(x - cx) < 3f || Mathf.Abs(z - cz) < 3f) continue;
            if (Mathf.Abs(x - px) < 8f && Mathf.Abs(z - pz) < 6f) continue;
            CityStreets.Tree(join, random, new Vector3(x, top + 0.05f, z));
        }

        CityStreets.Bench(join, new Vector3(cx + 3.5f, top + 0.09f, cz + 6f), false);
        CityStreets.Bench(join, new Vector3(cx - 3.5f, top + 0.09f, cz - 8f), false);
        CityStreets.Bench(join, new Vector3(cx - 8f, top + 0.09f, cz + 3.5f), true);
    }

    static float Pick(System.Random random, float from, float to) => from + (to - from) * (float)random.NextDouble();
}
