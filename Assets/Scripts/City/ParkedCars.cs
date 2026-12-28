using System.Collections.Generic;
using UnityEngine;

// Cars parked along the kerbs of the four streets around our block. Each space leaves a gap to the next,
// and no car comes within a stop line of a crossing. They never move, so each is drawn only when seen.
public class ParkedCars : MonoBehaviour
{
    const float Width = 1.8f;           // metres: a car's width
    const float Kerb = 0.1f;            // metres between the kerb and the car
    const float Chance = 0.7f;          // how many of the spaces have a car
    const float MinGap = 1f;            // metres between two cars
    const float MaxGap = 7f;
    const float Sight = 300f;           // metres from the camera in which cars are drawn

    static readonly string[] Names =
    {
        "hatchback_0", "hatchback_1", "saloon_0", "saloon_1", "suv_0", "suv_1", "van_0", "van_1", "taxi_0", "taxi_1"
    };

    struct Spot
    {
        public Vector3 At;
        public Quaternion Facing;
        public int Kind;
    }

    Material material;
    Mesh[] models;
    Vector3[] positions;
    Matrix4x4[] matrices;
    int[] kinds;
    Matrix4x4[][] places;
    int[] drawn;
    RenderParams look;

    // Adds the parked cars under the parent, painted with the city's material.
    public static ParkedCars Make(Transform parent, Material paint)
    {
        var parked = new GameObject("Parked cars");
        parked.transform.SetParent(parent, false);
        parked.SetActive(false);
        var cars = parked.AddComponent<ParkedCars>();
        cars.Setup(paint);
        parked.SetActive(true);
        return cars;
    }

    void Setup(Material paint)
    {
        material = paint;
        models = new Mesh[Names.Length];
        for (var kind = 0; kind < Names.Length; kind++)
        {
            models[kind] = VehicleMeshes.Make(Names[kind]);
        }

        // Cars stand just off the kerb, on the pavement side of the lanes. Traffic drives on the right.
        var list = new List<Spot>();
        var beside = CityMap.Road / 2f + Kerb + Width / 2f;
        var north = CityMap.StreetZ(1) - CityMap.StreetZ(0) - 2f * CityMap.StopLine;
        var east = CityMap.StreetX(1) - CityMap.StreetX(0) - 2f * CityMap.StopLine;
        for (var street = 0; street < 2; street++)
        {
            var x = CityMap.StreetX(street);
            var z = CityMap.StreetZ(street);
            var southEnd = new Vector3(x, 0f, CityMap.StreetZ(0) + CityMap.StopLine);
            Walk(southEnd, Vector3.forward, north, Vector3.right * beside, Quaternion.identity, list);
            Walk(southEnd, Vector3.forward, north, Vector3.left * beside, Quaternion.LookRotation(Vector3.back), list);

            var westEnd = new Vector3(CityMap.StreetX(0) + CityMap.StopLine, 0f, z);
            Walk(westEnd, Vector3.right, east, Vector3.forward * beside, Quaternion.LookRotation(Vector3.left), list);
            Walk(westEnd, Vector3.right, east, Vector3.back * beside, Quaternion.LookRotation(Vector3.right), list);
        }

        var count = new int[Names.Length];
        positions = new Vector3[list.Count];
        matrices = new Matrix4x4[list.Count];
        kinds = new int[list.Count];
        for (var i = 0; i < list.Count; i++)
        {
            positions[i] = list[i].At;
            matrices[i] = Matrix4x4.TRS(list[i].At, list[i].Facing, Vector3.one);
            kinds[i] = list[i].Kind;
            count[list[i].Kind]++;
        }
        places = new Matrix4x4[Names.Length][];
        for (var kind = 0; kind < Names.Length; kind++)
        {
            places[kind] = new Matrix4x4[count[kind]];
        }
        drawn = new int[Names.Length];

        var area = new Bounds(new Vector3(CityMap.StreetX(0), CityMap.Ground, CityMap.StreetZ(0)), Vector3.zero);
        area.Encapsulate(new Vector3(CityMap.StreetX(1), CityMap.Ground, CityMap.StreetZ(1)));
        area.Expand(20f);
        look = new RenderParams(material) { layer = gameObject.layer, worldBounds = area };
    }

    // Spaces one after another along a kerb, each with a car or without one. Never past the length.
    void Walk(Vector3 start, Vector3 along, float length, Vector3 beside, Quaternion facing, List<Spot> into)
    {
        var pos = Random.Range(0f, MaxGap);
        while (true)
        {
            var kind = Random.Range(0, Names.Length);
            var size = models[kind] != null ? models[kind].bounds.size.z : 4.5f;
            if (pos + size > length)
            {
                break;
            }
            if (Random.value < Chance)
            {
                var middle = start + along * (pos + size / 2f) + beside;
                middle.y = CityMap.Height(middle.x, middle.z);
                into.Add(new Spot { At = middle, Facing = facing, Kind = kind });
            }
            pos += size + Random.Range(MinGap, MaxGap);
        }
    }

    void Update()
    {
        var camera = Camera.main;
        var eye = camera != null ? camera.transform.position : Vector3.zero;
        var forward = camera != null ? camera.transform.forward : Vector3.forward;
        for (var kind = 0; kind < drawn.Length; kind++)
        {
            drawn[kind] = 0;
        }
        for (var i = 0; i < matrices.Length; i++)
        {
            if (CityView.Seen(positions[i], eye, forward, Sight))
            {
                var kind = kinds[i];
                places[kind][drawn[kind]++] = matrices[i];
            }
        }
        for (var kind = 0; kind < models.Length; kind++)
        {
            if (drawn[kind] > 0 && models[kind] != null)
            {
                Graphics.RenderMeshInstanced(look, models[kind], 0, places[kind], drawn[kind]);
            }
        }
    }
}
