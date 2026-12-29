using UnityEngine;

// The outside and the night: the city, the night and the rain, quiet loops under one object, faded by Ambience.
public static class AmbienceBuilder
{
    public static Ambience Build(Transform root)
    {
        var owner = new GameObject("Ambience").transform;
        owner.SetParent(root, false);
        var city = Loop(owner, "City");
        var night = Loop(owner, "Night");
        var rain = Loop(owner, "Rain");
        Tones(root);
        Notices(root);

        // The four outer walls of glass: the corner, the way across, and the way into the room.
        var weather = new GameObject("Weather");
        weather.transform.SetParent(root, false);
        const float w = Building.Width, d = Building.Depth;
        var panes = new[]
        {
            Pane(weather, "South", new Vector3(0, 0, 0), new Vector3(w, 0, 0), Vector3.forward),
            Pane(weather, "North", new Vector3(0, 0, d), new Vector3(w, 0, 0), Vector3.back),
            Pane(weather, "West", new Vector3(0, 0, 0), new Vector3(0, 0, d), Vector3.right),
            Pane(weather, "East", new Vector3(w, 0, 0), new Vector3(0, 0, d), Vector3.left)
        };
        Wire.Set(weather.AddComponent<Weather>(), ("rain", weather.AddComponent<Rain>()), ("panes", panes));
        return Wire.Set(owner.gameObject.AddComponent<Ambience>(), ("city", city), ("night", night), ("rain", rain));
    }

    // Jay's board with what goes on in the office, on the snack room's wall that looks east.
    static void Notices(Transform root)
    {
        const float wide = 2f, high = 1.24f;
        var piece = new Piece("OfficeNotices");
        piece.Box(Mats.Linen, new Vector3(0f, 0f, 0f), new Vector3(wide, high, 0.02f), 0f);
        foreach (var side in new[] { -1f, 1f })
        {
            piece.Box(Mats.Oak, new Vector3(side * (wide / 2f + 0.012f), 0f, -0.004f), new Vector3(0.024f, high + 0.048f, 0.036f), 0.002f);
            piece.Box(Mats.Oak, new Vector3(0f, side * (high / 2f + 0.012f), -0.004f), new Vector3(wide, 0.024f, 0.036f), 0.002f);
        }
        var board = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(piece.Save(true, false), root);
        board.name = "Notice Board";
        board.transform.SetPositionAndRotation(new Vector3(12.11f, 1.6f, 7.8f), Quaternion.Euler(0f, 270f, 0f));
        UnityEditor.GameObjectUtility.SetStaticEditorFlags(board, UnityEditor.StaticEditorFlags.ContributeGI | UnityEditor.StaticEditorFlags.ReflectionProbeStatic);
        var note = new Piece("OfficeNote").Box(Mats.Lit("Note Paper", Color.white, 0.08f, 0f), Vector3.zero, new Vector3(0.45f, 0.55f, 0.002f), 0f).Save(false, false);
        var pin = new Piece("OfficeNotePin").Add(Shapes.Ball(0.009f, 12), Mats.Brass, Vector3.zero).Save(false, false);
        var papers = new Renderer[8];
        var notes = new TMPro.TMP_Text[8];
        var random = new System.Random(3);
        for (var i = 0; i < 8; i++)
        {
            var paper = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(note, board.transform);
            paper.name = "Note " + (i + 1);
            UnityEditor.GameObjectUtility.SetStaticEditorFlags(paper, 0);      // it comes and goes, so it leaves no shadow in the baked light
            paper.transform.localPosition = new Vector3((i % 4 - 1.5f) * 0.485f, (i < 4 ? 0.5f : -0.5f) * 0.6f, -0.0125f);
            paper.transform.localRotation = Quaternion.Euler(0f, 0f, (float)random.NextDouble() * 4f - 2f);
            papers[i] = paper.GetComponent<Renderer>();
            papers[i].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            var head = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(pin, paper.transform);
            head.transform.localPosition = new Vector3(0f, 0.25f, -0.006f);
            UnityEditor.GameObjectUtility.SetStaticEditorFlags(head, 0);
            var words = new GameObject("Words").AddComponent<TMPro.TextMeshPro>();
            words.transform.SetParent(paper.transform, false);
            words.transform.localPosition = new Vector3(0f, -0.02f, -0.0025f);
            words.rectTransform.sizeDelta = new Vector2(0.4f, 0.46f);
            words.enableAutoSizing = true;
            words.fontSizeMin = 0.24f;
            words.fontSizeMax = 0.42f;
            words.alignment = TMPro.TextAlignmentOptions.TopLeft;
            words.textWrappingMode = TMPro.TextWrappingModes.Normal;
            words.overflowMode = TMPro.TextOverflowModes.Ellipsis;
            words.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            notes[i] = words;
        }
        Wire.Set(board.AddComponent<NoticeBoard>(), ("server", Object.FindFirstObjectByType<OfficeServer>()), ("papers", papers), ("notes", notes));
    }

    // x and z on the floor plan, and how loud: the clips are all saved at the same level.
    static void Tones(Transform root)
    {
        var tones = new GameObject("Room Tones");
        tones.transform.SetParent(root, false);
        var data = new UnityEditor.SerializedObject(tones.AddComponent<RoomTone>());
        var rooms = data.FindProperty("rooms");
        var list = new[]
        {
            ("Studio", new Rect(0f, 12f, 27f, 9f), 0.32f), ("Meeting", new Rect(0f, 0f, 12f, 9f), 0.1f),
            ("Snack", new Rect(12f, 0f, 6f, 9f), 0.4f), ("Corridor", new Rect(0f, 9f, 37.5f, 3f), 0.16f)
        };
        rooms.arraySize = list.Length;
        for (var i = 0; i < list.Length; i++)
        {
            var room = rooms.GetArrayElementAtIndex(i);
            room.FindPropertyRelative("name").stringValue = list[i].Item1;
            room.FindPropertyRelative("floor").rectValue = list[i].Item2;
            room.FindPropertyRelative("loud").floatValue = list[i].Item3;
            room.FindPropertyRelative("clip").objectReferenceValue = Sounds.Load("Tone" + list[i].Item1);
        }
        data.ApplyModifiedPropertiesWithoutUndo();
    }

    static WindowRain Pane(GameObject weather, string name, Vector3 corner, Vector3 across, Vector3 inside)
    {
        var pane = new GameObject("Rain " + name);
        pane.transform.SetParent(weather.transform, false);
        return Wire.Set(pane.AddComponent<WindowRain>(), ("corner", corner), ("across", across), ("inside", -inside));
    }

    static AudioSource Loop(Transform parent, string clip)
    {
        var child = new GameObject(clip).transform;
        child.SetParent(parent, false);
        var source = child.gameObject.AddComponent<AudioSource>();
        source.clip = Sounds.Load(clip);
        source.loop = true;
        source.spatialBlend = 0f;
        source.volume = 0f;
        return source;
    }
}
