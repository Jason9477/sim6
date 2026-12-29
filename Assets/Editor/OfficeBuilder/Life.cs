using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.Universal;

// Brings the laid-out office to life: seats, screens, doors, the elevator, break
// spots, the boss, and the link to agent-office.
public static class Life
{
    const int GlassLayer = 2;   // Ignore Raycast: you can see and point through glass.

    public static int PeopleLayer()
    {
        var tags = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var layers = tags.FindProperty("layers");
        for (var i = 6; i < 32; i++)
        {
            var layer = layers.GetArrayElementAtIndex(i);
            if (layer.stringValue == "People")
            {
                return i;
            }
            if (layer.stringValue == "")
            {
                layer.stringValue = "People";
                tags.ApplyModifiedPropertiesWithoutUndo();
                return i;
            }
        }
        throw new System.InvalidOperationException("Every layer is taken.");
    }

    public static void Build(Transform office)
    {
        var people = PeopleLayer();
        LayerMask peopleMask = 1 << people;
        LayerMask thingMask = ~(1 << people | 1 << Useful.LookLayer | 1 << 5);
        LayerMask wallMask = thingMask & ~(1 << GlassLayer);
        var systems = new GameObject("Systems").transform;
        systems.SetParent(office, false);

        foreach (var renderer in office.GetComponentsInChildren<MeshRenderer>())
        {
            if (renderer.name.StartsWith("Glass") && !renderer.name.EndsWith("Frame") || renderer.name.EndsWith(" Glass"))
            {
                renderer.gameObject.layer = GlassLayer;
            }
        }

        var seats = Seats(office);
        var ignore = new List<Transform>();
        foreach (var chair in office.GetComponentsInChildren<Transform>().Where(t => t.name == "OfficeChair" || t.name == "Reception Chair" || t.name == "BossChair" || t.name == "Head Chair"))
        {
            var shape = chair.gameObject.AddComponent<CapsuleCollider>();
            shape.center = new Vector3(0, 0.5f, 0);
            shape.radius = 0.24f;
            shape.height = 1f;
            chair.gameObject.layer = GlassLayer;
            ignore.Add(chair);
        }

        Useful.Doors(office, peopleMask, GlassLayer, ignore);
        Useful.Seats(office);
        Useful.Taps(office);
        Useful.LightSwitches(office);
        BlindsBuilder.Build(office);
        var cups = Useful.Cups(office, ignore);

        var elevator = Lift(office, peopleMask, ignore);
        var server = systems.gameObject.AddComponent<OfficeServer>();
        var feed = Wire.Set(systems.gameObject.AddComponent<AgentFeed>(), ("server", server));
        var post = Point(systems, "Secretary's Post", new Vector3(29.3f, 0, 4.9f), 90f);
        var secretary = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"{Staff.Folder}/Secretary.prefab"), office);
        secretary.transform.SetPositionAndRotation(post.position, post.rotation);
        var floor = Wire.Set(systems.gameObject.AddComponent<OfficeFloor>(), ("feed", feed), ("server", server), ("elevator", elevator), ("seats", seats),
            ("spots", Spots(office)), ("women", Staff.Load(true)), ("men", Staff.Load(false)),
            ("secretary", secretary.GetComponent<Worker>()), ("secretaryPost", post), ("receptionSeat", ReceptionSeat(office, systems)),
            ("waitingSeats", Useful.Waiting(office)), ("frontSeat", Useful.Front(office)), ("cafeSeats", Useful.Cafe(office)), ("guestSpot", Point(systems, "Guest Spot", new Vector3(31.1f, 0, 16.5f), 45f)),
            ("coffeeMachine", Useful.Coffee(office)), ("biscuits", Find(office, "Biscuit Box").GetComponent<SnackRound>()), ("bossCup", cups[0]), ("meetingTable", Find(office, "MeetingTable")), ("meetingScreen", Find(office, "Meeting Wall Screen")), ("hostSpot", HostSpot(office, systems)));
        var air = systems.gameObject.AddComponent<AudioSource>();
        air.clip = Sounds.Load("AirConditioning");
        air.loop = true;
        air.volume = 0.16f;

        foreach (var (name, width) in new[] { ("Boss Wall Screen", 1.905f), ("Boss Monitor", 0.606f), ("Reception Monitor", 0.606f) })
        {
            Board(Find(office, name), floor, width);
        }
        MeetingScreenBuilder.Build(Find(office, "Meeting Wall Screen"), floor);
        WallClockBuilder.Build(office);
        var computer = Find(office, "Boss Monitor").gameObject;
        var box = computer.AddComponent<BoxCollider>();
        box.center = new Vector3(0, 0.3f, -0.1f);
        box.size = new Vector3(0.75f, 0.6f, 0.6f);
        box.isTrigger = true;
        ignore.Add(computer.transform);
        var work = Wire.Set(computer.AddComponent<OfficeComputer>(), ("title", "Your Computer"));

        Wire.Set(systems.gameObject.AddComponent<OfficeNavigation>(), ("office", office), ("ignore", ignore.ToArray()));
        var boss = Boss(office, peopleMask, wallMask, thingMask);
        FridgeBuilder.Install(office, boss);
        FruitBuilder.Install(office);
        var eyes = boss.GetComponentInChildren<Camera>().transform;
        Useful.Print(office);
        Wire.Set(floor, ("printer", Find(office, "Printer").GetComponent<Printer>()));
        Useful.Paper(boss, server, floor, eyes, peopleMask, wallMask);
        var weapons = WeaponBuilder.Build(eyes, boss, floor, peopleMask, wallMask);
        var touch = Wire.Set(boss.gameObject.AddComponent<BossTouch>(), ("boss", boss), ("server", server), ("floor", floor), ("view", eyes),
            ("sound", boss.GetComponent<AudioSource>()), ("clap", Sounds.Load("Clap")));
        Wire.Set(boss.GetComponentInChildren<BossBody>(), ("touch", touch), ("weapons", weapons));
        Wire.Set(systems.gameObject.AddComponent<ScreenPictures>(), ("server", server), ("floor", floor), ("boss", boss), ("seats", seats));
        Hud.Build(office, boss, floor, server, work, touch, wallMask);
        var top = SitStandDeskBuilder.Build(office);
        DeskPhoneBuilder.Build(top, floor);
        DeskLampBuilder.Build(top);
    }

    // Beside the wall screen, facing the table.
    static Seat ReceptionSeat(Transform office, Transform systems)
    {
        var place = Point(systems, "Reception Seat", new Vector3(30.07f, 0, 3.55f), 90f);
        return Wire.Set(place.gameObject.AddComponent<Seat>(), ("label", "Reception"), ("chair", Find(office, "Reception Chair")), ("keyboard", Find(office, "Reception Keyboard")),
            ("mouse", Find(office, "Reception Mouse")), ("gaze", Find(office, "Reception Monitor").Find("ScreenCard")));
    }

    static Transform HostSpot(Transform office, Transform systems)
    {
        var screen = Find(office, "Meeting Wall Screen").position;
        var table = Find(office, "MeetingTable").position;
        var into = table - screen;
        into.y = 0f;
        into = Mathf.Abs(into.x) > Mathf.Abs(into.z) ? new Vector3(Mathf.Sign(into.x), 0f, 0f) : new Vector3(0f, 0f, Mathf.Sign(into.z));
        var side = Vector3.Cross(Vector3.up, into);
        var at = new Vector3(screen.x, 0f, screen.z) + into * 0.6f + side * 2.15f;       // beside the screen, not in front of it
        return Point(systems, "Host Spot", at, Quaternion.LookRotation(into - side * 0.45f).eulerAngles.y);
    }

    public static Transform Find(Transform office, string name) => office.GetComponentsInChildren<Transform>().First(t => t.name == name);

    static Seat[] Seats(Transform office)
    {
        var screenOn = Unlit("ScreenOn");
        var picture = Unlit("ScreenPicture");
        var side = Enumerable.Range(0, 4).Select(OfficeArt.SideScreen).ToArray();
        var seats = new List<Seat>();
        foreach (var room in new[] { "Work Room A", "Work Room B", "Meeting Room" })
        {
            foreach (Transform place in Find(office, room))
            {
                var isDesk = place.name.StartsWith("Desk ");
                if (!isDesk && !place.name.StartsWith("Meeting Seat"))
                {
                    continue;
                }
                var machine = place.Find(isDesk ? "Monitor Main" : "Laptop");
                var card = machine.GetComponentsInChildren<MeshRenderer>().First(r => r.name == "ScreenCard" || r.name == "LaptopScreen");
                var second = place.Find("Monitor Side");
                var other = second != null ? second.GetComponentsInChildren<MeshRenderer>().First(r => r.name == "ScreenCard") : null;
                var screen = Screen(card, other, isDesk ? 0.606f : 0.3f, isDesk ? 0.342f : 0.19f, screenOn, picture, side);

                var number = int.Parse(new string(place.name.Where(char.IsDigit).ToArray()));
                var label = isDesk ? $"Studio {place.name[5]}, Desk {number}" : $"Meeting Room, Seat {number}";
                TMP_Text nameplate = null;
                if (isDesk)
                {
                    var sign = place.Find("NameSign");
                    nameplate = Words(sign, "Name", new Vector3(0, 0.032f, -0.0185f), new Vector2(0.17f, 0.05f), 0.24f, new Color(0.12f, 0.13f, 0.14f), TextAlignmentOptions.Center);
                    nameplate.transform.localRotation = Quaternion.Euler(18f, 0, 0);
                }
                var keyboard = place.Find(isDesk ? "Keyboard" : "Laptop/Keys");
                seats.Add(Wire.Set(place.gameObject.AddComponent<Seat>(), ("label", label), ("code", isDesk ? $"{place.name[5]}{number}" : ""), ("isDesk", isDesk), ("chair", place.Find("OfficeChair")),
                    ("keyboard", keyboard), ("mouse", isDesk ? place.Find("Mouse") : place.Find("Laptop/Pad")), ("gaze", card.transform), ("screen", screen),
                    ("laptop", isDesk ? null : machine.gameObject), ("nameplate", nameplate)));
            }
        }
        // Fill both rooms evenly: A1, B1, A2, B2 and so on, then the meeting room.
        return seats.OrderBy(s => s.IsDesk ? 0 : 1).ThenBy(s => int.Parse(new string(s.name.Where(char.IsDigit).ToArray()))).ThenBy(s => s.name).ToArray();
    }

    static DeskScreen Screen(MeshRenderer card, MeshRenderer side, float width, float height, Material on, Material picture, Material[] sideArt)
    {
        var k = width / 0.606f;
        var photo = new GameObject("Picture", typeof(MeshFilter), typeof(MeshRenderer));
        photo.transform.SetParent(card.transform, false);
        photo.transform.localPosition = new Vector3(0, 0, -0.0006f);
        photo.GetComponent<MeshFilter>().sharedMesh = Sheet($"Picture{(int)(width * 1000)}", Mathf.Min(width, height * 1.6f), height);
        var photoRenderer = photo.GetComponent<MeshRenderer>();
        photoRenderer.sharedMaterial = picture;
        photoRenderer.enabled = false;
        photoRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        GameObjectUtility.SetStaticEditorFlags(card.gameObject, 0);

        var top = height / 2;
        var title = Words(card.transform, "Title", new Vector3(0, top - 0.018f * k, -0.001f), new Vector2(width - 0.03f * k, 0.026f * k), 0.15f * k, new Color(0.86f, 0.9f, 0.93f), TextAlignmentOptions.MidlineLeft);
        var body = Words(card.transform, "Body", new Vector3(0, -0.002f * k, -0.001f), new Vector2(width - 0.03f * k, height - 0.075f * k), 0.128f * k, new Color(0.82f, 0.84f, 0.86f), TextAlignmentOptions.TopLeft);
        var footer = Words(card.transform, "Footer", new Vector3(0, -top + 0.014f * k, -0.001f), new Vector2(width - 0.03f * k, 0.022f * k), 0.115f * k, new Color(0.55f, 0.72f, 0.66f), TextAlignmentOptions.MidlineLeft);
        return Wire.Set(card.gameObject.AddComponent<DeskScreen>(), ("panel", card), ("sidePanel", side), ("picture", photoRenderer),
            ("title", title), ("body", body), ("footer", footer), ("off", Mats.ScreenOff), ("on", on), ("sideArt", side != null ? sideArt : new Material[0]));
    }

    static void Board(Transform screen, OfficeFloor floor, float width)
    {
        var card = screen.GetComponentsInChildren<MeshRenderer>().First(r => r.name.EndsWith("Card"));
        GameObjectUtility.SetStaticEditorFlags(card.gameObject, 0);
        card.sharedMaterial = Mats.Glow("ScreenPage", ScreenLook.Page, 1f);
        var k = width / 1.905f;
        var title = Words(card.transform, "Title", new Vector3(0, 0.44f * k, -0.002f), new Vector2(1.78f * k, 0.13f * k), 1f * k, ScreenLook.Ink, TextAlignmentOptions.MidlineLeft);
        var list = Words(card.transform, "List", new Vector3(0, -0.07f * k, -0.002f), new Vector2(1.78f * k, 0.84f * k), 0.9f * k, ScreenLook.Ink, TextAlignmentOptions.TopLeft);
        var times = Words(card.transform, "States", new Vector3(0, -0.07f * k, -0.002f), new Vector2(1.78f * k, 0.84f * k), 0.9f * k, ScreenLook.Soft, TextAlignmentOptions.TopRight);
        list.lineSpacing = 22f;
        times.lineSpacing = 22f;
        Wire.Set(card.gameObject.AddComponent<Dashboard>(), ("floor", floor), ("title", title), ("list", list), ("times", times));
    }

    // World-space lettering: size is in tenths of a metre.
    public static TMP_Text Words(Transform parent, string name, Vector3 at, Vector2 area, float size, Color color, TextAlignmentOptions align)
    {
        var item = new GameObject(name);
        item.transform.SetParent(parent, false);
        item.transform.localPosition = at;
        var text = item.AddComponent<TextMeshPro>();
        text.rectTransform.sizeDelta = area;
        text.fontSize = size;
        text.color = color;
        text.alignment = align;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.overflowMode = TextOverflowModes.Truncate;
        text.text = "";
        item.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return text;
    }

    static Mesh Sheet(string name, float width, float height)
    {
        var path = $"{Piece.MeshFolder}/{name}.asset";
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (mesh == null)
        {
            mesh = Shapes.Card(width, height);
            AssetDatabase.CreateAsset(mesh, path);
        }
        return mesh;
    }

    static Material Unlit(string name)
    {
        var path = $"Assets/Office/Materials/{name}.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            AssetDatabase.CreateAsset(material, path);
        }
        return material;
    }

    static Elevator Lift(Transform office, LayerMask people, List<Transform> ignore)
    {
        var frame = Find(office, "Elevator");
        var left = frame.Find("Door Left");
        var right = frame.Find("Door Right");
        ignore.Add(left);
        ignore.Add(right);
        var inside = Point(frame, "Inside", new Vector3(38.55f, 0, 4.5f), 270);
        var outside = Point(frame, "Outside", new Vector3(36.4f, 0, 4.5f), 90);
        return Wire.Set(frame.gameObject.AddComponent<Elevator>(), ("title", "Elevator"), ("leftDoor", left), ("rightDoor", right), ("inside", inside), ("outside", outside),
            ("people", people), ("bell", Sound(frame.gameObject, "ElevatorBell", 0.5f, 22f)));
    }

    public static Transform Point(Transform parent, string name, Vector3 at, float yaw)
    {
        var point = new GameObject(name).transform;
        point.SetParent(parent, true);
        point.SetPositionAndRotation(at, Quaternion.Euler(0, yaw, 0));
        return point;
    }

    static Spot[] Spots(Transform office)
    {
        var parent = new GameObject("Break Spots").transform;
        parent.SetParent(office, false);
        var places = new List<(string activity, string pose, float x, float z, float yaw)>
        {
            ("coffee", "Drink", 16.3f, 2.7f, 300f), ("coffee", "Drink", 16.1f, 6.9f, 205f), ("coffee", "Drink", 13.2f, 6.1f, 120f), ("coffee", "Drink", 13f, 2.9f, 60f),
            ("window", "Stand", 3f, 20.4f, 355f), ("window", "Stand", 5.6f, 20.4f, 8f), ("window", "Stand", 0.65f, 17.7f, 268f),
            ("window", "Stand", 21.6f, 20.4f, 352f), ("window", "Stand", 24f, 20.4f, 5f), ("window", "Stand", 14.7f, 0.65f, 185f)
        };
        places.AddRange(Rooms.PlantSpots.Where(p => p.position.x < 27f).Select(p => ("plants", "Stand", p.position.x, p.position.z, p.rotation.eulerAngles.y)));
        return places.Select(s => Wire.Set(Point(parent, $"{s.activity} {s.x:0} {s.z:0}", new Vector3(s.x, 0, s.z), s.yaw).gameObject.AddComponent<Spot>(),
            ("activity", s.activity), ("pose", s.pose))).ToArray();
    }

    static BossController Boss(Transform office, LayerMask people, LayerMask walls, LayerMask things)
    {
        var boss = new GameObject("Boss");
        boss.transform.SetParent(office, false);
        boss.transform.SetPositionAndRotation(new Vector3(35f, 0.02f, 19.3f), Quaternion.Euler(0, 222f, 0));
        boss.layer = PeopleLayer();
        var body = boss.AddComponent<CharacterController>();
        body.height = 1.75f;
        body.radius = 0.25f;
        body.center = new Vector3(0, 0.89f, 0);
        body.stepOffset = 0.2f;
        body.skinWidth = 0.02f;

        var eye = new GameObject("Head", typeof(Camera), typeof(AudioListener));
        eye.tag = "MainCamera";
        eye.transform.SetParent(boss.transform, false);
        eye.transform.localPosition = new Vector3(0, 1.66f, 0);
        var view = eye.GetComponent<Camera>();
        view.fieldOfView = 60f;
        view.nearClipPlane = 0.04f;
        view.farClipPlane = 600f;
        var data = view.GetUniversalAdditionalCameraData();
        data.renderPostProcessing = true;
        data.volumeLayerMask = 1 | 1 << Useful.LookLayer;
        data.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        data.antialiasingQuality = AntialiasingQuality.High;

        var steps = boss.AddComponent<AudioSource>();
        steps.playOnAwake = false;
        steps.volume = 0.35f;
        var space = boss.AddComponent<NavMeshObstacle>();   // employees walk around the boss
        space.shape = NavMeshObstacleShape.Capsule;
        space.center = new Vector3(0, 0.88f, 0);
        space.radius = 0.28f;
        space.height = 1.75f;
        space.carving = false;

        // The boss is on the People layer so doors notice them. The F ray leaves that layer out for things.
        var control = Wire.Set(boss.AddComponent<BossController>(), ("head", eye.transform), ("people", people), ("blocks", walls), ("things", things), ("steps", steps),
            ("sipSound", Sounds.Load("Sip")), ("jumpSound", Sounds.Load("Jump")), ("landSound", Sounds.Load("Land")), ("stepSounds", new[] { Sounds.Load("Step1"), Sounds.Load("Step2"), Sounds.Load("Step3"), Sounds.Load("Step4") }));
        var figure = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"{Staff.Folder}/BossBody.prefab"), boss.transform);
        figure.transform.localPosition = new Vector3(0, 0, -0.17f);
        Wire.Set(figure.GetComponent<BossBody>(), ("boss", control), ("view", eye.transform));
        return control;
    }

    public static AudioSource Sound(GameObject owner, string clip, float volume, float reach)
    {
        var source = owner.AddComponent<AudioSource>();
        source.clip = Sounds.Load(clip);
        source.playOnAwake = false;
        source.spatialBlend = 1f;
        source.volume = volume;
        source.minDistance = 1f;
        source.maxDistance = reach;
        source.rolloffMode = AudioRolloffMode.Linear;
        return source;
    }
}
