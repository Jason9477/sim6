using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// Builds the outdoor district once per office scene. All movement is local and
// uses the shared street map and the instanced simulations from the city team.
public static class Cityscape
{
    static readonly Color[] Paint = {
        new Color(.20f,.23f,.25f), new Color(.62f,.64f,.63f), new Color(.82f,.80f,.73f),
        new Color(.95f,.94f,.88f), new Color(.22f,.37f,.49f), new Color(.58f,.17f,.12f),
        new Color(.95f,.68f,.12f), new Color(.09f,.13f,.17f), new Color(.20f,.36f,.16f),
        new Color(.34f,.49f,.24f), new Color(.39f,.28f,.19f), new Color(.70f,.51f,.34f),
        new Color(.22f,.26f,.36f), new Color(.58f,.34f,.24f), new Color(.49f,.62f,.66f),
        new Color(.12f,.16f,.18f)
    };
    static Mesh cube, leaf;
    static readonly Mesh[] coloredCube = new Mesh[16], coloredLeaf = new Mesh[16];
    static Material palette;
    static Material[] facades;
    static readonly List<Mesh> temporary = new List<Mesh>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Listen()
    {
        SceneManager.sceneLoaded -= OnScene;
        SceneManager.sceneLoaded += OnScene;
    }

    static void OnScene(Scene scene, LoadSceneMode mode)
    {
        foreach (var root in scene.GetRootGameObjects())
        {
            if (root.name != "Office") continue;
            var old = root.transform.Find("City");
            if (old == null || root.transform.Find("Living City") != null) return;
            Build(root.transform);
            old.gameObject.SetActive(false);
            return;
        }
    }

    static void Resources()
    {
        if (cube != null) return;
        var primitive = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube = primitive.GetComponent<MeshFilter>().sharedMesh;
        Object.Destroy(primitive);
        leaf = LeafMesh();
        var texture = new Texture2D(Paint.Length, 1, TextureFormat.RGBA32, false)
        {
            name = "City paint", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp
        };
        texture.SetPixels(Paint);
        texture.Apply();
        palette = OfficeMaterials.Lit();
        palette.SetTexture("_BaseMap", texture);
        palette.SetFloat("_Smoothness", .36f);
        for (var i = 0; i < Paint.Length; i++)
        {
            coloredCube[i] = Tinted(cube, i);
            coloredLeaf[i] = Tinted(leaf, i);
        }
        facades = new Material[4];
        for (var i = 0; i < facades.Length; i++) facades[i] = Facade(i);
    }

    static Mesh Tinted(Mesh source, int color)
    {
        var result = Object.Instantiate(source);
        var uv = new Vector2[result.vertexCount];
        for (var i = 0; i < uv.Length; i++) uv[i] = new Vector2((color + .5f) / Paint.Length, .5f);
        result.uv = uv;
        return result;
    }

    // A small faceted canopy, shared by all trees.
    static Mesh LeafMesh()
    {
        const int sides = 8, rings = 5;
        var vertices = new List<Vector3>();
        var triangles = new List<int>();
        for (var y = 0; y <= rings; y++)
        {
            var a = Mathf.PI * y / rings;
            for (var x = 0; x < sides; x++)
            {
                var b = Mathf.PI * 2 * x / sides + (y % 2) * .22f;
                vertices.Add(new Vector3(Mathf.Sin(a) * Mathf.Cos(b), Mathf.Cos(a), Mathf.Sin(a) * Mathf.Sin(b)) * .5f);
                if (y == rings) continue;
                var p = y * sides + x;
                var q = y * sides + (x + 1) % sides;
                triangles.AddRange(new[] { p, q, p + sides, q, q + sides, p + sides });
            }
        }
        var mesh = new Mesh { name = "Tree canopy" };
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    static Material Facade(int kind)
    {
        const int n = 64;
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Repeat };
        var pixels = new Color[n * n];
        var random = new System.Random(100 + kind);
        var wall = Paint[new[] { 2, 14, 1, 10 }[kind]];
        var glass = new Color(.24f + kind * .025f, .36f + kind * .015f, .43f + kind * .015f);
        for (var y = 0; y < n; y++)
            for (var x = 0; x < n; x++)
            {
                var window = x > (kind % 2 == 0 ? 9 : 2) && x < 60 && y > 12 && y < 59;
                pixels[y * n + x] = window ? Color.Lerp(glass, new Color(.58f,.70f,.76f), y / 110f)
                    : wall * (.93f + (float)random.NextDouble() * .07f);
            }
        tex.SetPixels(pixels);
        tex.Apply();
        var mat = OfficeMaterials.Lit();
        mat.SetTexture("_BaseMap", tex);
        mat.SetFloat("_Smoothness", .45f);
        return mat;
    }

    sealed class Batch
    {
        readonly List<CombineInstance> parts = new List<CombineInstance>();
        public void Add(Mesh mesh, Vector3 at, Vector3 size, Quaternion rotation)
        {
            parts.Add(new CombineInstance { mesh = mesh, transform = Matrix4x4.TRS(at, rotation, size) });
        }
        public void Box(int color, Vector3 at, Vector3 size) => Add(coloredCube[color], at, size, Quaternion.identity);
        public void Tree(int color, Vector3 at, Vector3 size) => Add(coloredLeaf[color], at, size, Quaternion.identity);
        public Mesh Finish()
        {
            var result = new Mesh { indexFormat = IndexFormat.UInt32 };
            result.CombineMeshes(parts.ToArray(), true, true);
            result.RecalculateBounds();
            parts.Clear();
            return result;
        }
        public void Place(Transform parent, string name, Material material)
        {
            if (parts.Count == 0) return;
            var go = Child(parent, name);
            go.AddComponent<MeshFilter>().sharedMesh = Finish();
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
        }
    }

    static GameObject Child(Transform parent, string name)
    {
        var child = new GameObject(name);
        child.transform.SetParent(parent, false);
        return child;
    }
    static Vector3 V(float x, float y, float z) => new Vector3(x,y,z);

    static Mesh FacadeBox(Vector3 size)
    {
        var mesh = Object.Instantiate(cube);
        var normals = mesh.normals;
        var uv = mesh.uv;
        for (var i = 0; i < uv.Length; i++)
        {
            var n = normals[i];
            var width = Mathf.Abs(n.x) > .5f ? size.z : size.x;
            uv[i] = Vector2.Scale(uv[i], new Vector2(width / 3.2f, size.y / 3.6f));
        }
        mesh.uv = uv;
        temporary.Add(mesh);
        return mesh;
    }

    static void Build(Transform office)
    {
        Resources();
        var city = Child(office, "Living City").transform;
        var random = new System.Random(83);
        var solid = new Batch();
        var towers = new[] { new Batch(), new Batch(), new Batch(), new Batch() };
        var g = CityMap.Ground;
        solid.Box(0, V(20, g - .55f, 11), V(1150, 1, 1000));
        // Every block lies between two streets, leaving the traffic grid clear.
        for (var ix = -5; ix <= 5; ix++)
            for (var iz = -5; iz <= 5; iz++)
            {
                var x = CityMap.StreetX(ix) + CityMap.BlockX / 2;
                var z = CityMap.StreetZ(iz) + CityMap.BlockZ / 2;
                var w = CityMap.BlockX - CityMap.Road;
                var d = CityMap.BlockZ - CityMap.Road;
                solid.Box(1, V(x, g + .065f, z), V(w, .17f, d));
                solid.Box(2, V(x, g + .155f, z), V(w - 5, .04f, d - 5));
                if (ix == 0 && iz == 0)
                {
                    // The office sits on its own tower, above the public plaza.
                    solid.Box(4, V(18.75f, (g - .35f) / 2, 10.5f), V(43.5f, -g - .35f, 27));
                    solid.Box(1, V(18.75f, -.29f, 10.5f), V(44, .12f, 27.5f));
                }
                else
                {
                    var close = Mathf.Max(Mathf.Abs(ix), Mathf.Abs(iz)) <= 2;
                    var count = close && random.NextDouble() < .55 ? 2 : 1;
                    for (var k = 0; k < count; k++)
                    {
                        var bx = x + (count == 2 ? (k == 0 ? -17 : 17) : 0);
                        var bw = count == 2 ? 22 + (float)random.NextDouble() * 5 : 26 + (float)random.NextDouble() * 20;
                        var bd = 24 + (float)random.NextDouble() * 17;
                        var h = 18 + (float)random.NextDouble() * (close ? 68 : 105);
                        h = Mathf.Round(h / 3.6f) * 3.6f;
                        var size = V(bw, h, bd);
                        var kind = random.Next(4);
                        towers[kind].Add(FacadeBox(size), V(bx, g + .18f + h / 2, z), size, Quaternion.identity);
                        solid.Box(1, V(bx, g + .22f + h, z), V(bw + .7f, .45f, bd + .7f));
                        solid.Box(0, V(bx + bw * .15f, g + 1.3f + h, z), V(bw * .3f, 2f, bd * .25f));
                        if (close && h < 50)
                        {
                            solid.Box(8, V(bx - bw * .25f, g + .53f + h, z), V(bw * .28f, .25f, bd * .65f));
                            for (var t = 0; t < 3; t++)
                                solid.Tree(9, V(bx - bw * .25f, g + 1.5f + h, z + (t - 1) * 4), V(2.2f, 2.8f, 2.2f));
                        }
                    }
                }
                // Street trees follow the sidewalk, with gaps at every corner.
                if (Mathf.Abs(ix) <= 3 && Mathf.Abs(iz) <= 3)
                {
                    for (var t = -2; t <= 2; t++)
                        foreach (var side in new[] { -1, 1 })
                        {
                            var tx = x + side * (w / 2 - 2.2f);
                            var tz = z + t * 8;
                            solid.Box(10, V(tx, g + 1.5f, tz), V(.3f, 2.8f, .3f));
                            solid.Tree(t % 2 == 0 ? 8 : 9, V(tx, g + 3.7f, tz), V(3.2f, 4.1f, 3.2f));
                        }
                    foreach (var side in new[] { -1, 1 })
                        for (var lamp = -1; lamp <= 1; lamp++)
                        {
                            var lx = x + side * (w / 2 - .7f);
                            var lz = z + lamp * 19f;
                            solid.Box(0, V(lx, g + .35f, lz), V(.48f, .3f, .48f));
                            solid.Box(0, V(lx, g + 3.4f, lz), V(.13f, 6.2f, .13f));
                            solid.Box(0, V(lx + side * .55f, g + 6.42f, lz), V(1.25f, .13f, .16f));
                            solid.Box(1, V(lx + side * 1.03f, g + 6.38f, lz), V(.68f, .17f, .34f));
                            solid.Box(3, V(lx + side * 1.03f, g + 6.28f, lz), V(.51f, .035f, .27f));
                        }
                }
            }
        // Lane dashes and zebra crossings share the same coordinates as the cars.
        var crossings = new List<Vector3>();
        var halves = new List<Vector3>();
        for (var ix = -5; ix <= 6; ix++)
            for (var iz = -5; iz <= 6; iz++)
            {
                var x = CityMap.StreetX(ix);
                var z = CityMap.StreetZ(iz);
                crossings.Add(V(x, g, z));
                halves.Add(V(CityMap.Road / 2, 0, CityMap.Road / 2));
                if (ix < 6)
                    for (var d = 15; d < CityMap.BlockX - 15; d += 7)
                        foreach (var lane in new[] { -3.5f, 3.5f })
                            solid.Box(3, V(x + d, g + .01f, z + lane), V(3, .012f, .12f));
                if (iz < 6)
                    for (var d = 15; d < CityMap.BlockZ - 15; d += 7)
                        foreach (var lane in new[] { -3.5f, 3.5f })
                            solid.Box(3, V(x + lane, g + .01f, z + d), V(.12f, .012f, 3));
                for (var stripe = -5; stripe <= 5; stripe++)
                    foreach (var side in new[] { -1, 1 })
                    {
                        solid.Box(3, V(x + stripe * 1.15f, g + .012f, z + side * 10), V(.55f, .014f, 3));
                        solid.Box(3, V(x + side * 10, g + .012f, z + stripe * 1.15f), V(3, .014f, .55f));
                    }
            }
        solid.Place(city, "Streets, parks and roofs", palette);
        for (var i = 0; i < towers.Length; i++) towers[i].Place(city, "Buildings " + i, facades[i]);
        foreach (var mesh in temporary) Object.Destroy(mesh);
        temporary.Clear();
        Motion(city, crossings.ToArray(), halves.ToArray());
    }

    static Mesh Model(System.Action<Batch> draw)
    {
        var batch = new Batch();
        draw(batch);
        return batch.Finish();
    }

    static Vector3[] Ends(CityMap.Line[] lines)
    {
        var ends = new Vector3[lines.Length * 2];
        for (var i = 0; i < lines.Length; i++)
        {
            ends[i * 2] = lines[i].From;
            ends[i * 2 + 1] = lines[i].To;
        }
        return ends;
    }

    // Built in the editor by VehicleBuilder; see Tools/City/Build vehicle meshes.
    static Mesh Vehicle(string name) => Resources.Load<Mesh>("City/Vehicles/" + name);

    // A loop round four streets, with a rounded turn at each crossing.
    static Vector3[] Loop(float height)
    {
        var corner = new[]
        {
            V(CityMap.StreetX(-1), height, CityMap.StreetZ(-1)), V(CityMap.StreetX(2), height, CityMap.StreetZ(-1)),
            V(CityMap.StreetX(2), height, CityMap.StreetZ(2)), V(CityMap.StreetX(-1), height, CityMap.StreetZ(2))
        };
        var points = new Vector3[16];
        for (var i = 0; i < 4; i++)
        {
            points[i * 4] = (corner[(i + 3) % 4] + corner[i]) / 2f;
            points[i * 4 + 1] = corner[i];
            points[i * 4 + 2] = corner[i];
            points[i * 4 + 3] = (corner[i] + corner[(i + 1) % 4]) / 2f;
        }
        return points;
    }

    static Mesh Person(int coat)
    {
        return Model(b =>
        {
            b.Box(coat, V(0,1.15f,0), V(.38f,.58f,.23f));
            b.Box(coat, V(-.24f,1.12f,0), V(.1f,.57f,.13f));
            b.Box(coat, V(.24f,1.12f,0), V(.1f,.57f,.13f));
            b.Tree(11, V(0,1.58f,0), V(.21f,.29f,.22f));
            b.Tree(10, V(0,1.70f,-.025f), V(.22f,.13f,.23f));
            b.Tree(11, V(-.24f,.81f,0), V(.095f,.16f,.105f));
            b.Tree(11, V(.24f,.81f,0), V(.095f,.16f,.105f));
        });
    }

    static void Motion(Transform city, Vector3[] middles, Vector3[] halves)
    {
        // Configure while inactive so the simulation's Awake sees its routes.
        var moving = Child(city, "Street activity");
        moving.SetActive(false);
        var signals = moving.AddComponent<Crossings>();
        signals.middles = middles;
        signals.halves = halves;
        signals.sidewalk = CityMap.Sidewalk;
        var traffic = moving.AddComponent<Traffic>();
        traffic.crossings = signals;
        traffic.material = palette;
        var lamps = OfficeMaterials.Lit();
        lamps.SetTexture("_BaseMap", palette.GetTexture("_BaseMap"));
        lamps.SetTexture("_EmissionMap", palette.GetTexture("_BaseMap"));
        lamps.EnableKeyword("_EMISSION");
        traffic.lamps = lamps;
        traffic.models = new[] { Vehicle("hatchback_0"), Vehicle("hatchback_1"), Vehicle("saloon_0"), Vehicle("saloon_1"),
            Vehicle("suv_0"), Vehicle("suv_1"), Vehicle("van_0"), Vehicle("van_1"), Vehicle("taxi_0"), Vehicle("taxi_1"),
            Vehicle("bus_0"), Vehicle("bus_1") };
        traffic.counts = new[] { 11, 11, 9, 9, 6, 6, 6, 6, 4, 4, 2, 2 };
        traffic.lanes = Ends(CityMap.Lanes(CityMap.Reach));
        var walkers = moving.AddComponent<Pedestrians>();
        walkers.crossings = signals;
        walkers.material = palette;
        walkers.bodies = new[] { Person(4), Person(5), Person(12), Person(11) };
        walkers.legs = new[] { Model(b =>
        {
            b.Box(12, V(0,-.4f,0), V(.13f,.8f,.15f));
            b.Box(7, V(0,-.82f,.04f), V(.14f,.08f,.27f));
        }) };
        walkers.sidewalks = Ends(CityMap.Sidewalks(CityMap.Reach));
        var birds = moving.AddComponent<Birds>();
        birds.material = palette;
        birds.body = Model(b =>
        {
            b.Tree(3, V(0,0,0), V(.16f,.13f,.38f));
            b.Box(6, V(0,0,.2f), V(.04f,.04f,.08f));
            b.Box(1, V(0,0,-.21f), V(.13f,.025f,.17f));
        });
        birds.leftWing = Model(b => b.Box(3, V(-.36f,0,0), V(.64f,.025f,.17f)));
        birds.rightWing = Model(b => b.Box(3, V(.36f,0,0), V(.64f,.025f,.17f)));
        var ways = new List<Vector3>();
        for (var flock = 0; flock < 3; flock++)
            for (var i = 0; i < birds.steps; i++)
            {
                var t = i * Mathf.PI * 2 / birds.steps;
                ways.Add(V(18.75f + (25 + flock * 12) * Mathf.Cos(t), 2 + flock * 3 + Mathf.Sin(t * 2) * 1.5f,
                    10.5f + (17 + flock * 10) * Mathf.Sin(t)));
            }
        birds.ways = ways.ToArray();
        MakeAircraft(moving.transform, false);
        MakeAircraft(moving.transform, true);
        moving.SetActive(true);
    }

    static void MakeAircraft(Transform parent, bool helicopter)
    {
        var path = Child(parent, helicopter ? "Helicopter route" : "Airliner route");
        path.SetActive(false);
        var model = Child(path.transform, "Aircraft model");
        var body = new Batch();
        if (helicopter)
        {
            body.Box(3, V(0,0,0), V(1.8f,1.6f,3.7f));
            body.Box(4, V(0,.2f,1.2f), V(1.65f,1.1f,1.5f));
            body.Box(3, V(0,.3f,-3.4f), V(.38f,.45f,4.2f));
            body.Box(4, V(0,.85f,-5.2f), V(.14f,1.3f,.8f));
            foreach (var side in new[] {-1, 1})
            {
                body.Box(1, V(side * .9f,-1,0), V(.08f,.08f,3.2f));
                body.Box(1, V(side * .8f,-.7f,0), V(.08f,.6f,.1f));
            }
        }
        else
        {
            body.Box(3, V(0,0,0), V(3.1f,3.1f,34));
            body.Box(4, V(0,.45f,1), V(3.16f,.35f,25));
            body.Box(1, V(0,-.3f,0), V(32,.42f,5.8f));
            body.Box(4, V(0,3,-14), V(.4f,5,4));
            body.Box(3, V(0,.2f,-14), V(10,.3f,3));
            foreach (var side in new[] {-1, 1})
                body.Box(4, V(side * 6,-1.5f,2), V(1.6f,1.6f,4));
        }
        model.AddComponent<MeshFilter>().sharedMesh = body.Finish();
        model.AddComponent<MeshRenderer>().sharedMaterial = palette;
        if (!helicopter)
        {
            var trail = model.AddComponent<TrailRenderer>();
            trail.time = 12f;
            trail.startWidth = 0.5f;
            trail.endWidth = 0.05f;
            trail.startColor = new Color(1f, 1f, 1f, 0.35f);
            trail.endColor = new Color(1f, 1f, 1f, 0f);
            trail.shadowCastingMode = ShadowCastingMode.Off;
            trail.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        }
        var flight = path.AddComponent<Aircraft>();
        flight.model = model;
        flight.speed = helicopter ? 18 : 52;
        flight.firstPause = helicopter ? 25 : 50;
        flight.loop = helicopter;
        flight.routes = helicopter
            ? Loop(16f)
            : new[] { V(-250,85,-65), V(-100,92,-45), V(120,96,-25), V(260,88,-5) };
        if (helicopter)
        {
            var rotor = Child(model.transform, "Main rotor");
            rotor.transform.localPosition = V(0,1,0);
            var blades = new Batch();
            blades.Box(0, Vector3.zero, V(9,.025f,.19f));
            blades.Box(0, Vector3.zero, V(.19f,.025f,9));
            rotor.AddComponent<MeshFilter>().sharedMesh = blades.Finish();
            rotor.AddComponent<MeshRenderer>().sharedMaterial = palette;
            var tail = Child(model.transform, "Tail rotor");
            tail.transform.localPosition = V(.2f,.7f,-5.3f);
            var small = new Batch();
            small.Box(0, Vector3.zero, V(.025f,1.3f,.12f));
            small.Box(0, Vector3.zero, V(.025f,.12f,1.3f));
            tail.AddComponent<MeshFilter>().sharedMesh = small.Finish();
            tail.AddComponent<MeshRenderer>().sharedMaterial = palette;
            flight.mainRotor = rotor.transform;
            flight.tailRotor = tail.transform;
        }
        path.SetActive(true);
    }
}
