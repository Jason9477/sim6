using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.AI;

// Makes the secretary, the employees and the boss's own body: animations, name cards, a mug
// to carry, footsteps and typing sounds.
public static class Staff
{
    public const string Folder = "Assets/Office/People";
    // This one is the secretary and never plays an employee.
    const string SecretaryLook = "Female_Adult_12";
    const string BossLook = "Business_Male_04";
    const string Models = "Assets/ThirdParty/Rocketbox/People";
    const string Clips = "Assets/ThirdParty/Rocketbox/Animations";

    public static void Build(int peopleLayer)
    {
        Directory.CreateDirectory(Folder);
        var women = Animations("Women", "f_", 1.23f, 1.52f);
        var men = Animations("Men", "m_", 1.37f, 1.49f);
        foreach (var folder in AssetDatabase.GetSubFolders(Models))
        {
            var name = Path.GetFileName(folder);
            if (name != BossLook)
            {
                Person(name, name, name.Contains("Female") ? women : men, peopleLayer);
            }
        }
        // One more woman without another model: other clothes and hair color.
        Person("Female_Adult_03", "Female_Adult_03 Blue", women, peopleLayer);
        BossBody(men);
    }

    public static Worker[] Load(bool women)
    {
        return AssetDatabase.FindAssets("t:Prefab", new[] { Folder }).Select(AssetDatabase.GUIDToAssetPath)
            .Where(path => path.Contains("Female") == women && !path.Contains("Secretary") && !path.Contains("BossBody")).OrderBy(path => path)
            .Select(AssetDatabase.LoadAssetAtPath<Worker>).ToArray();
    }

    static AnimatorController Animations(string name, string prefix, float walk, float fast)
    {
        var path = $"{Folder}/{name}.controller";
        // An existing file is emptied, not replaced: everyone made earlier still refers to it.
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (controller == null)
        {
            controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        }
        foreach (var old in controller.layers[0].stateMachine.states)
        {
            controller.layers[0].stateMachine.RemoveState(old.state);
        }
        foreach (var old in AssetDatabase.LoadAllAssetsAtPath(path).OfType<BlendTree>().ToArray())
        {
            Object.DestroyImmediate(old, true);
        }
        var layers = controller.layers;
        layers[0].iKPass = true;
        controller.layers = layers;
        var machine = controller.layers[0].stateMachine;

        var move = controller.CreateBlendTreeInController("Move", out var tree);
        tree.blendParameter = "Speed";
        tree.useAutomaticThresholds = false;
        tree.AddChild(Clip(prefix + "idle_breathe_01"), 0f);
        tree.AddChild(Clip(prefix + "walk_neutral"), walk);
        tree.AddChild(Clip(prefix + "walk_fast_01"), fast + 0.15f);
        machine.defaultState = move;

        foreach (var (state, clip) in new[]
        {
            ("Stand", "idle_neutral_01"), ("Drink", "drink_idle"), ("Chat", "gestic_talk_neutral_01"),
            ("Rest", "sit_table_idle_neutral_01"), ("Type", "sit_table_breathe_01"), ("Read", "sit_table_idle_neutral_02"),
            ("Think", "sit_table_gestic_thoughtful"), ("Wait", "sit_table_idle_waiting_01"), ("Error", "sit_table_idle_scratch_head"),
            ("Shrug", "sit_table_gestic_shrug_01"), ("Wave", "wave_01"), ("Touch Face", "sit_table_idle_touch_face"), ("Look Around", "sit_table_idle_look_around")
        })
        {
            var added = machine.AddState(state);
            added.motion = Clip(prefix + clip);
            added.iKOnFeet = false;
        }
        return controller;
    }

    static AnimationClip Clip(string name)
    {
        return AssetDatabase.LoadAllAssetsAtPath($"{Clips}/{name}.max.fbx").OfType<AnimationClip>().First(c => c.name == name);
    }

    static void Person(string model, string name, AnimatorController animations, int peopleLayer)
    {
        var person = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"{Models}/{model}/{model}.fbx"));
        if (name != model)
        {
            var skin = person.GetComponentInChildren<SkinnedMeshRenderer>();
            skin.sharedMaterials = skin.sharedMaterials.Select(material => Imported.Recolored($"{Models}/{model}", material)).ToArray();
        }
        person.layer = peopleLayer;

        var animator = person.GetComponent<Animator>();
        animator.runtimeAnimatorController = animations;
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

        var shape = person.AddComponent<CapsuleCollider>();
        shape.center = new Vector3(0f, 0.88f, 0.03f);
        shape.radius = 0.24f;
        shape.height = 1.75f;
        var bones = person.GetComponentsInChildren<Transform>();
        Transform[] Sides(string part) => new[] { "L", "R" }.Select(side => bones.First(b => b.name == $"Bip01 {side}{part}")).ToArray();
        var face = Wire.Set(person.AddComponent<Face>(), ("jaw", bones.First(b => b.name == "Bip01 MJaw")), ("corners", Sides("MouthCorner")), ("cheeks", Sides("Cheek")),
            ("lips", Sides("MouthBottom")), ("eyelids", Sides("EyeBlinkTop")), ("friendly", name == SecretaryLook ? 0.65f : 0.35f));

        var walker = person.AddComponent<NavMeshAgent>();
        walker.radius = 0.24f;
        walker.height = 1.75f;
        walker.speed = 1.35f;
        walker.acceleration = 4f;
        walker.angularSpeed = 260f;
        walker.stoppingDistance = 0.05f;
        walker.autoBraking = true;
        walker.enabled = false;

        var body = person.AddComponent<Rigidbody>();
        body.isKinematic = true;

        var typing = Sound(person, "Typing", 0.35f, 6f);
        var steps = Sound(person, "Walking", 0.3f, 8f);
        var fingers = bones.Where(b => b.name.Contains(" Finger") && b.name.Length == "Bip01 L Finger1".Length && !b.name.EndsWith("Finger0")).ToArray();
        Wire.Set(person.AddComponent<Worker>(), ("typing", typing), ("steps", steps), ("fingers", fingers),
            ("face", face), ("badge", NameCard(person, name, bones)), ("mug", Mug(person)), ("gripFingers", Grip(bones)),
            ("seatedDrop", name.Contains("Female") ? 0.035f : 0.1f), ("typingLean", name.Contains("Female") ? -9f : 14f));

        if (name == SecretaryLook)
        {
            person.AddComponent<Receptionist>();
            name = "Secretary";
        }
        PrefabUtility.SaveAsPrefabAsset(person, $"{Folder}/{name}.prefab");
        Object.DestroyImmediate(person);
    }

    // What the boss sees of themselves. The head is left out of the view, but not out of the shadow.
    static void BossBody(AnimatorController animations)
    {
        var person = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"{Models}/{BossLook}/{BossLook}.fbx"));
        var animator = person.GetComponent<Animator>();
        animator.runtimeAnimatorController = animations;
        animator.applyRootMotion = false;
        animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
        var bones = person.GetComponentsInChildren<Transform>();
        var skin = person.GetComponentInChildren<SkinnedMeshRenderer>();
        skin.updateWhenOffscreen = true;
        var shadow = new GameObject("Shadow").AddComponent<SkinnedMeshRenderer>();
        shadow.transform.SetParent(skin.transform.parent, false);
        shadow.sharedMesh = skin.sharedMesh;
        shadow.bones = skin.bones;
        shadow.rootBone = skin.rootBone;
        shadow.sharedMaterials = skin.sharedMaterials;
        shadow.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
        skin.sharedMaterials = skin.sharedMaterials.Take(1).ToArray();
        skin.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        // Without a head the collar would be an open tube, so close it.
        var neck = bones.First(b => b.name == "Bip01 Neck");
        var cap = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        cap.name = "Collar";
        Object.DestroyImmediate(cap.GetComponent<Collider>());
        cap.transform.localScale = new Vector3(0.15f, 0.06f, 0.15f);
        cap.transform.SetPositionAndRotation(neck.position + new Vector3(0f, -0.005f, 0.005f), Quaternion.identity);
        cap.transform.SetParent(neck, true);
        var cloth = cap.GetComponent<MeshRenderer>();
        cloth.sharedMaterial = Mats.Charcoal;
        cloth.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        Wire.Set(person.AddComponent<BossBody>(), ("mug", Mug(person)), ("rightFingers", Grip(bones)), ("skull", bones.First(b => b.name == "Bip01 Head")));
        PrefabUtility.SaveAsPrefabAsset(person, $"{Folder}/BossBody.prefab");
        Object.DestroyImmediate(person);
    }

    static Transform Mug(GameObject person)
    {
        var mug = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"{Piece.PrefabFolder}/MugWhite.prefab"), person.transform);
        mug.name = "Mug";
        GameObjectUtility.SetStaticEditorFlags(mug, 0);
        mug.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        mug.SetActive(false);
        return mug.transform;
    }

    // The four fingers of the right hand, first and second joints.
    static Transform[] Grip(Transform[] bones)
    {
        return bones.Where(b => System.Text.RegularExpressions.Regex.IsMatch(b.name, "^Bip01 R Finger[1-4]1?$")).ToArray();
    }

    // A white card on a strap, laid over this person's own chest.
    static Badge NameCard(GameObject person, string name, Transform[] bones)
    {
        var skin = person.GetComponentInChildren<SkinnedMeshRenderer>();
        var shape = new Mesh();
        skin.BakeMesh(shape, true);
        var probe = new GameObject("Probe").AddComponent<MeshCollider>();
        probe.transform.SetPositionAndRotation(skin.transform.position, skin.transform.rotation);
        probe.transform.localScale = skin.transform.lossyScale;
        probe.sharedMesh = shape;
        Physics.SyncTransforms();

        var neck = bones.First(b => b.name == "Bip01 Neck").position;
        const int parts = 26;
        var top = neck.y - 0.012f;
        var bottom = neck.y - 0.27f;
        var strap = new Vector3[2, parts + 1];
        var front = 0f;
        for (var side = 0; side < 2; side++)
        {
            var ahead = float.MinValue;
            for (var i = 0; i <= parts; i++)
            {
                var t = i / (float)parts;
                var x = (side * 2 - 1) * Mathf.Lerp(0.072f, 0.008f, Mathf.Pow(t, 0.8f));
                var y = Mathf.Lerp(top, bottom, t);
                // It lies on the clothes, and hangs straight down from wherever they stand out most.
                if (probe.Raycast(new Ray(new Vector3(x, y, 1f), Vector3.back), out var hit, 2f))
                {
                    ahead = Mathf.Max(ahead, hit.point.z + 0.0055f);
                }
                strap[side, i] = new Vector3(x, y, ahead);
            }
            // Ease over the edges of the clothes, always staying in front of them.
            for (var pass = 0; pass < 6; pass++)
            {
                for (var i = 1; i < parts; i++)
                {
                    strap[side, i].z = Mathf.Max(strap[side, i].z, (strap[side, i - 1].z + strap[side, i + 1].z) / 2f);
                }
            }
            front = Mathf.Max(front, ahead);
        }
        for (var y = bottom; y > bottom - 0.12f; y -= 0.02f)
        {
            if (probe.Raycast(new Ray(new Vector3(0, y, 1f), Vector3.back), out var hit, 2f))
            {
                front = Mathf.Max(front, hit.point.z + 0.005f);
            }
        }
        Object.DestroyImmediate(probe.gameObject);
        Object.DestroyImmediate(shape);

        var center = new Vector3(0, bottom - 0.062f, front);
        var card = new Piece("NameCard " + name);
        for (var side = 0; side < 2; side++)
        {
            strap[side, parts].z = front;
            for (var i = 0; i < parts; i++)
            {
                var from = strap[side, i] - center;
                var to = strap[side, i + 1] - center;
                card.Box(Mats.Strap, (from + to) / 2f, new Vector3(0.011f, Vector3.Distance(from, to) + 0.002f, 0.0012f), 0f, Quaternion.LookRotation(Vector3.Cross(to - from, Vector3.right), from - to).eulerAngles);
            }
        }
        card.Box(Mats.Chrome, new Vector3(0, 0.057f, 0), new Vector3(0.014f, 0.014f, 0.003f), 0.001f);
        card.Box(Mats.White, Vector3.zero, new Vector3(0.072f, 0.1f, 0.0022f), 0.001f);
        card.Box(Mats.Charcoal, new Vector3(0, 0.0385f, 0.0003f), new Vector3(0.0725f, 0.0235f, 0.0022f), 0.0005f);
        card.Save(false, false);

        var item = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"{Piece.PrefabFolder}/NameCard {name}.prefab"));
        item.name = "Name Card";
        GameObjectUtility.SetStaticEditorFlags(item, 0);
        item.transform.position = center;
        item.transform.SetParent(bones.First(b => b.name == "Bip01 Spine2"), true);
        var company = Life.Words(item.transform, "Company", new Vector3(0, 0.0385f, 0.0018f), new Vector2(0.066f, 0.02f), 0.085f, Color.white, TMPro.TextAlignmentOptions.Center);
        company.text = "Agent Office";
        var who = Life.Words(item.transform, "Name", new Vector3(0, 0.001f, 0.0016f), new Vector2(0.07f, 0.06f), 0.27f, new Color(0.1f, 0.11f, 0.12f), TMPro.TextAlignmentOptions.Center);
        var team = Life.Words(item.transform, "Team", new Vector3(0, -0.032f, 0.0016f), new Vector2(0.068f, 0.024f), 0.095f, new Color(0.16f, 0.18f, 0.2f), TMPro.TextAlignmentOptions.Center);
        team.enableAutoSizing = true;
        team.fontSizeMin = 0.04f;
        team.fontSizeMax = 0.1f;
        foreach (var words in new[] { company, who, team })
        {
            words.transform.localRotation = Quaternion.Euler(0, 180, 0);    // read from the front
        }
        return Wire.Set(item.AddComponent<Badge>(), ("person", who), ("team", team));
    }

    static AudioSource Sound(GameObject owner, string clip, float volume, float reach)
    {
        var source = owner.AddComponent<AudioSource>();
        source.clip = Sounds.Load(clip);
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 1f;
        source.volume = volume;
        source.minDistance = 0.8f;
        source.maxDistance = reach;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.dopplerLevel = 0f;
        return source;
    }
}
