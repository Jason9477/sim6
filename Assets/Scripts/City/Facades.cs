using UnityEngine;

// The surfaces of the city, drawn in code: six kinds of fronts, a row of shops, and the ground.
// One front is four windows wide and four floors high, so that no two windows next to each other look the same.
public static class Facades
{
    public const float Bay = 3.2f, Floor = 3.6f;
    public const int Kinds = 6;
    const int Size = 512;

    struct Look
    {
        public Color wall, glass;
        public float side, sill, head;      // how much of a bay is wall: left and right, below, above
        public int panes;                   // how often a window is divided
        public float shine, metal;
        public bool brick, balcony;
    }

    static readonly Look[] Looks =
    {
        // Blue curtain wall, dark tower, pale stone, brick, white modern, flats with balconies.
        new Look { wall = new Color(.46f,.52f,.56f), glass = new Color(.20f,.34f,.43f), side = .02f, sill = .16f, head = .02f, panes = 2, shine = .93f, metal = .55f },
        new Look { wall = new Color(.13f,.14f,.16f), glass = new Color(.10f,.14f,.18f), side = .03f, sill = .05f, head = .03f, panes = 3, shine = .95f, metal = .6f },
        new Look { wall = new Color(.70f,.66f,.58f), glass = new Color(.15f,.20f,.24f), side = .19f, sill = .24f, head = .14f, panes = 2, shine = .85f, metal = .35f },
        new Look { wall = new Color(.46f,.25f,.18f), glass = new Color(.14f,.18f,.21f), side = .22f, sill = .26f, head = .16f, panes = 2, shine = .82f, metal = .3f, brick = true },
        new Look { wall = new Color(.84f,.85f,.84f), glass = new Color(.17f,.25f,.30f), side = .05f, sill = .30f, head = .06f, panes = 1, shine = .9f, metal = .45f },
        new Look { wall = new Color(.62f,.60f,.57f), glass = new Color(.18f,.23f,.26f), side = .10f, sill = .06f, head = .12f, panes = 2, shine = .84f, metal = .3f, balcony = true },
    };

    static Material Finish(string name, Color[] color, Color[] shine, Color[] light, int size)
    {
        var material = new Material(Resources.Load<Material>("OfficeRuntimeFacade")) { name = name };
        material.SetTexture("_BaseMap", Texture(color, size, false));
        material.SetTexture("_MetallicGlossMap", Texture(shine, size, true));
        material.SetFloat("_Smoothness", 1f);
        if (light != null)
        {
            material.SetTexture("_EmissionMap", Texture(light, size, false));
        }
        else
        {
            material.SetColor("_EmissionColor", Color.black);
        }
        return material;
    }

    static Texture2D Texture(Color[] pixels, int size, bool linear)
    {
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, true, linear) { wrapMode = TextureWrapMode.Repeat, anisoLevel = 8, filterMode = FilterMode.Trilinear };
        texture.SetPixels(pixels);
        texture.Apply(true, true);
        return texture;
    }

    static float Rough(System.Random random, float amount) => 1f + ((float)random.NextDouble() - 0.5f) * amount;

    public static Material Front(int kind)
    {
        var look = Looks[kind];
        var random = new System.Random(400 + kind);
        var color = new Color[Size * Size];
        var shine = new Color[Size * Size];
        var light = new Color[Size * Size];
        const int cell = Size / 4;
        for (var floor = 0; floor < 4; floor++)
        {
            for (var bay = 0; bay < 4; bay++)
            {
                var lit = random.NextDouble() < 0.42;
                var warmth = Color.Lerp(new Color(1f, .82f, .58f), new Color(.86f, .93f, 1f), (float)random.NextDouble()) * (0.35f + 0.65f * (float)random.NextDouble());
                var blind = random.NextDouble() < 0.45 ? (float)random.NextDouble() * 0.75f : 0f;    // how far it is let down
                var tint = Rough(random, 0.35f);
                for (var y = 0; y < cell; y++)
                {
                    for (var x = 0; x < cell; x++)
                    {
                        var at = (floor * cell + y) * Size + bay * cell + x;
                        var u = (x + 0.5f) / cell;
                        var v = (y + 0.5f) / cell;
                        var inside = u > look.side && u < 1f - look.side && v > look.sill && v < 1f - look.head;
                        var across = Mathf.InverseLerp(look.side, 1f - look.side, u);
                        var up = Mathf.InverseLerp(look.sill, 1f - look.head, v);
                        var frame = inside && (across < 0.025f || across > 0.975f || up < 0.03f || up > 0.97f || Mathf.Abs(Mathf.Repeat(across * look.panes + 0.5f, 1f) - 0.5f) < 0.018f * look.panes);
                        if (!inside || frame)
                        {
                            var wall = frame ? look.wall * 0.55f : look.wall * Rough(random, 0.07f);
                            if (look.brick && !frame)
                            {
                                var row = Mathf.FloorToInt(v * 36f);
                                var joint = Mathf.Repeat(v * 36f, 1f) < 0.18f || Mathf.Repeat(u * 13f + (row % 2) * 0.5f, 1f) < 0.07f;
                                wall = joint ? new Color(.52f, .46f, .40f) : wall * (0.86f + 0.28f * Mathf.PerlinNoise(row * 3.7f, Mathf.Floor(u * 13f + (row % 2) * 0.5f) * 1.9f + bay * 7f));
                            }
                            // A shadow under every ledge gives the front some depth.
                            if (!frame && v < look.sill && v > look.sill - 0.05f)
                            {
                                wall *= 1.08f;
                            }
                            color[at] = wall;
                            shine[at] = new Color(frame ? .4f : 0f, 0f, 0f, frame ? .55f : .22f);
                            continue;
                        }
                        var shade = up > 0.9f || across < 0.05f ? 0.6f : 1f;      // the reveal throws a shadow on the glass
                        var glass = look.glass * (tint * shade * Mathf.Lerp(0.85f, 1.2f, up));
                        var covered = 1f - up < blind;
                        if (covered)
                        {
                            glass = Color.Lerp(glass, new Color(.70f, .68f, .63f) * (Mathf.Repeat(v * 40f, 1f) < 0.25f ? 0.8f : 1f), 0.62f) * shade;
                        }
                        if (look.balcony && up < 0.33f)
                        {
                            glass = Color.Lerp(glass, new Color(.78f, .80f, .80f), Mathf.Repeat(across * 16f, 1f) < 0.3f || up > 0.29f ? 0.85f : 0.12f);
                        }
                        color[at] = glass;
                        shine[at] = new Color(covered ? .1f : look.metal, 0f, 0f, covered ? .6f : look.shine);
                        light[at] = lit ? warmth * (shade * (covered ? 0.55f : 1f) * Mathf.Lerp(0.55f, 1.1f, up)) : Color.black;
                    }
                }
            }
        }
        Opaque(color);
        return Finish("Front " + kind, color, shine, light, Size);
    }

    static void Opaque(Color[] pixels)
    {
        for (var i = 0; i < pixels.Length; i++)
        {
            pixels[i].a = 1f;
        }
    }

    // Four shops side by side, one storey high: windows with things in them, awnings and signs.
    public static Material Shops()
    {
        var random = new System.Random(77);
        var color = new Color[Size * Size];
        var shine = new Color[Size * Size];
        var light = new Color[Size * Size];
        var awnings = new[] { new Color(.13f, .30f, .25f), new Color(.55f, .16f, .13f), new Color(.14f, .20f, .34f), new Color(.72f, .56f, .30f) };
        const int cell = Size / 4;
        for (var shop = 0; shop < 4; shop++)
        {
            var door = 0.12f + 0.6f * (float)random.NextDouble();
            var seed = (float)random.NextDouble() * 50f;
            for (var y = 0; y < Size; y++)
            {
                for (var x = 0; x < cell; x++)
                {
                    var at = y * Size + shop * cell + x;
                    var u = (x + 0.5f) / cell;
                    var v = (y + 0.5f) / Size;
                    var wall = new Color(.30f, .29f, .28f) * Rough(random, 0.08f);
                    color[at] = wall;
                    shine[at] = new Color(0f, 0f, 0f, .3f);
                    light[at] = Color.black;
                    if (u < 0.05f || u > 0.95f || v < 0.05f)
                    {
                        continue;
                    }
                    if (v > 0.82f)
                    {
                        var letters = v > 0.87f && v < 0.94f && u > 0.25f && u < 0.75f && Mathf.PerlinNoise(u * 60f + seed, v * 26f) > 0.45f;
                        color[at] = letters ? Color.white : awnings[shop] * 0.8f;
                        light[at] = letters ? Color.white * 0.9f : Color.black;
                    }
                    else if (v > 0.66f)
                    {
                        color[at] = Mathf.Repeat(u * 7f, 1f) < 0.5f && shop % 2 == 1 ? new Color(.86f, .84f, .78f) : awnings[shop];
                        color[at] *= Mathf.Lerp(0.75f, 1.05f, Mathf.InverseLerp(0.66f, 0.82f, v));
                    }
                    else
                    {
                        var frame = Mathf.Abs(u - door) < 0.012f || Mathf.Abs(u - door - 0.18f) < 0.012f || v < 0.09f;
                        // Shelves with things on them at the back, and the light of the ceiling above.
                        var place = Mathf.Floor(u * 24f) + Mathf.Floor(v * 11f) * 31f + seed;
                        var goods = Mathf.Repeat(Mathf.Sin(place * 12.9898f) * 43758.5f, 1f);
                        var shelf = Mathf.Repeat(v * 11f, 1f) < 0.16f;
                        var thing = !shelf && v < 0.5f && Mathf.Repeat(v * 11f, 1f) < 0.35f + 0.5f * goods;
                        var room = Color.Lerp(new Color(.62f, .50f, .36f), new Color(.95f, .84f, .66f), Mathf.InverseLerp(0.1f, 0.66f, v));
                        room = shelf && v < 0.5f ? room * 0.45f : thing ? Color.Lerp(room, Color.HSVToRGB(goods, 0.35f, 0.7f), 0.6f) * 0.75f : room;
                        color[at] = frame ? new Color(.10f, .10f, .11f) : room * 0.6f;
                        shine[at] = new Color(frame ? .5f : .1f, 0f, 0f, frame ? .5f : .9f);
                        light[at] = frame ? Color.black : room * 1.25f;
                    }
                }
            }
        }
        Opaque(color);
        return Finish("Shops", color, shine, light, Size);
    }

    // Asphalt, paving stones or grass. One tile covers 8 m.
    public static Material Ground(int kind)
    {
        const int size = 256;
        var random = new System.Random(900 + kind);
        var color = new Color[size * size];
        var shine = new Color[size * size];
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var u = x / (float)size;
                var v = y / (float)size;
                // Blended over the edge, so that it repeats without a seam.
                float Cloud(float f) => Mathf.Lerp(Mathf.PerlinNoise(u * f, v * f), Mathf.PerlinNoise((u - 1f) * f + 40f, v * f), u) * 0.5f
                    + Mathf.Lerp(Mathf.PerlinNoise(u * f + 9f, v * f), Mathf.PerlinNoise(u * f + 9f, (v - 1f) * f + 40f), v) * 0.5f;
                var at = y * size + x;
                var smooth = 0.18f;
                if (kind == 0)
                {
                    var tone = 0.17f + 0.07f * Cloud(5f) + 0.05f * (float)random.NextDouble();
                    color[at] = new Color(tone, tone * 1.01f, tone * 1.03f);
                    smooth = 0.3f + 0.15f * Cloud(3f);
                }
                else if (kind == 1)
                {
                    var joint = Mathf.Repeat(u * 8f, 1f) < 0.035f || Mathf.Repeat(v * 8f + Mathf.Floor(u * 8f) * 0.5f, 1f) < 0.035f;
                    var stone = 0.55f + 0.08f * Mathf.PerlinNoise(Mathf.Floor(u * 8f) * 5.3f, Mathf.Floor(v * 8f + Mathf.Floor(u * 8f) * 0.5f) * 3.1f) + 0.03f * (float)random.NextDouble();
                    color[at] = (joint ? 0.62f : 1f) * new Color(stone, stone * 0.985f, stone * 0.95f);
                }
                else
                {
                    var tone = 0.75f + 0.35f * Cloud(7f) + 0.25f * ((float)random.NextDouble() - 0.5f);
                    color[at] = new Color(.20f, .31f, .12f) * tone;
                    smooth = 0.08f;
                }
                shine[at] = new Color(0f, 0f, 0f, smooth);
            }
        }
        Opaque(color);
        return Finish("Ground " + kind, color, shine, null, size);
    }

    // A box whose sides carry a front, and whose top is laid out in metres. shift: which windows it starts with.
    public static Mesh Block(Vector3 size, float across, float up, Vector2 shift)
    {
        var half = size * 0.5f;
        var vertices = new Vector3[20];
        var normals = new Vector3[20];
        var uv = new Vector2[20];
        var triangles = new int[30];
        for (var side = 0; side < 5; side++)
        {
            var normal = side == 4 ? Vector3.up : Quaternion.Euler(0f, side * 90f, 0f) * Vector3.back;
            var right = side == 4 ? Vector3.right : Quaternion.Euler(0f, side * 90f, 0f) * Vector3.right;
            var above = side == 4 ? Vector3.forward : Vector3.up;
            var width = Mathf.Abs(Vector3.Dot(right, size));
            var height = Mathf.Abs(Vector3.Dot(above, size));
            for (var corner = 0; corner < 4; corner++)
            {
                var x = corner == 1 || corner == 2 ? 1f : -1f;
                var y = corner >= 2 ? 1f : -1f;
                var at = side * 4 + corner;
                vertices[at] = Vector3.Scale(normal + right * x + above * y, half);
                normals[at] = normal;
                // Whole windows only: a front never ends in the middle of one.
                uv[at] = side == 4 ? new Vector2(x * width, y * height) / 16f
                    : new Vector2((x > 0f ? Mathf.Max(1f, Mathf.Round(width / across)) / 4f : 0f) + shift.x + side * 0.25f, (y > 0f ? height / up / 4f : 0f) + shift.y);
            }
            var t = side * 6;
            var first = side * 4;
            triangles[t] = first;
            triangles[t + 1] = first + 2;
            triangles[t + 2] = first + 1;
            triangles[t + 3] = first;
            triangles[t + 4] = first + 3;
            triangles[t + 5] = first + 2;
        }
        return new Mesh { vertices = vertices, normals = normals, uv = uv, triangles = triangles };
    }
}
