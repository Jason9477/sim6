using UnityEngine;
using static Mats;

// Desks, chairs, computers and meeting furniture. Whoever uses a piece sits or
// stands on its -Z side and looks toward +Z.
public static class Furniture
{
    public static void Build()
    {
        Workstation();
        Chairs();
        Meeting();
        BossOffice();
        Reception();
        Lounge();
        PrinterCorner();
        WallThings();
        Doors();
    }

    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

    static void Workstation()
    {
        // A long white bench is six of these side by side.
        var desk = new Piece("Desk");
        desk.Box(White, V(0, 0.7275f, 0), V(1.798f, 0.025f, 0.798f), 0.004f);
        desk.Box(Oak, V(0, 0.71f, 0), V(1.796f, 0.012f, 0.79f), 0.002f);
        foreach (var x in new[] { -0.87f, 0.87f })
        {
            desk.Box(White, V(x, 0.35f, -0.35f), V(0.04f, 0.7f, 0.04f), 0.01f);
            desk.Box(White, V(x, 0.35f, 0.38f), V(0.04f, 0.7f, 0.04f), 0.01f);
            desk.Box(White, V(x, 0.685f, 0), V(0.04f, 0.04f, 0.74f), 0.006f);
        }
        desk.Box(White, V(0, 0.62f, 0.33f), V(1.5f, 0.1f, 0.1f), 0.012f);
        desk.Save(true);

        var pedestal = new Piece("Pedestal");
        pedestal.Box(White, V(0, 0.29f, 0), V(0.38f, 0.54f, 0.5f), 0.014f);
        for (var i = 0; i < 3; i++)
        {
            pedestal.Box(White, V(0, 0.115f + i * 0.175f, -0.254f), V(0.37f, 0.168f, 0.014f), 0.004f);
        }
        pedestal.Box(Charcoal, V(0, 0.012f, 0), V(0.32f, 0.024f, 0.42f));
        pedestal.Save();

        var monitor = new Piece("Monitor");
        monitor.Box(Black, V(0, 0.36f, 0), V(0.622f, 0.362f, 0.012f), 0.005f);
        monitor.Box(Aluminium, V(0, 0.36f, 0.008f), V(0.626f, 0.366f, 0.016f), 0.0075f);
        monitor.Box(Aluminium, V(0, 0.19f, 0.045f), V(0.16f, 0.37f, 0.01f), 0.004f, V(6, 0, 0));
        monitor.Box(Aluminium, V(0, 0.005f, 0.03f), V(0.2f, 0.01f, 0.19f), 0.0045f);
        monitor.Save(false, false);
        new Piece("ScreenCard").Add(Shapes.Card(0.606f, 0.342f), ScreenOff, V(0, 0, 0)).Save(false, false);

        var keyboard = new Piece("Keyboard");
        keyboard.Box(Aluminium, V(0, 0.008f, 0), V(0.44f, 0.014f, 0.135f), 0.004f, V(-3, 0, 0));
        var key = Shapes.Box(V(0.0155f, 0.007f, 0.0155f), 0.002f, 1);
        for (var row = 0; row < 6; row++)
        {
            for (var column = 0; column < 22; column++)
            {
                if (row == 0 && column > 4 && column < 13)
                {
                    continue;
                }
                keyboard.Add(key, Keys, V(-0.2f + column * 0.0191f, 0.0165f + row * 0.0011f, -0.05f + row * 0.0198f), V(-3, 0, 0));
            }
        }
        keyboard.Box(Keys, V(-0.03f, 0.0165f, -0.05f), V(0.15f, 0.007f, 0.0155f), 0.002f, V(-3, 0, 0));
        keyboard.Save(false, false);

        new Piece("Mouse")
            .Box(White, V(0, 0.013f, 0), V(0.058f, 0.026f, 0.112f), 0.0125f)
            .Save(false, false);

        Mug("MugWhite", White);
        Mug("MugSage", Sage);
        Mug("MugSand", Sand);

        var books = new Piece("NotebookPile");
        books.Box(Sand, V(0, 0.012f, 0), V(0.15f, 0.022f, 0.21f), 0.003f, V(0, 6, 0));
        books.Box(Paper, V(0.005f, 0.031f, 0), V(0.145f, 0.014f, 0.205f), 0.002f, V(0, -4, 0));
        books.Box(White, V(0, 0.045f, 0), V(0.14f, 0.013f, 0.2f), 0.003f, V(0, 9, 0));
        books.Save(false, false);

        var papers = new Piece("Papers");
        for (var i = 0; i < 5; i++)
        {
            papers.Box(Paper, V(i * 0.003f, 0.001f + i * 0.0012f, 0), V(0.21f, 0.0008f, 0.297f), 0.0003f, V(0, i * 5 - 8, 0));
        }
        papers.Save(false, false);

        new Piece("NameSign")
            .Box(White, V(0, 0.03f, 0), V(0.18f, 0.06f, 0.012f), 0.003f, V(18, 0, 0))
            .Box(Steel, V(0, 0.004f, 0.012f), V(0.18f, 0.006f, 0.04f), 0.002f)
            .Save(false, false);

        var laptop = new Piece("Laptop");
        laptop.Box(Aluminium, V(0, 0.009f, 0), V(0.32f, 0.016f, 0.22f), 0.005f);
        laptop.Box(Keys, V(0, 0.018f, 0.025f), V(0.28f, 0.002f, 0.1f), 0.0008f);
        laptop.Box(MidGrey, V(0, 0.018f, -0.065f), V(0.1f, 0.0015f, 0.06f), 0.0006f);
        laptop.Box(Aluminium, V(0, 0.12f, 0.137f), V(0.32f, 0.212f, 0.007f), 0.003f, V(14, 0, 0));
        laptop.Save(false, false);
        new Piece("LaptopScreen").Add(Shapes.Card(0.3f, 0.19f), ScreenOff, Vector3.zero).Save(false, false);

        var phone = new Piece("DeskPhone");
        phone.Box(White, V(0, 0.03f, 0), V(0.2f, 0.035f, 0.19f), 0.01f, V(-14, 0, 0));
        phone.Box(LightGrey, V(-0.065f, 0.058f, 0), V(0.05f, 0.032f, 0.19f), 0.014f, V(-14, 0, 0));
        phone.Box(ScreenOff, V(0.035f, 0.062f, 0.055f), V(0.1f, 0.004f, 0.045f), 0.001f, V(-14, 0, 0));
        for (var i = 0; i < 12; i++)
        {
            phone.Box(LightGrey, V(0.005f + i % 3 * 0.028f, 0.05f + i / 3 * 0.0055f, -0.055f + i / 3 * 0.022f), V(0.02f, 0.006f, 0.014f), 0.002f, V(-14, 0, 0));
        }
        phone.Save(false, false);

        var lamp = new Piece("DeskLamp");
        lamp.Add(Shapes.Cylinder(0.085f, 0.018f), White, V(0, 0.009f, 0));
        lamp.Rod(White, V(0, 0.018f, 0), V(0, 0.27f, 0.1f), 0.007f);
        lamp.Rod(White, V(0, 0.27f, 0.1f), V(0, 0.42f, -0.12f), 0.007f);
        lamp.Add(Shapes.Ball(0.014f, 12), Steel, V(0, 0.27f, 0.1f));
        lamp.Add(Shapes.Cylinder(0.062f, 0.07f, 24, 0.028f), White, V(0, 0.41f, -0.15f), V(-14, 0, 0));
        lamp.Save(false, false);

        var headset = new Piece("Headset");
        for (var i = 0; i < 14; i++)
        {
            var a = Mathf.PI * i / 14f;
            var b = Mathf.PI * (i + 1) / 14f;
            headset.Rod(White, V(Mathf.Cos(a) * 0.075f, 0.03f + Mathf.Sin(a) * 0.085f, 0), V(Mathf.Cos(b) * 0.075f, 0.03f + Mathf.Sin(b) * 0.085f, 0), 0.006f, 8);
        }
        headset.Box(White, V(-0.075f, 0.03f, 0), V(0.026f, 0.06f, 0.055f), 0.012f);
        headset.Box(White, V(0.075f, 0.03f, 0), V(0.026f, 0.06f, 0.055f), 0.012f);
        headset.Save(false, false);
    }

    static void Mug(string name, Material material)
    {
        var mug = new Piece(name);
        mug.Add(Shapes.Lathe(24, new Vector2(0, 0), new Vector2(0.036f, 0), new Vector2(0.04f, 0.005f), new Vector2(0.041f, 0.092f),
            new Vector2(0.038f, 0.095f), new Vector2(0.036f, 0.09f), new Vector2(0.035f, 0.07f)), material, Vector3.zero);
        mug.Add(Shapes.Cylinder(0.0352f, 0.003f), Coffee, V(0, 0.071f, 0));
        for (var i = 0; i < 8; i++)
        {
            var a = Mathf.PI * (i / 8f - 0.5f);
            var b = Mathf.PI * ((i + 1) / 8f - 0.5f);
            mug.Rod(material, V(0.039f + Mathf.Cos(a) * 0.026f, 0.05f + Mathf.Sin(a) * 0.03f, 0), V(0.039f + Mathf.Cos(b) * 0.026f, 0.05f + Mathf.Sin(b) * 0.03f, 0), 0.0055f, 8);
        }
        mug.Save(false, false);
    }

    static void Chairs()
    {
        var chair = new Piece("OfficeChair");
        for (var i = 0; i < 5; i++)
        {
            var turn = Quaternion.Euler(0, i * 72f, 0);
            chair.Box(Aluminium, turn * V(0, 0.082f, 0.16f), V(0.05f, 0.032f, 0.3f), 0.012f, V(5, i * 72f, 0));
            chair.Add(Shapes.Cylinder(0.028f, 0.022f, 16), Black, turn * V(0.016f, 0.029f, 0.3f), V(0, i * 72f + 20f, 90));
            chair.Add(Shapes.Cylinder(0.028f, 0.022f, 16), Black, turn * V(-0.016f, 0.029f, 0.3f), V(0, i * 72f + 20f, 90));
        }
        chair.Add(Shapes.Cylinder(0.034f, 0.12f), Aluminium, V(0, 0.13f, 0));
        chair.Add(Shapes.Cylinder(0.018f, 0.2f), Chrome, V(0, 0.26f, 0));
        chair.Box(White, V(0, 0.365f, 0), V(0.2f, 0.05f, 0.26f), 0.014f);
        chair.Add(Shapes.Panel(0.5f, 0.48f, 0.085f, 0.13f, 0.12f), Fabric, V(0, 0.42f, -0.01f), V(-90, 0, 0));
        chair.Box(White, V(0, 0.5f, -0.275f), V(0.07f, 0.34f, 0.028f), 0.01f, V(-9, 0, 0));
        chair.Add(Shapes.Panel(0.47f, 0.58f, 0.03f, 0.13f, 0.6f), Mats.Mesh, V(0, 0.8f, -0.285f), V(-8, 180, 0));
        chair.Add(Shapes.Panel(0.5f, 0.61f, 0.018f, 0.145f, 0.6f), White, V(0, 0.8f, -0.297f), V(-8, 180, 0));
        chair.Add(Shapes.Panel(0.34f, 0.09f, 0.04f, 0.04f, 0.6f), White, V(0, 0.66f, -0.262f), V(-8, 180, 0));
        foreach (var x in new[] { -0.285f, 0.285f })
        {
            chair.Box(White, V(x, 0.53f, -0.03f), V(0.028f, 0.22f, 0.05f), 0.01f);
            chair.Box(White, V(x * 0.86f, 0.41f, -0.03f), V(0.12f, 0.025f, 0.05f), 0.009f);
            chair.Box(LightGrey, V(x, 0.65f, -0.01f), V(0.085f, 0.028f, 0.25f), 0.012f);
        }
        chair.Save(false, false);

        var cafe = new Piece("CafeChair");
        cafe.Add(Shapes.Panel(0.44f, 0.44f, 0.022f, 0.12f, 0.3f), White, V(0, 0.445f, 0), V(-90, 0, 0));
        cafe.Add(Shapes.Panel(0.44f, 0.4f, 0.02f, 0.13f, 1f), White, V(0, 0.65f, -0.225f), V(-13, 180, 0));
        foreach (var x in new[] { -1f, 1f })
        {
            cafe.Rod(Oak, V(x * 0.16f, 0.44f, 0.15f), V(x * 0.21f, 0, 0.21f), 0.014f);
            cafe.Rod(Oak, V(x * 0.16f, 0.44f, -0.15f), V(x * 0.21f, 0, -0.21f), 0.014f);
            cafe.Rod(Aluminium, V(x * 0.1f, 0.52f, -0.215f), V(x * 0.1f, 0.435f, -0.1f), 0.007f);
        }
        cafe.Save();

        var stool = new Piece("BarStool");
        stool.Add(Shapes.Cylinder(0.17f, 0.035f), Oak, V(0, 0.72f, 0));
        for (var i = 0; i < 4; i++)
        {
            var turn = Quaternion.Euler(0, 45 + i * 90, 0);
            stool.Rod(Aluminium, turn * V(0, 0.71f, 0.11f), turn * V(0, 0, 0.2f), 0.009f);
            stool.Rod(Aluminium, turn * V(0, 0.25f, 0.17f), Quaternion.Euler(0, 135 + i * 90, 0) * V(0, 0.25f, 0.17f), 0.007f);
        }
        stool.Save();
    }

    static void Meeting()
    {
        // One long oak table for the whole team: 7.2 m, six on each side and one at each end.
        var table = new Piece("MeetingTable");
        table.Add(Shapes.Box(V(7.2f, 0.045f, 1.6f), 0.02f, 4), Oak, V(0, 0.7275f, 0));
        foreach (var x in new[] { -2.7f, 0f, 2.7f })
        {
            table.Box(White, V(x, 0.35f, 0), V(0.5f, 0.7f, 0.5f), 0.02f);
        }
        table.Box(Aluminium, V(0, 0.7505f, 0), V(5.4f, 0.003f, 0.1f), 0.001f);
        table.Save(true);

        var conference = new Piece("ConferencePhone");
        for (var i = 0; i < 3; i++)
        {
            conference.Box(White, Quaternion.Euler(0, i * 120, 0) * V(0, 0.018f, 0.075f), V(0.075f, 0.03f, 0.15f), 0.014f, V(6, i * 120, 0));
        }
        conference.Add(Shapes.Cylinder(0.055f, 0.036f), LightGrey, V(0, 0.022f, 0));
        conference.Save(false, false);

        var board = new Piece("Whiteboard");
        board.Box(Ceramic, V(0, 0, 0), V(2.4f, 1.3f, 0.012f), 0.003f);
        board.Box(Aluminium, V(0, 0, 0.012f), V(2f, 0.9f, 0.012f), 0.002f);
        board.Save();
        new Piece("WhiteboardInk").Add(Shapes.Card(2.1f, 1.05f), OfficeArt.WhiteboardInk(), Vector3.zero).Save(false, false);

        new Piece("WallScreen")
            .Box(Black, V(0, 0, 0), V(1.94f, 1.11f, 0.04f), 0.008f)
            .Box(Charcoal, V(0, 0, 0.035f), V(0.6f, 0.4f, 0.04f))
            .Save(false, false);
        new Piece("WallScreenCard").Add(Shapes.Card(1.905f, 1.072f), ScreenOff, Vector3.zero).Save(false, false);
    }

    public static void BossOffice()
    {
        var desk = new Piece("BossDesk");
        desk.Add(Shapes.Box(V(2.6f, 0.05f, 1.05f), 0.012f, 3), Oak, V(0, 0.745f, 0));
        desk.Box(Aluminium, V(0, 0.714f, 0), V(2.52f, 0.012f, 1.00f), 0.004f);
        desk.Box(Oak, V(-1.18f, 0.36f, 0), V(0.05f, 0.72f, 0.95f), 0.006f);
        desk.Box(Oak, V(0, 0.42f, 0.42f), V(2.32f, 0.58f, 0.025f), 0.004f);
        desk.Box(Charcoal, V(0.94f, 0.015f, 0), V(0.48f, 0.03f, 0.88f), 0.008f);
        desk.Box(Oak, V(0.94f, 0.36f, 0), V(0.52f, 0.72f, 0.95f), 0.006f);
        for (var i = 0; i < 3; i++)
        {
            desk.Box(White, V(0.94f, 0.13f + i * 0.23f, -0.48f), V(0.49f, 0.222f, 0.018f), 0.004f);
        }
        desk.Save(true);

        var chair = new Piece("BossChair");
        for (var i = 0; i < 5; i++)
        {
            var turn = Quaternion.Euler(0, i * 72f, 0);
            chair.Box(Chrome, turn * V(0, 0.082f, 0.17f), V(0.045f, 0.03f, 0.32f), 0.012f, V(5, i * 72f, 0));
            chair.Add(Shapes.Cylinder(0.03f, 0.045f, 16), Black, turn * V(0, 0.031f, 0.32f), V(0, i * 72f + 30f, 90));
        }
        chair.Add(Shapes.Cylinder(0.026f, 0.3f), Chrome, V(0, 0.22f, 0));
        chair.Add(Shapes.Panel(0.56f, 0.55f, 0.15f, 0.14f, 0.1f), Leather, V(0, 0.43f, 0), V(-90, 0, 0));
        chair.Add(Shapes.Panel(0.55f, 0.76f, 0.13f, 0.15f, 0.45f), Leather, V(0, 0.87f, -0.29f), V(-10, 180, 0));
        chair.Add(Shapes.Panel(0.38f, 0.19f, 0.1f, 0.08f, 0.45f), Leather, V(0, 1.1f, -0.265f), V(-10, 180, 0));
        chair.Add(Shapes.Panel(0.42f, 0.2f, 0.1f, 0.08f, 0.45f), Leather, V(0, 0.68f, -0.2f), V(-10, 180, 0));
        foreach (var x in new[] { -0.31f, 0.31f })
        {
            chair.Box(Chrome, V(x, 0.53f, 0), V(0.022f, 0.24f, 0.045f), 0.008f);
            chair.Add(Shapes.Box(V(0.07f, 0.05f, 0.34f), 0.022f, 4), Leather, V(x, 0.665f, 0));
        }
        chair.Save(false, false);

        for (var set = 0; set < 3; set++)
        {
            var books = new Piece("Books" + (char)('A' + set));
            var random = new System.Random(set * 17 + 3);
            var covers = new[] { White, Paper, Sand, Sage, LightGrey, White, Linen, Charcoal, Paper };
            var x = -0.36f;
            while (x < 0.34f)
            {
                var width = 0.018f + (float)random.NextDouble() * 0.03f;
                var height = 0.2f + (float)random.NextDouble() * 0.09f;
                var lean = random.NextDouble() < 0.12 ? 9f : 0f;
                books.Box(covers[random.Next(covers.Length)], V(x + width / 2, height / 2, 0), V(width, height, 0.16f + (float)random.NextDouble() * 0.04f), 0.003f, V(0, 0, lean));
                x += width + 0.002f + lean * 0.004f;
                if (random.NextDouble() < 0.1)
                {
                    x += 0.09f;
                }
            }
            books.Save(false, false);
        }

        var binders = new Piece("Binders");
        for (var i = 0; i < 10; i++)
        {
            binders.Box(i % 4 == 0 ? Sand : i % 3 == 0 ? LightGrey : White, V(-0.36f + i * 0.077f, 0.158f, 0), V(0.072f, 0.315f, 0.27f), 0.004f);
            binders.Box(Paper, V(-0.36f + i * 0.077f, 0.2f, -0.136f), V(0.045f, 0.12f, 0.002f), 0.0008f);
        }
        binders.Save(false, false);
    }

    static void Reception()
    {
        // A white block with an oak ledge for visitors.
        var desk = new Piece("ReceptionDesk");
        desk.Box(White, V(0, 0.53f, 0.36f), V(4.2f, 1.06f, 0.09f), 0.02f);
        desk.Box(White, V(-2.055f, 0.53f, 0), V(0.09f, 1.06f, 0.8f), 0.02f);
        desk.Box(White, V(2.055f, 0.53f, 0), V(0.09f, 1.06f, 0.8f), 0.02f);
        desk.Add(Shapes.Box(V(4.24f, 0.04f, 0.36f), 0.008f, 3), Oak, V(0, 1.08f, 0.26f));
        desk.Box(Oak, V(0, 0.73f, -0.03f), V(4.02f, 0.03f, 0.7f), 0.005f);
        desk.Save(true);

        var frame = new Piece("ElevatorFrame");
        frame.Box(Aluminium, V(-0.65f, 1.2f, 0), V(0.1f, 2.4f, 0.12f), 0.005f);
        frame.Box(Aluminium, V(0.65f, 1.2f, 0), V(0.1f, 2.4f, 0.12f), 0.005f);
        frame.Box(Aluminium, V(0, 2.44f, 0), V(1.4f, 0.1f, 0.12f), 0.005f);
        frame.Box(White, V(0.92f, 1.12f, 0.03f), V(0.09f, 0.2f, 0.02f), 0.004f);
        frame.Add(Shapes.Cylinder(0.018f, 0.012f), LightPanel, V(0.92f, 1.15f, 0.045f), V(90, 0, 0));
        frame.Add(Shapes.Cylinder(0.018f, 0.012f), Steel, V(0.92f, 1.09f, 0.045f), V(90, 0, 0));
        frame.Save(false, false);
        new Piece("ElevatorDoor").Box(Steel, V(0, 1.195f, 0), V(0.6f, 2.39f, 0.035f), 0.003f).Save(false, true);
    }

    static void Lounge()
    {
        var sofa = new Piece("Sofa");
        sofa.Box(Oak, V(0, 0.13f, 0), V(2.3f, 0.04f, 0.8f), 0.008f);
        foreach (var x in new[] { -1f, 1f })
        {
            sofa.Rod(Aluminium, V(x, 0, -0.3f), V(x, 0.12f, -0.3f), 0.014f);
            sofa.Rod(Aluminium, V(x, 0, 0.3f), V(x, 0.12f, 0.3f), 0.014f);
            sofa.Box(Fabric, V(x * 0.505f, 0.34f, -0.07f), V(1f, 0.2f, 0.78f), 0.06f);
            sofa.Box(Fabric, V(x * 0.505f, 0.61f, 0.27f), V(0.98f, 0.46f, 0.2f), 0.08f, V(9, 0, 0));
            sofa.Box(Fabric, V(x * 1.1f, 0.38f, 0), V(0.16f, 0.46f, 0.9f), 0.06f);
        }
        sofa.Box(Fabric, V(0, 0.42f, 0.4f), V(2.3f, 0.54f, 0.12f), 0.05f);
        sofa.Box(Fabric, V(0, 0.2f, 0), V(2.3f, 0.12f, 0.86f), 0.04f);
        sofa.Box(Sand, V(-0.8f, 0.57f, 0.1f), V(0.42f, 0.42f, 0.13f), 0.06f, V(20, 12, 0));
        sofa.Save(true);

        // A low barrel chair: a ring of soft upright cushions on a slim round base.
        var chair = new Piece("LoungeChair");
        chair.Add(Shapes.Cylinder(0.27f, 0.024f, 64), Aluminium, V(0, 0.012f, 0));
        chair.Rod(Aluminium, V(0, 0.01f, 0), V(0, 0.2f, 0), 0.028f, 24);
        chair.Add(Shapes.Lathe(64, new Vector2(0, 0.17f), new Vector2(0.27f, 0.17f), new Vector2(0.33f, 0.2f), new Vector2(0.345f, 0.26f), new Vector2(0.345f, 0.36f), new Vector2(0.325f, 0.415f), new Vector2(0.27f, 0.435f), new Vector2(0, 0.44f)), Wool, V(0, 0, -0.02f));
        for (var i = 0; i < 15; i++)
        {
            // From one armrest around the back to the other; the back stands taller.
            var angle = -112f + i * 16f;
            var outward = Quaternion.Euler(0, angle, 0) * Vector3.forward;
            var tall = 0.36f + 0.16f * Mathf.Clamp01(Mathf.Cos(angle * Mathf.Deg2Rad) * 0.9f + 0.35f);
            chair.Add(Shapes.Box(V(0.115f, tall, 0.1f), 0.048f, 5), Wool, V(outward.x * 0.375f, 0.21f + tall / 2, outward.z * 0.375f), V(0, angle, 0));
        }
        chair.Save();

        // Full-height cupboards with nothing on show.
        var cupboard = new Piece("Cupboard");
        cupboard.Box(White, V(0, 1.8f, 0.01f), V(1.5f, 3.58f, 0.5f), 0.002f);
        cupboard.Box(Charcoal, V(0, 0.03f, -0.2f), V(1.5f, 0.06f, 0.1f), 0.001f);
        for (var i = 0; i < 2; i++)
        {
            cupboard.Box(White, V(-0.375f + i * 0.75f, 1.29f, -0.252f), V(0.744f, 2.44f, 0.02f), 0.002f);
            cupboard.Box(White, V(-0.375f + i * 0.75f, 3.05f, -0.252f), V(0.744f, 1.07f, 0.02f), 0.002f);
        }
        cupboard.Save(true);

        // The same cupboards with a lit oak niche to show a few objects.
        var niche = new Piece("DisplayWall");
        niche.Box(White, V(0, 0.45f, 0), V(3f, 0.9f, 0.45f), 0.002f);
        niche.Box(White, V(0, 2.8f, 0), V(3f, 1.58f, 0.45f), 0.002f);
        foreach (var x in new[] { -1.49f, 1.49f })
        {
            niche.Box(White, V(x, 1.45f, 0), V(0.02f, 1.12f, 0.45f), 0.002f);
        }
        niche.Box(Oak, V(0, 1.45f, 0.2f), V(2.96f, 1.12f, 0.02f), 0.002f);
        niche.Box(Oak, V(0, 0.908f, 0), V(2.96f, 0.016f, 0.45f), 0.002f);
        niche.Box(LightPanel, V(0, 2.004f, 0.16f), V(2.9f, 0.012f, 0.025f), 0.002f);
        niche.Box(Charcoal, V(0, 0.03f, -0.19f), V(3f, 0.06f, 0.08f), 0.001f);
        for (var i = 0; i < 4; i++)
        {
            niche.Box(White, V(-1.125f + i * 0.75f, 0.48f, -0.228f), V(0.744f, 0.83f, 0.018f), 0.002f);
            niche.Box(White, V(-1.125f + i * 0.75f, 2.8f, -0.228f), V(0.744f, 1.56f, 0.018f), 0.002f);
        }
        niche.Save(true);

        new Piece("VaseTall").Add(Shapes.Lathe(48, new Vector2(0, 0), new Vector2(0.06f, 0), new Vector2(0.095f, 0.1f), new Vector2(0.09f, 0.2f), new Vector2(0.045f, 0.31f), new Vector2(0.04f, 0.38f), new Vector2(0.046f, 0.4f), new Vector2(0.036f, 0.4f), new Vector2(0.03f, 0.3f), new Vector2(0, 0.29f)), Ceramic, Vector3.zero).Save(false, false);
        new Piece("VaseRound").Add(Shapes.Lathe(48, new Vector2(0, 0), new Vector2(0.06f, 0), new Vector2(0.12f, 0.06f), new Vector2(0.125f, 0.12f), new Vector2(0.08f, 0.19f), new Vector2(0.04f, 0.205f), new Vector2(0.032f, 0.2f), new Vector2(0.03f, 0.16f), new Vector2(0, 0.15f)), Sand, Vector3.zero).Save(false, false);
        new Piece("StoneBowl").Add(Shapes.Lathe(56, new Vector2(0, 0), new Vector2(0.08f, 0), new Vector2(0.18f, 0.07f), new Vector2(0.2f, 0.11f), new Vector2(0.19f, 0.112f), new Vector2(0.12f, 0.045f), new Vector2(0, 0.03f)), Marble, Vector3.zero).Save(false, false);
        new Piece("Sculpture").Add(Shapes.Ball(0.1f, 28), Marble, V(0, 0.3f, 0)).Add(Shapes.Ball(0.065f, 24), Chrome, V(0.02f, 0.455f, 0))
            .Box(Stone, V(0, 0.1f, 0), V(0.16f, 0.2f, 0.16f), 0.004f).Save(false, false);

        var table = new Piece("RoundTable");
        table.Add(Shapes.Lathe(64, new Vector2(0, 0.34f), new Vector2(0.52f, 0.34f), new Vector2(0.55f, 0.355f), new Vector2(0.55f, 0.365f), new Vector2(0.54f, 0.375f), new Vector2(0, 0.375f)), Stone, Vector3.zero);
        table.Add(Shapes.Cylinder(0.24f, 0.34f, 48), Oak, V(0, 0.17f, 0));
        table.Save(true);

        var side = new Piece("Sideboard");
        side.Box(White, V(0, 0.4f, 0), V(2.4f, 0.6f, 0.45f), 0.006f);
        side.Box(Oak, V(0, 0.71f, 0), V(2.42f, 0.025f, 0.47f), 0.004f);
        side.Box(Charcoal, V(0, 0.05f, 0.02f), V(2.3f, 0.1f, 0.38f), 0.004f);
        for (var i = 0; i < 4; i++)
        {
            side.Box(White, V(-0.9f + i * 0.6f, 0.4f, -0.23f), V(0.594f, 0.59f, 0.018f), 0.003f);
        }
        side.Save(true);

        var shelf = new Piece("Shelves");
        foreach (var x in new[] { -0.44f, 0.44f })
        {
            shelf.Box(White, V(x, 1.15f, 0), V(0.025f, 2.3f, 0.34f), 0.003f);
        }
        shelf.Box(White, V(0, 1.15f, 0.165f), V(0.88f, 2.3f, 0.012f), 0.002f);
        for (var i = 0; i < 6; i++)
        {
            shelf.Box(Oak, V(0, 0.06f + i * 0.445f, 0), V(0.86f, 0.025f, 0.32f), 0.003f);
        }
        shelf.Save(true);

        // A round white planter with a bench around it, for a full-size indoor tree.
        var tree = new Piece("TreeBench");
        tree.Add(Shapes.Lathe(72, new Vector2(0.52f, 0), new Vector2(0.52f, 0.62f), new Vector2(0.5f, 0.64f), new Vector2(0.46f, 0.64f), new Vector2(0.45f, 0.56f), new Vector2(0, 0.56f)), White, Vector3.zero);
        tree.Add(Shapes.Lathe(72, new Vector2(0.52f, 0.4f), new Vector2(0.96f, 0.4f), new Vector2(0.99f, 0.415f), new Vector2(0.99f, 0.435f), new Vector2(0.97f, 0.45f), new Vector2(0.52f, 0.45f)), Oak, Vector3.zero);
        tree.Add(Shapes.Lathe(72, new Vector2(0.5f, 0.02f), new Vector2(0.84f, 0.02f), new Vector2(0.86f, 0.04f), new Vector2(0.86f, 0.4f), new Vector2(0.5f, 0.4f)), White, Vector3.zero);
        tree.Add(Shapes.Cylinder(0.45f, 0.02f, 48), Coffee, V(0, 0.565f, 0));
        tree.Save(true);

        Planter("PlanterLarge", 0.29f, 0.56f);
        Planter("PlanterSmall", 0.085f, 0.15f);
    }

    static void Planter(string name, float radius, float height)
    {
        new Piece(name)
            .Add(Shapes.Lathe(48, new Vector2(0, 0), new Vector2(radius * 0.8f, 0), new Vector2(radius * 0.84f, height * 0.02f), new Vector2(radius, height), new Vector2(radius * 0.94f, height), new Vector2(radius * 0.9f, height * 0.86f), new Vector2(0, height * 0.86f)), White, Vector3.zero)
            .Add(Shapes.Cylinder(radius * 0.9f, height * 0.02f, 36), Coffee, V(0, height * 0.87f, 0))
            .Save(false, height > 0.3f);
    }

    static void PrinterCorner()
    {
        var printer = new Piece("Printer");
        printer.Box(LightGrey, V(0, 0.44f, 0), V(0.6f, 0.86f, 0.62f), 0.014f);
        for (var i = 0; i < 4; i++)
        {
            printer.Box(White, V(0, 0.13f + i * 0.155f, -0.312f), V(0.56f, 0.145f, 0.02f), 0.006f);
            printer.Box(Charcoal, V(0, 0.175f + i * 0.155f, -0.323f), V(0.2f, 0.025f, 0.006f), 0.002f);
        }
        printer.Box(Charcoal, V(0, 0.84f, 0), V(0.6f, 0.1f, 0.58f), 0.01f);
        printer.Box(Paper, V(-0.02f, 0.87f, -0.05f), V(0.3f, 0.006f, 0.21f), 0.001f);
        printer.Box(LightGrey, V(0, 1f, 0.02f), V(0.6f, 0.13f, 0.56f), 0.016f);
        printer.Box(White, V(0, 1.12f, 0.03f), V(0.58f, 0.1f, 0.5f), 0.022f);
        printer.Box(ScreenOff, V(0.18f, 1.03f, -0.31f), V(0.22f, 0.012f, 0.14f), 0.004f, V(-32, 0, 0));
        for (var i = 0; i < 4; i++)
        {
            printer.Add(Shapes.Cylinder(0.03f, 0.03f, 14), Black, V(i % 2 == 0 ? -0.24f : 0.24f, 0.015f, i < 2 ? -0.24f : 0.24f));
        }
        printer.Save();

        var bin = new Piece("Bin");
        bin.Add(Shapes.Lathe(28, new Vector2(0, 0.004f), new Vector2(0.115f, 0.004f), new Vector2(0.12f, 0.012f), new Vector2(0.15f, 0.34f), new Vector2(0.144f, 0.344f), new Vector2(0.116f, 0.03f), new Vector2(0, 0.03f)), White, Vector3.zero);
        bin.Add(Shapes.Ball(0.045f, 9), Paper, V(0.03f, 0.07f, 0.02f));
        bin.Add(Shapes.Ball(0.04f, 7), Paper, V(-0.04f, 0.08f, -0.01f));
        bin.Save();

        var recycling = new Piece("RecyclingBins");
        var lids = new[] { White, Sage, LightGrey };
        for (var i = 0; i < 3; i++)
        {
            recycling.Box(White, V(-0.36f + i * 0.36f, 0.34f, 0), V(0.34f, 0.66f, 0.4f), 0.014f);
            recycling.Box(lids[i], V(-0.36f + i * 0.36f, 0.69f, 0), V(0.345f, 0.045f, 0.405f), 0.012f);
            recycling.Box(Black, V(-0.36f + i * 0.36f, 0.713f, 0), V(0.18f, 0.004f, 0.1f), 0.001f);
        }
        recycling.Save(true);

        var ream = new Piece("PaperReams");
        for (var i = 0; i < 6; i++)
        {
            ream.Box(i % 2 == 0 ? White : Paper, V(i % 2 * 0.01f, 0.028f + i * 0.054f, 0), V(0.3f, 0.052f, 0.215f), 0.004f, V(0, i * 3 - 6, 0));
        }
        ream.Save(false, false);
    }

    static void WallThings()
    {
        var vent = new Piece("SlotVent");
        vent.Box(Charcoal, V(0, 0.002f, 0), V(1.44f, 0.008f, 0.035f), 0.001f);
        vent.Box(White, V(0, 0, 0.024f), V(1.48f, 0.012f, 0.012f), 0.002f);
        vent.Box(White, V(0, 0, -0.024f), V(1.48f, 0.012f, 0.012f), 0.002f);
        vent.Save(false, false);

        new Piece("Sprinkler")
            .Add(Shapes.Cylinder(0.035f, 0.008f), White, V(0, -0.004f, 0))
            .Rod(Chrome, V(0, 0, 0), V(0, -0.045f, 0), 0.007f)
            .Add(Shapes.Cylinder(0.018f, 0.003f), Chrome, V(0, -0.047f, 0))
            .Save(false, false);
        new Piece("SmokeDetector")
            .Add(Shapes.Cylinder(0.03f, 0.04f, 24, 0.055f), White, V(0, -0.02f, 0))
            .Add(Shapes.Cylinder(0.004f, 0.004f, 8), Red, V(0.03f, -0.036f, 0))
            .Save(false, false);
        new Piece("ExitSign")
            .Box(White, V(0, 0, 0), V(0.4f, 0.19f, 0.04f), 0.006f)
            .Add(Shapes.Card(0.37f, 0.16f), OfficeArt.Exit(), V(0, 0, -0.0215f))
            .Add(Shapes.Card(0.37f, 0.16f), OfficeArt.Exit(), V(0, 0, 0.0215f), V(0, 180, 0))
            .Save(false, false);
        new Piece("LightSwitch")
            .Box(White, V(0, 0, 0), V(0.086f, 0.086f, 0.01f), 0.003f)
            .Box(White, V(0, 0, -0.007f), V(0.04f, 0.055f, 0.006f), 0.002f, V(4, 0, 0))
            .Save(false, false);
        new Piece("Outlet")
            .Box(White, V(0, 0, 0), V(0.12f, 0.076f, 0.008f), 0.003f)
            .Box(Charcoal, V(-0.022f, 0, -0.005f), V(0.004f, 0.012f, 0.002f), 0.0008f)
            .Box(Charcoal, V(-0.034f, 0, -0.005f), V(0.004f, 0.012f, 0.002f), 0.0008f)
            .Box(Charcoal, V(0.022f, 0, -0.005f), V(0.004f, 0.012f, 0.002f), 0.0008f)
            .Box(Charcoal, V(0.034f, 0, -0.005f), V(0.004f, 0.012f, 0.002f), 0.0008f)
            .Save(false, false);

        for (var i = 0; i < 4; i++)
        {
            new Piece("Picture" + (char)('A' + i))
                .Box(i % 2 == 0 ? White : Oak, V(0, 0, 0), V(0.74f, 0.98f, 0.028f), 0.004f)
                .Box(Paper, V(0, 0, -0.0145f), V(0.7f, 0.94f, 0.002f), 0.0005f)
                .Add(Shapes.Card(0.58f, 0.8f), OfficeArt.Print(i), V(0, 0, -0.0165f))
                .Save(false, false);
        }
    }

    static void Doors()
    {
        var wood = new Piece("DoorWood");
        wood.Box(Oak, V(0.46f, 1.247f, 0), V(0.915f, 2.485f, 0.042f), 0.003f);
        Handle(wood, 0.85f, 0.03f);
        wood.Save(false, true);

        // A single sheet of glass with a long pull on each side.
        var glass = new Piece("DoorGlass");
        glass.Box(Glass, V(0.46f, 1.25f, 0), V(0.915f, 2.48f, 0.012f), 0.002f);
        glass.Box(Aluminium, V(0.06f, 0.03f, 0), V(0.12f, 0.05f, 0.03f), 0.004f);
        glass.Box(Aluminium, V(0.06f, 2.47f, 0), V(0.12f, 0.05f, 0.03f), 0.004f);
        glass.Box(GlassFrost, V(0.46f, 1.0575f, 0), V(0.915f, 0.015f, 0.0136f), 0.001f);
        foreach (var z in new[] { -0.05f, 0.05f })
        {
            glass.Rod(Aluminium, V(0.84f, 0.65f, z), V(0.84f, 1.85f, z), 0.0125f, 20);
            glass.Rod(Aluminium, V(0.84f, 0.85f, 0), V(0.84f, 0.85f, z), 0.008f);
            glass.Rod(Aluminium, V(0.84f, 1.65f, 0), V(0.84f, 1.65f, z), 0.008f);
        }
        glass.Save(false, true);
    }

    static void Handle(Piece piece, float x, float z)
    {
        foreach (var side in new[] { -1f, 1f })
        {
            piece.Add(Shapes.Cylinder(0.026f, 0.01f), Steel, V(x, 1.02f, side * z), V(90, 0, 0));
            piece.Rod(Steel, V(x, 1.02f, side * z), V(x, 1.02f, side * (z + 0.035f)), 0.009f);
            piece.Rod(Steel, V(x + 0.005f, 1.02f, side * (z + 0.035f)), V(x - 0.115f, 1.02f, side * (z + 0.035f)), 0.009f);
        }
    }
}
