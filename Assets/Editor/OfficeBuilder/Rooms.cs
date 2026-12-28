using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Where everything stands. Built pieces face -Z at yaw 0; downloaded props face +Z.
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class Rooms
{
    // Where to stand to water each large plant.
    public static readonly List<Pose> PlantSpots = new List<Pose>();

    static Transform room;
    static System.Random Dice;

    public static void Build(Transform root)
    {
        Dice = new System.Random(12);
        PlantSpots.Clear();
        WorkRoom(root, 'A');
        WorkRoom(root, 'B');
        BossOffice(root);
        MeetingRoom(root);
        SnackRoom(root);
        Bathroom(root);
        Storage(root);
        Reception(root);
        Corridor(root);
        Overhead(root);
    }

    // Room B is Room A mirrored in the wall between them.
    static void WorkRoom(Transform root, char letter)
    {
        room = Group(root, "Work Room " + letter);
        var isA = letter == 'A';
        System.Func<float, float> X = x => isA ? x : 27f - x;
        System.Func<float, float> Turn = yaw => isA ? yaw : 360f - yaw;

        for (var i = 0; i < 6; i++)
        {
            var north = i >= 3;
            Desk($"Desk {letter}{i + 1}", X(5.25f) + (i % 3 - 1) * 1.8f, north ? 16.9f : 16.1f, north ? 180 : 0, i + (isA ? 0 : 6));
        }

        var wall = X(13.4f);
        Put("Whiteboard", wall, 1.62f, 15.6f, Turn(90));
        Ink(wall + (isA ? -0.0105f : 0.0105f), 1.62f, 15.6f, Turn(90));
        Put("Sideboard", X(13.18f), 0, 15.6f, Turn(90));
        Put(isA ? "VaseTall" : "StoneBowl", X(13.18f), 0.725f, 14.95f);
        SmallPlant(X(13.18f), 0.725f, 16.5f);

        Rug(X(11.1f), 18.9f, 3.8f, 3.2f);
        Put("Sofa", X(11.3f), 0, 20.15f);
        Put("RoundTable", X(11.3f), 0, 18.75f);
        Put("LoungeChair", X(9.75f), 0, 18.35f, Turn(252));
        Put("NotebookPile", X(11.2f), 0.375f, 18.7f, 20);
        Tree('d', X(0.85f), 20.1f, 1.35f, Turn(315));
        Tree('c', X(12.8f), 12.75f, 1.35f, Turn(140));
        Tree('c', X(8.9f), 20.3f, 1.15f, 0);
        Put("Bin", X(1.7f), 0, 16.5f);
    }

    // One workplace. The worker sits on the -Z side looking toward +Z.
    static void Desk(string name, float x, float z, float yaw, int number)
    {
        var outer = room;
        var desk = Group(room, name);
        desk.SetLocalPositionAndRotation(new Vector3(x, 0, z), Quaternion.Euler(0, yaw, 0));
        room = desk;

        Put("Desk", 0, 0, 0);
        var monitor = Put("Monitor", 0, 0.74f, 0.17f);
        monitor.name = "Monitor Main";
        Load("ScreenCard", monitor.transform).transform.localPosition = new Vector3(0, 0.36f, -0.0095f);
        Put("NameSign", 0.7f, 0.74f, -0.3f);
        Put("Keyboard", 0, 0.74f, -0.14f, Jitter(1));
        Put("Mouse", 0.34f + Jitter(0.02f), 0.74f, -0.13f, Jitter(8));
        GameObjectUtility.SetStaticEditorFlags(Put("OfficeChair", 0, 0, -0.62f, Jitter(2)), 0);

        // One or two personal things, so no two desks look the same.
        switch (number % 6)
        {
            case 0:
                SmallPlant(-0.68f, 0.74f, 0.2f);
                break;
            case 1:
                Put("MugWhite", -0.5f, 0.74f, -0.1f, 200);
                Put("NotebookPile", -0.68f, 0.74f, 0.05f, Jitter(8));
                break;
            case 2:
                Put("MugSage", 0.62f, 0.74f, 0.02f, 40);
                break;
            case 3:
                Put("Headset", 0.68f, 0.74f, 0.12f, 35);
                Put("MugWhite", -0.55f, 0.74f, -0.06f, 160);
                break;
            case 4:
                SmallPlant(0.7f, 0.74f, 0.22f);
                break;
            default:
                Put("MugSand", -0.52f, 0.74f, -0.04f, 120);
                break;
        }
        room = outer;
    }

    static void BossOffice(Transform root)
    {
        room = Group(root, "Boss Office");
        Rug(33.2f, 17f, 5.2f, 4.4f);
        Put("BossDesk", 33.2f, 0, 17.6f, 180);
        Put("BossChair", 33.2f, 0, 18.6f, 172);
        var monitor = Put("Monitor", 32.42f, 0.77f, 17.42f, 208);     // at the side, so that it does not hide a visitor
        monitor.name = "Boss Monitor";
        Load("ScreenCard", monitor.transform).transform.localPosition = new Vector3(0, 0.36f, -0.0095f);
        Put("Keyboard", 32.68f, 0.77f, 17.86f, 199);
        Put("Mouse", 32.34f, 0.77f, 17.94f, 192);
        Put("NotebookPile", 33.72f, 0.77f, 17.9f, 176);
        // One chair right in front of the boss, and a sofa at the side for whoever is waiting.
        Put("LoungeChair", 33.2f, 0, 15.75f, 180).name = "Front Chair";
        Put("Sofa", 36.35f, 0, 15.9f, 90).name = "Waiting Sofa";

        Rug(29.5f, 15f, 3.2f, 3.6f);
        Put("Sofa", 30.5f, 0, 15f, 90);
        Put("RoundTable", 29.15f, 0, 15f);
        SmallPlant(29.15f, 0.375f, 15.1f);
        var screen = Put("WallScreen", 27.13f, 1.85f, 15f, 270);
        screen.transform.localScale = Vector3.one * 1.5f;
        screen.name = "Boss Wall Screen";
        Load("WallScreenCard", screen.transform).transform.localPosition = new Vector3(0, 0, -0.0215f);
        Put("Sideboard", 27.35f, 0, 15f, 270);
        Put("DisplayWall", 27.33f, 0, 19.3f, 270);
        Put("VaseTall", 27.33f, 0.916f, 18.2f);
        Put("StoneBowl", 27.33f, 0.916f, 18.85f);
        Put("Sculpture", 27.33f, 0.916f, 19.6f);
        Put("VaseRound", 27.33f, 0.916f, 20.3f);
        Tree('d', 36.65f, 20.15f, 1.45f, 45);
        Tree('c', 36.7f, 12.75f, 1.4f, 130);
        Put("Bin", 34.95f, 0, 18.3f);
    }

    static void MeetingRoom(Transform root)
    {
        room = Group(root, "Meeting Room");
        Put("MeetingTable", 6f, 0, 4.5f);
        // Twelve places for the team, and the boss at the head of the table.
        for (var i = 0; i < 6; i++)
        {
            MeetingSeat(i * 2 + 1, 6f + (i - 2.5f) * 1.12f, 4.1f, 0);
            MeetingSeat(i * 2 + 2, 6f + (i - 2.5f) * 1.12f, 4.9f, 180);
        }
        Put("BossChair", 1.75f, 0, 4.5f, 90).name = "Head Chair";
        Put("StoneBowl", 6f, 0.75f, 4.5f);
        SmallPlant(3.9f, 0.75f, 4.5f);
        SmallPlant(8.1f, 0.75f, 4.5f);
        var screen = Put("WallScreen", 11.86f, 1.98f, 4.5f, 90);
        screen.transform.localScale = Vector3.one * 1.9f;
        screen.name = "Meeting Wall Screen";
        Load("WallScreenCard", screen.transform).transform.localPosition = new Vector3(0, 0, -0.0215f);
        Put("Sideboard", 11.67f, 0, 4.5f, 90);
        Tree('d', 0.85f, 0.85f, 1.4f, 225);
        Tree('c', 11.1f, 0.85f, 1.35f, 180);
    }

    static void MeetingSeat(int number, float x, float z, float yaw)
    {
        var outer = room;
        room = Group(room, "Meeting Seat " + number);
        room.SetLocalPositionAndRotation(new Vector3(x, 0, z), Quaternion.Euler(0, yaw, 0));
        GameObjectUtility.SetStaticEditorFlags(Put("OfficeChair", 0, 0, -0.68f, Jitter(4)), 0);
        var laptop = Put("Laptop", 0, 0.75f, -0.16f);
        GameObjectUtility.SetStaticEditorFlags(laptop, 0);
        var screen = Load("LaptopScreen", laptop.transform);
        screen.transform.SetLocalPositionAndRotation(new Vector3(0, 0.12f, 0.1328f), Quaternion.Euler(14, 0, 0));
        foreach (var (name, forward) in new[] { ("Keys", 0.025f), ("Pad", -0.065f) })
        {
            var part = new GameObject(name).transform;
            part.SetParent(laptop.transform, false);
            part.localPosition = new Vector3(0, 0.018f, forward);
        }
        room = outer;
    }

    static void SnackRoom(Transform root)
    {
        room = Group(root, "Snack Room");
        Put("KitchenCounter", 17.58f, 0, 4.5f, 90);
        Put("KitchenCupboards", 17.73f, 1.95f, 4.5f, 90);
        Put("Fridge", 17.5f, 0, 6.43f, 90);
        Put("SnackFridge", 17.59f, 0, 7.4f, 90);
        Put("Microwave", 17.62f, 0.92f, 3.35f, 90);
        Put("CoffeeMachine", 17.6f, 0.92f, 4.15f, 90);
        for (var i = 0; i < 4; i++)
        {
            Put(new[] { "MugWhite", "MugWhite", "MugSage", "MugSand" }[i], 17.55f, 0.92f, 4.45f + i * 0.11f, Dice.Next(360));
        }
        Put("Island", 14.9f, 0, 4.6f, 90);
        for (var i = 0; i < 4; i++)
        {
            Put("BarStool", 14.05f, 0, 3.55f + i * 0.7f, Jitter(20));
        }
        for (var i = 0; i < 3; i++)
        {
            Put("Pendant", 14.9f, Building.Height - 1.4f, 3.6f + i);
        }
        Put("SnackBowl", 14.9f, 0.93f, 5.2f, 30);
        SmallPlant(14.95f, 0.93f, 3.5f);
        CafeTable(13.5f, 1.5f, 20);
        CafeTable(15.9f, 1.5f, 75);
        Tree('d', 17.35f, 0.75f, 1.35f, 160);
    }

    static void CafeTable(float x, float z, float turn)
    {
        Put("CafeTable", x, 0, z);
        for (var i = 0; i < 3; i++)
        {
            var angle = turn + i * 120f;
            var offset = Quaternion.Euler(0, angle, 0) * new Vector3(0, 0, -0.66f);
            Put("CafeChair", x + offset.x, 0, z + offset.z, angle);
        }
    }

    static void Bathroom(Transform root)
    {
        room = Group(root, "Bathroom");
        for (var i = 0; i < 4; i++)
        {
            var x = 18.75f + i * Building.Module;
            Put("Toilet", x, 0, 0.468f, 180);
            Put("ToiletRoll", x + 0.62f, 0.7f, 0.95f, 90);
            Put("StallDoor", x - 0.416f, 0, Building.StallFront);
        }
        Put("SinkCounter", 23.61f, 0, 5.4f, 90);
        Put("BathroomMirror", 23.88f, 1.97f, 5.4f, 90);
        SmallPlant(23.65f, 0.86f, 3.35f);
        SmallPlant(23.65f, 0.86f, 7.45f);
        Put("TowelPanel", 23.89f, 1.3f, 8.2f, 90);
        Put("Bin", 23.6f, 0, 8.2f);
        Put("Bench", 18.36f, 0, 5.4f, 270);
        Put("TallMirror", 18.11f, 1.3f, 3.2f, 270);
        Tree('c', 23.35f, 2.45f, 1.2f, 120);
    }

    static void Storage(Transform root)
    {
        room = Group(root, "Storage and Printing");
        for (var i = 0; i < 5; i++)
        {
            Put("Cupboard", 24.36f, 0, 0.78f + i * Building.Module, 270);
        }
        Put("Sideboard", 26.68f, 0, 3.6f, 90);
        Put("Printer", 26.58f, 0, 5.8f, 90);
        Prop("korean_fire_extinguisher_01", 24.35f, 0, 8.5f, 90);
    }

    static void Reception(Transform root)
    {
        room = Group(root, "Reception");
        Put("ReceptionDesk", 30.2f, 0, 4.5f, 90);
        var chair = Put("OfficeChair", 29.51f, 0, 3.55f, 90);
        chair.name = "Reception Chair";
        GameObjectUtility.SetStaticEditorFlags(chair, 0);
        Put("Mouse", 29.94f, 0.745f, 3.2f, 90).name = "Reception Mouse";
        var monitor = Put("Monitor", 30.14f, 0.745f, 3.55f, 90);
        monitor.name = "Reception Monitor";
        Load("ScreenCard", monitor.transform).transform.localPosition = new Vector3(0, 0.36f, -0.0095f);
        Put("Keyboard", 29.93f, 0.745f, 3.55f, 90).name = "Reception Keyboard";
        SmallPlant(30.45f, 1.1f, 2.75f);
        var logo = Label("Agent Office", 27.105f, 2.35f, 4.5f, 270, 5.2f, new Color(0.16f, 0.16f, 0.17f));
        logo.name = "Logo";
        Wire.Set(logo.AddComponent<Caption>(), ("words", "Agent Office"));
        Rug(33.7f, 1.75f, 4.8f, 3.2f);
        Put("Sofa", 33.7f, 0, 0.8f, 180);
        Put("RoundTable", 33.7f, 0, 2.15f);
        Put("LoungeChair", 31.95f, 0, 2.1f, 264);
        Put("LoungeChair", 35.45f, 0, 2.1f, 96);
        Put("NotebookPile", 33.6f, 0.375f, 2.1f, 24);
        Put("TreeBench", 33.6f, 0, 7f);
        Greenery('d', new Vector3(33.6f, 0.55f, 7f), 1.65f);
        Tree('c', 36.75f, 0.8f, 1.4f, 130);
        Tree('d', 27.9f, 0.85f, 1.35f, 215);
        var frame = Put("ElevatorFrame", 37.45f, 0, 4.5f, 270);
        frame.name = "Elevator";
        foreach (var side in new[] { -1, 1 })
        {
            var door = Load("ElevatorDoor", frame.transform);
            door.name = side < 0 ? "Door Left" : "Door Right";
            door.transform.localPosition = new Vector3(side * 0.3f, 0, -0.1f);
            GameObjectUtility.SetStaticEditorFlags(door, 0);
        }
        Put("ExitSign", 37.46f, 2.78f, 4.5f, 90);
    }

    static void Corridor(Transform root)
    {
        room = Group(root, "Corridor");
        Hinge("Door Work Room A", "DoorGlass", 10.51f, Building.CorridorNorth, 0);
        Hinge("Door Work Room B", "DoorGlass", 15.57f, Building.CorridorNorth, 0);
        Hinge("Door Boss Office", "DoorGlass", 31.51f, Building.CorridorNorth, 0);
        Hinge("Door Meeting Room", "DoorGlass", 9.01f, Building.CorridorSouth, 0);
        Hinge("Door Bathroom", "DoorWood", 18.76f, Building.CorridorSouth, 0);
        Hinge("Door Storage", "DoorWood", 25.06f, Building.CorridorSouth, 0);
        Sign("Studio A", 10.1f, 11.985f, 0);
        Sign("Studio B", 16.95f, 11.985f, 0);
        Sign("Boss Office", 31.0f, 11.985f, 0);
        Sign("Meeting Room", 10.3f, 9.015f, 180);
        Sign("Restrooms", 20.15f, 9.08f, 180);
        Sign("Print & Storage", 24.55f, 9.08f, 180);
        Put("Bench", 22.35f, 0, 9.38f, 180);
        Tree('c', 0.8f, 9.75f, 1.3f, 220);
        foreach (var x in new[] { 18.5f, 24.85f })
        {
            Put("LightSwitch", x, 1.15f, 9.081f, 180);
        }
    }

    // Slim vents follow the windows; the rest sits on the 1.5 m module.
    static void Overhead(Transform root)
    {
        room = Group(root, "Ceiling Fittings");
        var y = Building.Height;
        for (var x = 1.5f; x < Building.Width; x += 3f)
        {
            Put("SlotVent", x, y, 20.4f);
            if (x < 18f || x > 27f)
            {
                Put("SlotVent", x, y, 0.6f);
            }
        }
        foreach (var x in new[] { 2.25f, 8.25f, 14.25f, 18.75f, 24.75f, 29.25f, 35.25f })
        {
            foreach (var z in new[] { 2.25f, 9.75f, 14.25f, 18.75f })
            {
                Put("Sprinkler", x, y, z);
                Put("SmokeDetector", x + 0.75f, y, z);
            }
        }
    }

    // A tree in a white planter, with a place beside it for whoever waters it.
    // The person looks along faceYaw.
    static void Tree(char kind, float x, float z, float scale, float faceYaw)
    {
        Put("PlanterLarge", x, 0, z);
        Greenery(kind, new Vector3(x, 0.47f, z), scale);
        var facing = Quaternion.Euler(0, faceYaw, 0);
        PlantSpots.Add(new Pose(new Vector3(x, 0, z) - facing * Vector3.forward * 0.85f, facing));
    }

    static void Greenery(char kind, Vector3 at, float scale) => Botanic("pachira_aquatica_01", new[] { "bark_" + kind, "leaves_" + kind }, at, scale);

    static void SmallPlant(float x, float y, float z)
    {
        Put("PlanterSmall", x, y, z);
        Botanic("calathea_orbifolia_01", new[] { Dice.Next(2) == 0 ? "d" : "e" }, new Vector3(x, y + 0.125f, z), 1.25f);
    }

    // Takes single plants out of a model that holds several, rooted at the given point.
    static void Botanic(string id, string[] parts, Vector3 at, float scale)
    {
        var model = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/ThirdParty/PolyHaven/Models/{id}/{id}.fbx");
        var holder = new GameObject(id).transform;
        holder.SetParent(room, false);
        holder.SetLocalPositionAndRotation(at, Quaternion.Euler(0, Dice.Next(360), 0));
        holder.localScale = Vector3.one * scale;
        var sources = parts.Select(part => model.GetComponentsInChildren<MeshRenderer>().First(r => r.name == $"{id}_{part}")).ToArray();
        var points = sources[0].GetComponent<MeshFilter>().sharedMesh.vertices.Select(v => sources[0].transform.TransformPoint(v)).ToArray();
        var low = points.Min(p => p.y);
        var foot = points.Where(p => p.y < low + 0.04f).Aggregate(Vector3.zero, (sum, p) => sum + p) / points.Count(p => p.y < low + 0.04f);
        foreach (var source in sources)
        {
            var copy = new GameObject(source.name, typeof(MeshFilter), typeof(MeshRenderer));
            copy.transform.SetParent(holder, false);
            copy.transform.SetLocalPositionAndRotation(source.transform.position - new Vector3(foot.x, low, foot.z), source.transform.rotation);
            copy.transform.localScale = source.transform.lossyScale;
            copy.GetComponent<MeshFilter>().sharedMesh = source.GetComponent<MeshFilter>().sharedMesh;
            var renderer = copy.GetComponent<MeshRenderer>();
            renderer.sharedMaterials = source.sharedMaterials;
            renderer.receiveGI = ReceiveGI.LightProbes;
            GameObjectUtility.SetStaticEditorFlags(copy, StaticEditorFlags.BatchingStatic | StaticEditorFlags.ReflectionProbeStatic);
        }
    }

    // Room names in slim lettering beside each door.
    static void Sign(string words, float x, float z, float yaw)
    {
        var label = Label("", x, 1.62f, z, yaw, 1.05f, new Color(0.17f, 0.17f, 0.18f));
        label.name = "Sign " + words;
        Wire.Set(label.AddComponent<Caption>(), ("words", words));
    }

    // The plan drawn on a whiteboard, with its words.
    static void Ink(float x, float y, float z, float yaw)
    {
        Put("WhiteboardInk", x, y, z, yaw);
        var words = new[] { ("Plan", -0.735f, 0.08f), ("Build", -0.2f, 0.08f), ("Test", -0.2f, -0.25f), ("Ship it!", 0.35f, -0.085f), ("Sprint 12", -0.66f, 0.41f) };
        foreach (var (word, across, up) in words)
        {
            var offset = Quaternion.Euler(0, yaw, 0) * new Vector3(across, up, -0.002f);
            var label = Label(word, x + offset.x, y + offset.y, z + offset.z, yaw, word == "Sprint 12" ? 1.1f : 0.8f, word == "Ship it!" ? new Color(0.05f, 0.4f, 0.2f) : new Color(0.08f, 0.17f, 0.45f));
            label.name = "Ink " + word;
        }
    }

    // Lettering fixed to a wall. Size is in tenths of a metre, as TextMeshPro counts it.
    static GameObject Label(string text, float x, float y, float z, float yaw, float size, Color color)
    {
        var label = new GameObject(text);
        if (text != "" && text != "Agent Office")
        {
            label.AddComponent<TMPro.TextMeshPro>();
            label.AddComponent<Handwriting>();
        }
        label.transform.SetParent(room, false);
        label.transform.SetLocalPositionAndRotation(new Vector3(x, y, z), Quaternion.Euler(0, yaw, 0));
        var words = label.TryGetComponent<TMPro.TextMeshPro>(out var found) ? found : label.AddComponent<TMPro.TextMeshPro>();
        words.text = text;
        words.fontSize = size;
        words.color = color;
        words.alignment = TMPro.TextAlignmentOptions.Center;
        words.textWrappingMode = TMPro.TextWrappingModes.NoWrap;
        words.rectTransform.sizeDelta = new Vector2(4f, 1f);
        label.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return label;
    }

    static void Rug(float x, float z, float width, float depth)
    {
        new Piece($"Rug{(int)(x * 10)}").Box(Mats.Wool, new Vector3(0, 0.006f, 0), new Vector3(width, 0.012f, depth), 0.004f).Save(true, false);
        Put($"Rug{(int)(x * 10)}", x, 0, z);
    }

    static void Hinge(string name, string prefab, float x, float z, float yaw)
    {
        var door = Put(prefab, x, 0, z, yaw);
        door.name = name;
        GameObjectUtility.SetStaticEditorFlags(door, 0);
    }

    static Transform Group(Transform root, string name)
    {
        var group = new GameObject(name).transform;
        group.SetParent(root, false);
        return group;
    }

    static float Jitter(float amount) => ((float)Dice.NextDouble() * 2f - 1f) * amount;

    static GameObject Load(string prefab, Transform parent)
    {
        return (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"{Piece.PrefabFolder}/{prefab}.prefab"), parent);
    }

    static GameObject Put(string prefab, float x, float y, float z, float yaw = 0)
    {
        var instance = Load(prefab, room);
        instance.transform.SetLocalPositionAndRotation(new Vector3(x, y, z), Quaternion.Euler(0, yaw, 0));
        return instance;
    }

    static GameObject Prop(string id, float x, float y, float z, float yaw, bool solid = true, float scale = 1f)
    {
        var model = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/ThirdParty/PolyHaven/Models/{id}/{id}.fbx");
        var holder = new GameObject(id);
        holder.transform.SetParent(room, false);
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(model, holder.transform);
        var renderers = instance.GetComponentsInChildren<MeshRenderer>();
        var bounds = renderers[0].bounds;
        foreach (var renderer in renderers)
        {
            bounds.Encapsulate(renderer.bounds);
            renderer.receiveGI = ReceiveGI.LightProbes;
            GameObjectUtility.SetStaticEditorFlags(renderer.gameObject, StaticEditorFlags.ContributeGI | StaticEditorFlags.BatchingStatic | StaticEditorFlags.ReflectionProbeStatic);
        }
        if (solid && bounds.size.y > 0.3f && y < 0.4f)
        {
            var box = holder.AddComponent<BoxCollider>();
            box.center = holder.transform.InverseTransformPoint(bounds.center);
            box.size = bounds.size;
        }
        holder.transform.SetLocalPositionAndRotation(new Vector3(x, y, z), Quaternion.Euler(0, yaw, 0));
        holder.transform.localScale = Vector3.one * scale;
        return holder;
    }
}
