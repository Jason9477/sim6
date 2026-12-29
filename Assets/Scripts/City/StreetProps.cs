using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Small things on the pavement round our block: litter bins, a post box, bicycle stands with bicycles,
// and a news stand. Each kind is one mesh, drawn with RenderMeshInstanced. Everything stands 9 to 11.5 m
// from the middle of a street, and well beyond CityMap.StopLine from every crossing.
public class StreetProps : MonoBehaviour
{
    enum Kind { Bin, PostBox, Stand, Bike, Kiosk }
    const int Kinds = 5;
    const float Base = CityMap.Ground + CityMap.Kerb;   // the pavement

    Mesh[] meshes;
    Matrix4x4[][] places;
    RenderParams[] looks;

    void Awake()
    {
        var lists = new List<Matrix4x4>[Kinds];
        for (var k = 0; k < Kinds; k++) lists[k] = new List<Matrix4x4>();
        foreach (var northSouth in new[] { true, false })
            for (var street = 0; street <= 1; street++)
                foreach (var side in new[] { -1f, 1f })
                {
                    Add(lists, Kind.Bin, Spot(northSouth, street, side * 10.8f, 23f));
                    Add(lists, Kind.Bin, Spot(northSouth, street, side * 10.8f, 47f));
                    var stand = Spot(northSouth, street, side * 10.3f, 39f);
                    Add(lists, Kind.Stand, stand);
                    foreach (var x in new[] { -0.6f, 0f, 0.6f }) Add(lists, Kind.Bike, stand * Matrix4x4.Translate(new Vector3(x, 0f, 0f)));
                    if (side > 0f) Add(lists, Kind.PostBox, Spot(northSouth, street, 10.8f, 31f));
                    else Add(lists, Kind.Kiosk, Spot(northSouth, street, -10.9f, 14.5f));
                }

        places = new Matrix4x4[Kinds][];
        for (var k = 0; k < Kinds; k++) places[k] = lists[k].ToArray();

        var primitive = GameObject.CreatePrimitive(PrimitiveType.Cube);
        var cube = primitive.GetComponent<MeshFilter>().sharedMesh;
        Destroy(primitive);

        var colours = new[]
        {
            new Color(.20f, .30f, .24f), new Color(.80f, .10f, .07f), new Color(.66f, .68f, .70f),
            new Color(.10f, .11f, .13f), new Color(.13f, .27f, .30f)
        };
        var area = new Bounds(new Vector3(CityMap.StreetX(0) + CityMap.BlockX / 2f, Base + 2f, CityMap.StreetZ(0) + CityMap.BlockZ / 2f),
            new Vector3(CityMap.BlockX + 40f, 10f, CityMap.BlockZ + 40f));
        meshes = new Mesh[Kinds];
        looks = new RenderParams[Kinds];
        for (var k = 0; k < Kinds; k++)
        {
            var material = OfficeMaterials.Lit();
            material.SetColor("_BaseColor", colours[k]);
            material.enableInstancing = true;
            meshes[k] = Shape(cube, (Kind)k);
            looks[k] = new RenderParams(material) { layer = gameObject.layer, worldBounds = area };
        }
    }

    void OnDestroy()
    {
        if (meshes == null) return;
        foreach (var mesh in meshes) if (mesh != null) Destroy(mesh);
    }

    void Update()
    {
        for (var k = 0; k < Kinds; k++)
        {
            if (places[k].Length > 0) Graphics.RenderMeshInstanced(looks[k], meshes[k], 0, places[k], places[k].Length);
        }
    }

    static void Add(List<Matrix4x4>[] lists, Kind kind, Matrix4x4 place) => lists[(int)kind].Add(place);

    // A place on the pavement: lateral is the offset from the middle of the street, along is the offset from
    // the first street of the block. The front faces the road, and local x runs along the kerb.
    static Matrix4x4 Spot(bool northSouth, int street, float lateral, float along)
    {
        var at = northSouth
            ? new Vector3(CityMap.StreetX(street) + lateral, Base, CityMap.StreetZ(0) + along)
            : new Vector3(CityMap.StreetX(0) + along, Base, CityMap.StreetZ(street) + lateral);
        var toward = northSouth ? new Vector3(-Mathf.Sign(lateral), 0f, 0f) : new Vector3(0f, 0f, -Mathf.Sign(lateral));
        return Matrix4x4.TRS(at, Quaternion.LookRotation(toward), Vector3.one);
    }

    static Mesh Shape(Mesh cube, Kind kind)
    {
        var parts = new List<CombineInstance>();
        switch (kind)
        {
            case Kind.Bin:
                Add(parts, cube, V(0f, .025f, 0f), V(.5f, .05f, .5f));
                Add(parts, cube, V(0f, .44f, 0f), V(.46f, .78f, .46f));
                Add(parts, cube, V(0f, .86f, 0f), V(.5f, .06f, .5f));
                break;
            case Kind.PostBox:
                Add(parts, cube, V(0f, .06f, 0f), V(.5f, .12f, .42f));
                Add(parts, cube, V(0f, .57f, 0f), V(.44f, .9f, .4f));
                Add(parts, cube, V(0f, 1.07f, 0f), V(.48f, .1f, .44f));
                break;
            case Kind.Stand:
                Add(parts, cube, V(0f, .015f, 0f), V(2.4f, .03f, .2f));
                Add(parts, cube, V(0f, .7f, 0f), V(2.4f, .05f, .05f));
                Add(parts, cube, V(-1.2f, .35f, 0f), V(.05f, .7f, .05f));
                Add(parts, cube, V(1.2f, .35f, 0f), V(.05f, .7f, .05f));
                break;
            case Kind.Bike:
                Add(parts, cube, V(0f, .33f, -.55f), V(.03f, .66f, .66f));
                Add(parts, cube, V(0f, .33f, .55f), V(.03f, .66f, .66f));
                Add(parts, cube, V(0f, .45f, 0f), V(.03f, .05f, .9f));
                Add(parts, cube, V(0f, .66f, -.4f), V(.03f, .6f, .04f));
                Add(parts, cube, V(0f, .75f, .42f), V(.03f, .5f, .04f));
                Add(parts, cube, V(0f, .98f, .42f), V(.5f, .03f, .04f));
                Add(parts, cube, V(0f, .99f, -.4f), V(.08f, .04f, .2f));
                break;
            case Kind.Kiosk:
                Add(parts, cube, V(0f, .05f, 0f), V(1.7f, .1f, 1f));
                Add(parts, cube, V(0f, .8f, 0f), V(1.6f, 1.4f, .9f));
                Add(parts, cube, V(0f, 1.56f, 0f), V(1.8f, .12f, 1.1f));
                Add(parts, cube, V(0f, .95f, .6f), V(1.2f, .05f, .3f));
                break;
        }
        var mesh = new Mesh { name = "Street " + kind, indexFormat = IndexFormat.UInt32 };
        mesh.CombineMeshes(parts.ToArray(), true, true);
        mesh.RecalculateBounds();
        return mesh;
    }

    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    static void Add(List<CombineInstance> parts, Mesh cube, Vector3 at, Vector3 size) =>
        parts.Add(new CombineInstance { mesh = cube, transform = Matrix4x4.TRS(at, Quaternion.identity, size) });
}
