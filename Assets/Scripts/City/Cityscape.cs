using System.Linq;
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
    static Mesh cube, leaf, trunk;
    static readonly Mesh[] foliage = new Mesh[4];
    static Batch leafy;
    static readonly Mesh[] coloredCube = new Mesh[16], coloredLeaf = new Mesh[16];
    static Material palette;
    static Material[] fronts, grounds;
    static Material shops, lampGlow;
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
        if (palette != null) return;     // a second Play finds the mesh again, but not the materials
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
        trunk = Tinted(Trunk(), 10);
        for (var i = 0; i < foliage.Length; i++) foliage[i] = Foliage(40 + i);
        leafy = new Batch();
        fronts = new Material[Facades.Kinds];
        for (var i = 0; i < fronts.Length; i++) fronts[i] = Facades.Front(i);
        grounds = new[] { Facades.Ground(0), Facades.Ground(1), Facades.Ground(2) };
        shops = Facades.Shops();
        lampGlow = new Material(UnityEngine.Resources.Load<Material>("OfficeRuntimeFacade")) { name = "Street lamps" };
    }

    static Mesh Tinted(Mesh source, int color)
    {
        var result = Object.Instantiate(source);
        var uv = new Vector2[result.vertexCount];
        for (var i = 0; i < uv.Length; i++) uv[i] = new Vector2((color + .5f) / Paint.Length, .5f);
        result.uv = uv;
        return result;
    }

    // One metre tall, thicker at the foot.
    static Mesh Trunk()
    {
        const int sides = 7;
        var points = new List<Vector3>();
        var triangles = new List<int>();
        for (var i = 0; i <= sides; i++)
        {
            var turn = i * Mathf.PI * 2f / sides;
            var way = V(Mathf.Cos(turn), 0f, Mathf.Sin(turn));
            points.Add(way * .5f + Vector3.down * .5f);
            points.Add(way * .27f + Vector3.up * .5f);
            if (i == sides) break;
            var p = i * 2;
            triangles.AddRange(new[] { p, p + 1, p + 2, p + 2, p + 1, p + 3 });
        }
        var mesh = new Mesh { name = "Trunk" };
        mesh.SetVertices(points);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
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
            renderer.lightProbeUsage = LightProbeUsage.Off;     // the probes hold the light of the rooms
        }
    }

    static GameObject Child(Transform parent, string name)
    {
        var child = new GameObject(name);
        child.transform.SetParent(parent, false);
        return child;
    }
    static Vector3 V(float x, float y, float z) => new Vector3(x,y,z);

    // One box of a building, with whole windows.
    static Mesh Part(Vector3 size, float across, float up, Vector2 shift)
    {
        var mesh = Facades.Block(size, across, up, shift);
        temporary.Add(mesh);
        return mesh;
    }

    static float Pick(System.Random random, float from, float to) => from + (to - from) * (float)random.NextDouble();

    // A building: shops at the bottom, a body that may step back on the way up, and a roof with things on it.
    static void Tower(System.Random random, Batch[] towers, Batch shopFronts, Batch solid, Vector3 at, float width, float depth, int floors, bool close)
    {
        var kind = floors > 16 ? new[] { 0, 1, 2, 4, 0 }[random.Next(5)] : new[] { 2, 3, 4, 5, 3 }[random.Next(5)];
        var shift = new Vector2(random.Next(4), random.Next(4)) / 4f;
        const float shopHeight = 4.6f;
        var y = at.y;
        void Box(Batch into, Vector3 size, float across, float up)
        {
            into.Add(Part(size, across, up, shift), new Vector3(at.x, y + size.y / 2f, at.z), Vector3.one, Quaternion.identity);
            y += size.y;
        }
        var podium = V(width + (floors > 14 ? 5f : 0.3f), shopHeight, depth + (floors > 14 ? 5f : 0.3f));
        Box(shopFronts, podium, 5f, shopHeight / 4f);
        solid.Box(1, V(at.x, y + .12f, at.z), V(podium.x + .5f, .3f, podium.z + .5f));

        var steps = floors > 16 ? random.Next(3) : 0;
        var left = floors;
        var size = V(width, 0, depth);
        for (var step = 0; step <= steps; step++)
        {
            var here = step == steps ? left : Mathf.Max(3, Mathf.RoundToInt(left * Pick(random, .45f, .65f)));
            left -= here;
            size.y = here * Facades.Floor;
            Box(towers[kind], size, Facades.Bay, Facades.Floor);
            // The parapet, and the roof inside it.
            solid.Box(kind == 1 ? 0 : 1, V(at.x, y + .25f, at.z), V(size.x + .5f, .6f, size.z + .5f));
            solid.Box(15, V(at.x, y + .56f, at.z), V(size.x - .6f, .04f, size.z - .6f));
            if (left <= 0) break;
            size.x *= Pick(random, .68f, .86f);
            size.z *= Pick(random, .68f, .86f);
        }
        if (kind == 0 || kind == 1)
        {
            // Fins from the shops to the roof.
            foreach (var x in new[] { -1, 1 })
                foreach (var z in new[] { -1, 1 })
                    solid.Box(kind == 1 ? 15 : 14, V(at.x + x * (width / 2), (at.y + shopHeight + y) / 2f, at.z + z * (depth / 2)), steps == 0 ? V(.7f, y - at.y - shopHeight, .7f) : V(.01f, .01f, .01f));
        }
        y += .5f;
        solid.Box(0, V(at.x + size.x * .12f, y + 1.6f, at.z), V(size.x * .38f, 3.2f, size.z * .34f));
        solid.Box(1, V(at.x - size.x * .24f, y + .7f, at.z + size.z * .2f), V(3.4f, 1.4f, 2.2f));
        solid.Box(1, V(at.x - size.x * .24f, y + .7f, at.z - size.z * .16f), V(2.6f, 1.4f, 2.6f));
        solid.Box(15, V(at.x + size.x * .3f, y + .5f, at.z - size.z * .3f), V(1.2f, 1f, 5f));
        if (floors > 22)
        {
            solid.Box(1, V(at.x + size.x * .12f, y + 9f, at.z), V(.35f, 12f, .35f));
            solid.Box(5, V(at.x + size.x * .12f, y + 15.2f, at.z), V(.5f, .5f, .5f));
        }
        else if (close && kind >= 3)
        {
            // A roof garden.
            solid.Box(8, V(at.x - size.x * .1f, y + .2f, at.z + size.z * .36f), V(size.x * .6f, .5f, size.z * .14f));
            for (var t = 0; t < 4; t++) Bush(random, V(at.x - size.x * .3f + t * size.x * .13f, y + 1.1f, at.z + size.z * .36f), 1.9f);
        }
    }

    // A cloud of leaf cards. The light falls on it as on one round shape.
    static Mesh Foliage(int seed)
    {
        const int cards = 34;
        var random = new System.Random(seed);
        var points = new List<Vector3>();
        var normals = new List<Vector3>();
        var uvs = new List<Vector2>();
        var triangles = new List<int>();
        for (var i = 0; i < cards; i++)
        {
            // Spread evenly over a ball, some of them further inside.
            var up = 1f - 2f * (i + .5f) / cards;
            var turn = i * 2.39996f;
            var flat = Mathf.Sqrt(1f - up * up);
            var way = V(Mathf.Cos(turn) * flat, up, Mathf.Sin(turn) * flat);
            var middle = way * Pick(random, .2f, .4f);
            var facing = Quaternion.LookRotation(way + V(Pick(random, -.7f, .7f), Pick(random, -.7f, .7f), Pick(random, -.7f, .7f)), Vector3.up) * Quaternion.Euler(0f, 0f, Pick(random, 0f, 360f));
            var half = Pick(random, .2f, .3f);
            var tile = new Vector2(random.Next(2), random.Next(2)) * .5f;
            var first = points.Count;
            foreach (var corner in new[] { new Vector2(-1, -1), new Vector2(-1, 1), new Vector2(1, 1), new Vector2(1, -1) })
            {
                var at = middle + facing * (corner * half);
                points.Add(at);
                normals.Add((at.normalized + Vector3.up * .25f).normalized);
                uvs.Add(tile + (corner + Vector2.one) * .25f);
            }
            triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
        }
        var mesh = new Mesh { name = "Foliage" };
        mesh.SetVertices(points);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();
        temporary.Add(mesh);
        return mesh;
    }

    static void Bush(System.Random random, Vector3 at, float size)
    {
        leafy.Add(foliage[random.Next(foliage.Length)], at, V(size * 1.25f, size * Pick(random, .95f, 1.2f), size * 1.25f) * Pick(random, .9f, 1.15f), Quaternion.Euler(0f, Pick(random, 0f, 360f), 0f));
    }

    static void StreetTree(Batch solid, System.Random random, Vector3 at)
    {
        var tall = Pick(random, 2.6f, 3.6f);
        var lean = Quaternion.Euler(Pick(random, -3f, 3f), Pick(random, 0f, 360f), Pick(random, -3f, 3f));
        solid.Add(trunk, at + V(0f, tall * .62f, 0f), V(.3f, tall * 1.25f, .3f), lean);
        foreach (var side in new[] { -1f, 1f })
        {
            solid.Add(trunk, at + V(0f, tall, 0f) + lean * V(side * .5f, .45f, 0f), V(.15f, 1.7f, .15f), lean * Quaternion.Euler(0f, 0f, side * -42f));
        }
        solid.Box(15, V(at.x, at.y + .02f, at.z), V(1.3f, .03f, 1.3f));
        var size = Pick(random, 2.9f, 3.9f);
        var top = at + V(0f, tall + size * .42f, 0f);
        Bush(random, top + V(0f, size * .22f, 0f), size);
        Bush(random, top + lean * V(size * .24f, -.1f, size * .1f), size * .74f);
        Bush(random, top + lean * V(-size * .24f, 0f, -size * .12f), size * .78f);
    }

    static void Build(Transform office)
    {
        Resources();
        var city = Child(office, "Living City").transform;
        var random = new System.Random(83);
        var solid = new Batch();
        var towers = new Batch[Facades.Kinds];
        for (var i = 0; i < towers.Length; i++) towers[i] = new Batch();
        var shopFronts = new Batch();
        var lamps = new Batch();
        var ground = new[] { new Batch(), new Batch(), new Batch() };
        var g = CityMap.Ground;
        void Lay(int kind, Vector3 at, Vector3 size) => ground[kind].Add(Part(size, 8f, 8f, Vector2.zero), at, Vector3.one, Quaternion.identity);
        Lay(0, V(20, g - .55f, 11), V(1150, 1, 1000));
        // Every block lies between two streets, leaving the traffic grid clear.
        for (var ix = -5; ix <= 5; ix++)
            for (var iz = -5; iz <= 5; iz++)
            {
                var x = CityMap.StreetX(ix) + CityMap.BlockX / 2;
                var z = CityMap.StreetZ(iz) + CityMap.BlockZ / 2;
                var w = CityMap.BlockX - CityMap.Road;
                var d = CityMap.BlockZ - CityMap.Road;
                Lay(1, V(x, g + .065f, z), V(w, .17f, d));
                solid.Box(1, V(x, g + .05f, z), V(w + .3f, .17f, d + .3f));
                if (ix == 0 && iz == 0)
                {
                    // The office sits on its own tower, above the public plaza.
                    var body = V(38.1f, -g - .35f - 4.6f, 21.6f);
                    shopFronts.Add(Part(V(42f, 4.6f, 25), 5f, 4.6f / 4f, Vector2.zero), V(18.75f, g + 2.3f, 10.5f), Vector3.one, Quaternion.identity);
                    towers[0].Add(Part(body, Facades.Bay, Facades.Floor, Vector2.zero), V(18.75f, g + 4.6f + body.y / 2f, 10.5f), Vector3.one, Quaternion.identity);
                    solid.Box(1, V(18.75f, -.29f, 10.5f), V(38.4f, .12f, 21.9f));
                }
                else
                {
                    var ring = Mathf.Max(Mathf.Abs(ix), Mathf.Abs(iz));
                    var close = ring <= 2;
                    if (ix == 1 && iz == -1 || ix == -1 && iz == 2)
                    {
                        Park(solid, ground, random, V(x, g + .16f, z), w - 10, d - 10);
                    }
                    else
                    {
                        // One tower, or a row of two or three houses. The ones next to us stay low enough to see the sky.
                        var count = random.NextDouble() < .35 ? 1 : random.NextDouble() < .6 ? 2 : 3;
                        var plot = (w - 11) / count;
                        for (var k = 0; k < count; k++)
                        {
                            var bw = Mathf.Min(plot - Pick(random, .5f, 5f), 40f);
                            var bd = Mathf.Min(d - 11 - Pick(random, 0f, 14f), 40f);
                            var most = count == 1 ? close ? 30 : 42 : close ? 21 : 27;
                            var floors = Mathf.RoundToInt(Pick(random, ring == 1 ? 5 : 6, most) * Pick(random, .7f, 1f));
                            var side = random.Next(2) == 0 ? -1f : 1f;
                            Tower(random, towers, shopFronts, solid, V(x + (k - (count - 1) / 2f) * plot, g + .15f, z + side * (d - 11 - bd) / 2f), bw, bd, floors, close);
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
                            if (random.NextDouble() < .9) StreetTree(solid, random, V(tx, g + CityMap.Kerb, tz));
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
                            lamps.Box(3, V(lx + side * 1.03f, g + 6.28f, lz), V(.51f, .06f, .27f));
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
        for (var i = 0; i < towers.Length; i++) towers[i].Place(city, "Buildings " + i, fronts[i]);
        for (var i = 0; i < ground.Length; i++) ground[i].Place(city, "Ground " + i, grounds[i]);
        shopFronts.Place(city, "Shops", shops);
        lamps.Place(city, "Lamps", lampGlow);
        var lights = city.gameObject.AddComponent<CityLights>();
        lights.windows = fronts.Append(shops).ToArray();
        lights.lamps = new[] { lampGlow };
        lights.Night = 0f;
        foreach (var mesh in temporary) Object.Destroy(mesh);
        temporary.Clear();
        Motion(city, crossings.ToArray(), halves.ToArray());
    }

    // Grass, two paths, a pond and trees.
    static void Park(Batch solid, Batch[] ground, System.Random random, Vector3 at, float width, float depth)
    {
        void Lay(int kind, Vector3 to, Vector3 size) => ground[kind].Add(Part(size, 8f, 8f, Vector2.zero), to, Vector3.one, Quaternion.identity);
        Lay(2, at + Vector3.up * .05f, V(width, .1f, depth));
        Lay(1, at + Vector3.up * .06f, V(width, .11f, 3.4f));
        Lay(1, at + Vector3.up * .065f, V(3.4f, .11f, depth));
        solid.Box(4, at + V(width * .24f, .1f, depth * .24f), V(width * .3f, .06f, depth * .26f));
        for (var i = 0; i < 46; i++)
        {
            var x = Pick(random, -.48f, .48f) * width;
            var z = Pick(random, -.48f, .48f) * depth;
            if (Mathf.Abs(x) < 4f || Mathf.Abs(z) < 4f || x > width * .06f && z > depth * .08f && x < width * .42f && z < depth * .4f) continue;
            StreetTree(solid, random, at + V(x, .1f, z));
        }
        for (var i = -3; i <= 3; i++)
            if (i != 0) solid.Box(13, at + V(i * width * .13f, .45f, 2.4f), V(1.8f, .12f, .5f));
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

    // Built in code at runtime, so no editor step is needed.
    static Mesh Vehicle(string name) => UnityEngine.Resources.Load<Mesh>("City/Vehicles/" + name);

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
        leafy.Place(city, "Leaves", UnityEngine.Resources.Load<Material>("OfficeRuntimeLeaves"));
        var weather = Object.FindFirstObjectByType<Weather>();
        if (weather != null) weather.Streets = grounds;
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
        traffic.counts = new[] { 38, 38, 34, 34, 26, 26, 17, 17, 21, 21, 7, 7 };
        traffic.shadow = Model(b => b.Box(7, V(0, .012f, 0), V(1.95f, .01f, 4.7f)));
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
        moving.AddComponent<StreetProps>();
        var waiting = moving.AddComponent<CrosswalkWaits>();
        waiting.crossings = signals;
        waiting.material = palette;
        waiting.bodies = walkers.bodies;
        waiting.legs = walkers.legs;
        var umbrellas = moving.AddComponent<Umbrellas>();
        umbrellas.people = waiting;
        umbrellas.canopy = Canopy();
        umbrellas.materials = new[] { Signal(new Color(.08f, .09f, .11f), 0f), Signal(new Color(.12f, .2f, .36f), 0f), Signal(new Color(.62f, .1f, .1f), 0f), Signal(new Color(.86f, .84f, .78f), 0f), Signal(new Color(.16f, .36f, .3f), 0f) };
        var puddles = moving.AddComponent<Puddles>();
        if (weather != null)
        {
            weather.Umbrellas = umbrellas;
            weather.Puddles = puddles;
        }
        var poles = moving.AddComponent<TrafficLights>();
        poles.crossings = signals;
        poles.body = Signal(new Color(.09f, .1f, .11f), 0f);
        poles.red = Signal(new Color(1f, .08f, .05f), 5f);
        poles.amber = Signal(new Color(1f, .55f, .05f), 5f);
        poles.green = Signal(new Color(.05f, .9f, .35f), 5f);
        MakeAircraft(moving.transform, false);
        MakeAircraft(moving.transform, true);
        moving.AddComponent<StreetProps>();
        moving.SetActive(true);
    }

    // An open umbrella with eight ribs: the rim at the origin, the stick below it.
    static Mesh Canopy()
    {
        const int ribs = 8, rings = 4;
        var points = new List<Vector3>();
        var triangles = new List<int>();
        for (var ring = 0; ring <= rings; ring++)
        {
            var part = ring / (float)rings;
            for (var i = 0; i < ribs; i++)
            {
                var turn = i * Mathf.PI * 2f / ribs;
                points.Add(V(Mathf.Cos(turn) * .56f * part, .26f * (1f - part * part), Mathf.Sin(turn) * .56f * part));
                if (ring == rings) continue;
                var p = ring * ribs + i;
                var q = ring * ribs + (i + 1) % ribs;
                triangles.AddRange(new[] { p, q, q + ribs, p, q + ribs, p + ribs, p, q + ribs, q, p, p + ribs, q + ribs });     // seen from both sides
            }
        }
        var first = points.Count;
        foreach (var y in new[] { -.95f, .3f })
            foreach (var corner in new[] { V(.012f, 0f, .012f), V(-.012f, 0f, .012f), V(-.012f, 0f, -.012f), V(.012f, 0f, -.012f) }) points.Add(corner + Vector3.up * y);
        for (var i = 0; i < 4; i++)
        {
            int a = first + i, b = first + (i + 1) % 4;
            triangles.AddRange(new[] { a, b, b + 4, a, b + 4, a + 4 });
        }
        var mesh = new Mesh { name = "Umbrella" };
        mesh.SetVertices(points);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    static Material Signal(Color color, float glow)
    {
        var material = OfficeMaterials.Lit();
        material.SetColor("_BaseColor", color);
        material.enableInstancing = true;
        if (glow > 0f)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", color * glow);
        }
        return material;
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
