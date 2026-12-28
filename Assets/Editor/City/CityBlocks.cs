using UnityEngine;

// The blocks of the city, numbered from the office's block (0, 0). The rings, the park and the river
// all read the layout from here, so they agree with each other and with the traffic grid in CityMap.
public static class CityBlocks
{
    public const int Edge = 10;     // blocks are built this far in each direction
    public const int River = 6;     // this whole row of blocks is water
    public static readonly Vector2Int Park = new Vector2Int(1, 0);

    // The ground inside the pavements, where buildings and parks stand.
    public static float Width => CityMap.BlockX - CityMap.Road - 2f * CityMap.Sidewalk;
    public static float Depth => CityMap.BlockZ - CityMap.Road - 2f * CityMap.Sidewalk;

    public static Vector2 Centre(int ix, int iz) =>
        new Vector2(CityMap.StreetX(ix) + CityMap.BlockX / 2f, CityMap.StreetZ(iz) + CityMap.BlockZ / 2f);

    // 0 is the office's block, 1 the eight around it, and so on.
    public static int Ring(int ix, int iz) => Mathf.Max(Mathf.Abs(ix), Mathf.Abs(iz));

    public static bool IsRiver(int iz) => iz == River;

    public static bool IsPark(int ix, int iz) => ix == Park.x && iz == Park.y;
}
