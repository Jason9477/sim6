using UnityEngine;
using static Mats;

// The snack room and the bathroom.
public static class Fixtures
{
    public static void Build()
    {
        Kitchen();
        SnackRoom();
        Bathroom();
    }

    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    static void Kitchen()
    {
        var counter = new Piece("KitchenCounter");
        counter.Box(Charcoal, V(0, 0.05f, 0.03f), V(3f, 0.1f, 0.54f));
        for (var i = 0; i < 5; i++)
        {
            var x = -1.2f + i * 0.6f;
            counter.Box(White, V(x, 0.49f, 0.02f), V(0.6f, 0.78f, 0.56f), 0.002f);
            counter.Box(White, V(x, 0.49f, -0.27f), V(0.59f, 0.77f, 0.02f), 0.004f);
        }
        counter.Add(Shapes.Box(V(3.04f, 0.04f, 0.64f), 0.008f, 2), Stone, V(0, 0.9f, 0));
        counter.Box(Steel, V(-0.75f, 0.922f, 0), V(0.52f, 0.006f, 0.42f), 0.002f);
        counter.Box(MidGrey, V(-0.75f, 0.9245f, 0), V(0.46f, 0.004f, 0.36f), 0.001f);
        counter.Rod(Chrome, V(-0.75f, 0.92f, 0.23f), V(-0.75f, 1.2f, 0.23f), 0.013f);
        for (var i = 0; i < 8; i++)
        {
            var a = Mathf.PI * i / 8f;
            var b = Mathf.PI * (i + 1) / 8f;
            counter.Rod(Chrome, V(-0.75f, 1.2f + Mathf.Sin(a) * 0.09f, 0.14f + Mathf.Cos(a) * 0.09f), V(-0.75f, 1.2f + Mathf.Sin(b) * 0.09f, 0.14f + Mathf.Cos(b) * 0.09f), 0.011f);
        }
        counter.Save(true);

        var upper = new Piece("KitchenCupboards");
        for (var i = 0; i < 5; i++)
        {
            upper.Box(White, V(-1.2f + i * 0.6f, 0, 0), V(0.598f, 0.68f, 0.34f), 0.002f);
            upper.Box(White, V(-1.2f + i * 0.6f, 0, -0.18f), V(0.588f, 0.67f, 0.02f), 0.004f);
        }
        upper.Box(LightPanel, V(0, -0.345f, -0.05f), V(2.8f, 0.01f, 0.03f), 0.002f);
        upper.Save(true);

        var fridge = new Piece("Fridge");
        fridge.Box(LightGrey, V(0, 0.93f, 0.03f), V(0.78f, 1.82f, 0.66f), 0.01f);
        fridge.Box(Steel, V(-0.196f, 1.2f, -0.325f), V(0.385f, 1.24f, 0.06f), 0.014f);
        fridge.Box(Steel, V(0.196f, 1.2f, -0.325f), V(0.385f, 1.24f, 0.06f), 0.014f);
        fridge.Box(Steel, V(0, 0.31f, -0.325f), V(0.776f, 0.5f, 0.06f), 0.014f);
        fridge.Rod(Chrome, V(-0.035f, 0.85f, -0.39f), V(-0.035f, 1.55f, -0.39f), 0.012f);
        fridge.Rod(Chrome, V(0.035f, 0.85f, -0.39f), V(0.035f, 1.55f, -0.39f), 0.012f);
        fridge.Rod(Chrome, V(-0.26f, 0.51f, -0.39f), V(0.26f, 0.51f, -0.39f), 0.012f);
        fridge.Save();

        var microwave = new Piece("Microwave");
        microwave.Box(Steel, V(0, 0.14f, 0), V(0.5f, 0.28f, 0.36f), 0.008f);
        microwave.Box(ScreenOff, V(-0.06f, 0.14f, -0.182f), V(0.35f, 0.24f, 0.012f), 0.004f);
        microwave.Box(Black, V(0.19f, 0.14f, -0.182f), V(0.1f, 0.24f, 0.012f), 0.004f);
        microwave.Rod(Chrome, V(0.12f, 0.05f, -0.21f), V(0.12f, 0.23f, -0.21f), 0.008f);
        microwave.Box(ExitSign, V(0.19f, 0.225f, -0.189f), V(0.06f, 0.02f, 0.002f), 0.0008f);
        microwave.Save(false, false);

        var coffee = new Piece("CoffeeMachine");
        coffee.Box(White, V(0, 0.21f, 0.04f), V(0.3f, 0.42f, 0.34f), 0.018f);
        coffee.Box(Steel, V(0, 0.33f, -0.14f), V(0.26f, 0.15f, 0.06f), 0.01f);
        coffee.Box(Steel, V(0, 0.015f, -0.18f), V(0.27f, 0.03f, 0.18f), 0.006f);
        coffee.Rod(Chrome, V(-0.03f, 0.26f, -0.16f), V(-0.03f, 0.2f, -0.16f), 0.009f);
        coffee.Rod(Chrome, V(0.03f, 0.26f, -0.16f), V(0.03f, 0.2f, -0.16f), 0.009f);
        coffee.Box(ScreenOff, V(0, 0.355f, -0.172f), V(0.14f, 0.06f, 0.003f), 0.001f);
        coffee.Add(Shapes.Cylinder(0.075f, 0.11f, 24, 0.09f), Glass, V(0, 0.47f, 0.06f));
        coffee.Add(Shapes.Cylinder(0.07f, 0.06f, 24, 0.078f), Coffee, V(0, 0.45f, 0.06f));
        coffee.Save(false, false);

        new Piece("CoffeeStream").Rod(Coffee, V(-0.012f, 0.07f, 0), V(-0.03f, 0.17f, 0.035f), 0.0022f, 8)
            .Rod(Coffee, V(0.012f, 0.07f, 0), V(0.03f, 0.17f, 0.035f), 0.0022f, 8).Save(false, false);
        new Piece("WaterStream").Rod(Water, V(0, 0, 0), V(0, 0.175f, 0), 0.0065f, 12).Save(false, false);

        var fruit = new Piece("FruitBowl");
        fruit.Add(Shapes.Lathe(28, new Vector2(0, 0.004f), new Vector2(0.06f, 0.004f), new Vector2(0.12f, 0.035f), new Vector2(0.15f, 0.085f), new Vector2(0.144f, 0.087f), new Vector2(0.112f, 0.042f), new Vector2(0, 0.014f)), Ceramic, Vector3.zero);
        var fruits = new[] { Red, Green, Amber, Red, Amber, Green, Red };
        for (var i = 0; i < 7; i++)
        {
            var ring = i == 6 ? Vector3.zero : Quaternion.Euler(0, i * 60, 0) * V(0, 0, 0.072f);
            fruit.Add(Shapes.Ball(0.038f, 16), fruits[i], ring + V(0, i == 6 ? 0.115f : 0.075f, 0));
        }
        fruit.Save(false, false);
    }

    static void SnackRoom()
    {
        var table = new Piece("CafeTable");
        table.Add(Shapes.Cylinder(0.45f, 0.028f, 48), White, V(0, 0.736f, 0));
        table.Add(Shapes.Cylinder(0.032f, 0.7f), White, V(0, 0.37f, 0));
        table.Add(Shapes.Cylinder(0.27f, 0.018f, 40, 0.24f), White, V(0, 0.01f, 0));
        table.Save(true);

        var island = new Piece("Island");
        island.Box(White, V(0, 0.45f, 0.1f), V(3f, 0.86f, 0.66f), 0.008f);
        island.Box(Oak, V(0, 0.45f, -0.24f), V(2.96f, 0.84f, 0.02f), 0.004f);
        island.Add(Shapes.Box(V(3.3f, 0.05f, 1.1f), 0.01f, 3), Stone, V(0, 0.905f, 0));
        island.Save(true);

        var lamp = new Piece("Pendant");
        lamp.Rod(White, V(0, 0.2f, 0), V(0, 1.4f, 0), 0.003f, 8);
        lamp.Add(Shapes.Lathe(48, new Vector2(0.17f, 0), new Vector2(0.175f, 0.01f), new Vector2(0.11f, 0.13f), new Vector2(0.03f, 0.2f), new Vector2(0, 0.205f)), White, Vector3.zero);
        lamp.Add(Shapes.Cylinder(0.155f, 0.01f, 40), LightPanel, V(0, 0.012f, 0));
        lamp.Save(false, false);

        // A built-in drinks fridge with a lit glass door.
        var drinks = new Piece("DrinksFridge");
        drinks.Box(White, V(0, 1.8f, 0.3f), V(0.9f, 3.58f, 0.04f), 0.002f);
        drinks.Box(White, V(-0.435f, 1.8f, 0), V(0.03f, 3.58f, 0.6f), 0.002f);
        drinks.Box(White, V(0.435f, 1.8f, 0), V(0.03f, 3.58f, 0.6f), 0.002f);
        drinks.Box(White, V(0, 2.9f, 0), V(0.9f, 1.38f, 0.6f), 0.002f);
        drinks.Box(White, V(0, 0.18f, 0), V(0.9f, 0.34f, 0.6f), 0.002f);
        drinks.Box(LightPanel, V(0, 2.19f, -0.24f), V(0.8f, 0.012f, 0.03f), 0.002f);
        var random = new System.Random(11);
        var bottles = new[] { White, Sage, Water, Sand, LightGrey, Water };
        var bottle = Shapes.Lathe(20, new Vector2(0, 0), new Vector2(0.03f, 0), new Vector2(0.032f, 0.13f), new Vector2(0.014f, 0.175f), new Vector2(0.014f, 0.2f), new Vector2(0, 0.2f));
        for (var shelf = 0; shelf < 6; shelf++)
        {
            var y = 0.38f + shelf * 0.3f;
            drinks.Box(Aluminium, V(0, y, 0), V(0.83f, 0.01f, 0.5f), 0.002f);
            var kind = bottles[(shelf + random.Next(2)) % bottles.Length];
            for (var slot = 0; slot < 9; slot++)
            {
                drinks.Add(bottle, kind, V(-0.36f + slot * 0.09f, y + 0.006f, -0.2f));
                drinks.Add(bottle, kind, V(-0.36f + slot * 0.09f, y + 0.006f, -0.1f));
            }
        }
        drinks.Box(Glass, V(0, 1.28f, -0.3f), V(0.86f, 1.84f, 0.01f), 0.002f);
        drinks.Rod(Aluminium, V(-0.37f, 0.9f, -0.34f), V(-0.37f, 1.7f, -0.34f), 0.01f);
        drinks.Save();
    }

    // Modelled on a good hotel: hung toilets, a stone vanity, one wall of mirror.
    static void Bathroom()
    {
        var toilet = new Piece("Toilet");
        toilet.AddScaled(Shapes.Lathe(40, new Vector2(0, 0.12f), new Vector2(0.09f, 0.12f), new Vector2(0.15f, 0.2f), new Vector2(0.182f, 0.34f), new Vector2(0.18f, 0.375f), new Vector2(0.14f, 0.375f), new Vector2(0.115f, 0.3f), new Vector2(0.03f, 0.22f), new Vector2(0, 0.22f)), Ceramic, V(0, 0, -0.04f), V(1f, 1f, 1.36f));
        toilet.Box(Ceramic, V(0, 0.27f, 0.17f), V(0.35f, 0.21f, 0.2f), 0.04f);
        toilet.AddScaled(Shapes.Lathe(40, new Vector2(0, 0.385f), new Vector2(0.178f, 0.385f), new Vector2(0.186f, 0.395f), new Vector2(0.182f, 0.412f), new Vector2(0, 0.415f)), White, V(0, 0, -0.04f), V(1f, 1f, 1.36f));
        toilet.Box(Chrome, V(0, 0.98f, 0.262f), V(0.25f, 0.16f, 0.012f), 0.004f);
        toilet.Box(Aluminium, V(-0.05f, 0.98f, 0.254f), V(0.11f, 0.11f, 0.008f), 0.003f);
        toilet.Box(Aluminium, V(0.068f, 0.98f, 0.254f), V(0.09f, 0.11f, 0.008f), 0.003f);
        toilet.Save();

        new Piece("StallDoor").Box(Oak, V(0.42f, 1.195f, 0), V(0.832f, 2.38f, 0.04f), 0.003f)
            .Rod(Aluminium, V(0.76f, 0.9f, 0.055f), V(0.76f, 1.2f, 0.055f), 0.009f)
            .Rod(Aluminium, V(0.76f, 0.95f, 0.02f), V(0.76f, 0.95f, 0.055f), 0.006f)
            .Rod(Aluminium, V(0.76f, 1.15f, 0.02f), V(0.76f, 1.15f, 0.055f), 0.006f).Save();
        new Piece("ToiletRoll").Box(Chrome, V(0, 0.07f, 0), V(0.14f, 0.012f, 0.012f), 0.004f)
            .Add(Shapes.Cylinder(0.052f, 0.1f), Paper, V(0, 0.03f, 0), V(0, 0, 90)).Save(false, false);

        var sinks = new Piece("SinkCounter");
        sinks.Add(Shapes.Box(V(4.5f, 0.06f, 0.58f), 0.006f, 2), Marble, V(0, 0.83f, 0));
        sinks.Box(Marble, V(0, 0.74f, -0.27f), V(4.5f, 0.13f, 0.03f), 0.004f);
        sinks.Box(Oak, V(0, 0.42f, 0.04f), V(4.4f, 0.03f, 0.44f), 0.004f);
        for (var i = 0; i < 5; i++)
        {
            sinks.Box(Linen, V(-0.75f, 0.463f + i * 0.045f, 0.02f), V(0.42f, 0.042f, 0.3f), 0.018f);
            sinks.Box(Linen, V(0.75f, 0.463f + i * 0.045f, 0.02f), V(0.42f, 0.042f, 0.3f), 0.018f);
        }
        sinks.Box(LightPanel, V(0, 0.795f, 0.24f), V(4.3f, 0.012f, 0.02f), 0.002f);
        foreach (var x in new[] { -1.5f, 0f, 1.5f })
        {
            sinks.AddScaled(Shapes.Lathe(48, new Vector2(0.12f, 0), new Vector2(0.17f, 0.01f), new Vector2(0.205f, 0.1f), new Vector2(0.203f, 0.115f), new Vector2(0.195f, 0.115f), new Vector2(0.16f, 0.035f), new Vector2(0.03f, 0.02f), new Vector2(0, 0.02f)), Ceramic, V(x, 0.86f, -0.05f), V(1.2f, 1.05f, 0.92f));
            sinks.Add(Shapes.Cylinder(0.02f, 0.005f), Chrome, V(x, 0.884f, -0.05f));
            sinks.Rod(Chrome, V(x, 0.86f, 0.2f), V(x, 1.1f, 0.2f), 0.013f, 20);
            sinks.Rod(Chrome, V(x, 1.095f, 0.21f), V(x, 1.085f, 0.03f), 0.011f, 20);
            sinks.Rod(Chrome, V(x, 1.09f, 0.04f), V(x, 1.06f, 0.035f), 0.009f, 16);
            sinks.Rod(White, V(x + 0.36f, 0.862f, 0.12f), V(x + 0.36f, 0.99f, 0.12f), 0.03f, 24);
            sinks.Rod(Chrome, V(x + 0.36f, 0.99f, 0.12f), V(x + 0.36f, 1.03f, 0.12f), 0.007f);
            sinks.Rod(Chrome, V(x + 0.36f, 1.03f, 0.13f), V(x + 0.36f, 1.03f, 0.07f), 0.006f);
        }
        sinks.Save(true);

        new Piece("BathroomMirror").Box(LightPanel, V(0, 0, 0.012f), V(4.52f, 1.82f, 0.012f), 0.002f)
            .Box(Mirror, V(0, 0, 0), V(4.44f, 1.74f, 0.012f), 0.002f).Save(false, false);
        new Piece("TallMirror").Box(LightPanel, V(0, 0, 0.012f), V(1.06f, 2.26f, 0.012f), 0.002f)
            .Box(Mirror, V(0, 0, 0), V(0.98f, 2.18f, 0.012f), 0.002f).Save(false, false);
        new Piece("TowelPanel").Box(Steel, V(0, 0, 0), V(0.36f, 0.9f, 0.02f), 0.004f)
            .Box(Charcoal, V(0, 0.18f, -0.011f), V(0.26f, 0.05f, 0.004f), 0.0015f)
            .Box(Linen, V(0, 0.165f, -0.013f), V(0.2f, 0.045f, 0.006f), 0.002f)
            .Box(Charcoal, V(0, -0.16f, -0.011f), V(0.26f, 0.12f, 0.004f), 0.0015f).Save(false, false);
        new Piece("Bench").Box(Linen, V(0, 0.42f, 0), V(1.6f, 0.1f, 0.44f), 0.035f)
            .Box(Oak, V(0, 0.35f, 0), V(1.6f, 0.04f, 0.44f), 0.005f)
            .Box(Oak, V(-0.7f, 0.165f, 0), V(0.05f, 0.33f, 0.4f), 0.005f)
            .Box(Oak, V(0.7f, 0.165f, 0), V(0.05f, 0.33f, 0.4f), 0.005f).Save();
    }
}
