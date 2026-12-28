using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

// Gestures for one person: hands (IK), spine and head, on top of the running animation.
// Worker calls Hands at the end of OnAnimatorIK and Bones at the end of LateUpdate.
[RequireComponent(typeof(Animator))]
public class BodyLanguage : MonoBehaviour
{
    public static readonly Dictionary<string, float> Seconds = new Dictionary<string, float>
    {
        { "nod", 1.6f },
        { "shake head", 2f },
        { "laugh", 2.4f },
        { "point", 2f },
        { "sigh", 3f },
        { "facepalm", 2.8f },
        { "cross arms", 2.6f },
        { "clap", 2.2f },
        { "thumbs up", 1.8f },
        { "high five", 1.6f },
        { "hug", 3.2f },
        { "bow", 2.2f },
        { "hands up", 1.8f },
        { "look away", 2.4f },
    };

    // What words make someone gesture. The first pattern that matches wins.
    static readonly (Regex pattern, string gesture)[] Speech =
    {
        (new Regex(@"\b(haha|lol|hilarious|funny)\b", RegexOptions.IgnoreCase), "laugh"),
        (new Regex(@"\b(sorry|ugh|tired|exhausted)\b", RegexOptions.IgnoreCase), "sigh"),
        (new Regex(@"\b(argh|oops|forgot|mistake|broken)\b", RegexOptions.IgnoreCase), "facepalm"),
        (new Regex(@"\b(no way|never|refuse)\b", RegexOptions.IgnoreCase), "cross arms"),
        (new Regex(@"\b(no|not|nope|wrong|can't)\b", RegexOptions.IgnoreCase), "shake head"),
        (new Regex(@"\b(thanks|thank you|yes|sure|agreed|exactly|okay)\b", RegexOptions.IgnoreCase), "nod"),
        (new Regex(@"\b(great|nice|done|perfect|excellent|good job)\b", RegexOptions.IgnoreCase), "thumbs up"),
        (new Regex(@"\b(congrats|congratulations|yay|hooray)\b", RegexOptions.IgnoreCase), "clap"),
        (new Regex(@"\b(high five|nailed it|we did it)\b", RegexOptions.IgnoreCase), "high five"),
        (new Regex(@"\b(miss you|love you)\b", RegexOptions.IgnoreCase), "hug"),
        (new Regex(@"\b(this one|that one|over there|look at)\b", RegexOptions.IgnoreCase), "point"),
        (new Regex(@"\b(whatever|no idea|dunno|don't know|give up)\b", RegexOptions.IgnoreCase), "hands up"),
        (new Regex(@"\b(awkward|rather not|don't look)\b", RegexOptions.IgnoreCase), "look away"),
        (new Regex(@"\b(respect|bye)\b", RegexOptions.IgnoreCase), "bow"),
    };

    const float Ramp = 0.25f;           // share of a gesture spent easing in and out
    const float Shoulders = 0.36f;      // metres between the two upper arm bones of an average adult

    Animator animator;
    Transform spine;
    Transform chest;
    Transform neck;
    Transform head;
    Transform leftArm;
    Transform rightArm;
    bool cached;
    float scale = 1f;
    string gesture = "";
    float startedAt;
    float duration = 1f;
    float endsAt;
    float side = 1f;

    public bool Playing => Time.time < endsAt;

    // A point to look at while looking away or during a facepalm.
    public Vector3? LookAway
    {
        get
        {
            if (!Playing || head == null)
            {
                return null;
            }
            if (gesture == "look away")
            {
                return head.position + transform.right * side * 1.5f + transform.forward * 0.4f;
            }
            if (gesture == "facepalm")
            {
                return head.position + transform.forward * 1.2f - Vector3.up * 0.8f;
            }
            return null;
        }
    }

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void Play(string name)
    {
        if (!Seconds.TryGetValue(name, out var seconds))
        {
            return;
        }
        gesture = name;
        duration = seconds;
        startedAt = Time.time;
        endsAt = startedAt + seconds;
        side = Random.value < 0.5f ? -1f : 1f;
    }

    // Words said out loud set off a matching gesture, now and then.
    public void Speak(string words)
    {
        if (string.IsNullOrEmpty(words) || Playing || Random.value > 0.7f)
        {
            return;
        }
        foreach (var (pattern, name) in Speech)
        {
            if (pattern.IsMatch(words))
            {
                Play(name);
                return;
            }
        }
    }

    // 0 at rest, 1 in the middle of the gesture, easing in and out.
    float Envelope()
    {
        if (!Playing)
        {
            return 0f;
        }
        var phase = (Time.time - startedAt) / duration;
        return Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Mathf.Min(phase, 1f - phase) / Ramp));
    }

    // Blends each hand goal from where Worker put it to the gesture, and back.
    public void Hands(Animator animator)
    {
        var amount = Envelope();
        if (amount <= 0f)
        {
            return;
        }
        Cache(animator);
        var core = chest.position;
        var hands = Targets(core, scale, out var leftAt, out var rightAt);
        if ((hands & 1) != 0)
        {
            Hand(animator, AvatarIKGoal.LeftHand, AboveDesk(leftAt, core), -1f, amount);
        }
        if ((hands & 2) != 0)
        {
            Hand(animator, AvatarIKGoal.RightHand, AboveDesk(rightAt, core), 1f, amount);
        }
    }

    // Adds small rotations to spine, chest, neck and head, relative to this person.
    public void Bones()
    {
        var amount = Envelope();
        if (amount <= 0f)
        {
            return;
        }
        Cache(animator);
        var t = Time.time - startedAt;
        var phase = t / duration;
        var right = transform.right;
        var up = transform.up;
        switch (gesture)
        {
            case "nod":
                Turn(head, right, 8f * amount * Mathf.Abs(Mathf.Sin(phase * Mathf.PI * 2.5f)));
                break;
            case "shake head":
                Turn(head, up, 14f * amount * Mathf.Sin(phase * Mathf.PI * 4f));
                break;
            case "laugh":
                Turn(chest, right, (4f + 3f * Mathf.Sin(t * 18f)) * amount);
                Turn(head, right, 2f * amount * Mathf.Sin(t * 18f + 1f));
                break;
            case "sigh":
                Turn(spine, right, 4f * amount);
                Turn(chest, right, 6f * amount);
                Turn(head, right, 10f * amount);
                break;
            case "bow":
                Turn(spine, right, 9f * amount);
                Turn(chest, right, 7f * amount);
                Turn(neck, right, 4f * amount);
                break;
            case "point":
                Turn(chest, up, 8f * amount);
                break;
            case "hands up":
                Turn(chest, right, -4f * amount);
                break;
        }
        var away = LookAway;
        if (away.HasValue)
        {
            var aim = Quaternion.FromToRotation(head.forward, (away.Value - head.position).normalized);
            head.rotation = Quaternion.Slerp(Quaternion.identity, aim, 0.6f * amount) * head.rotation;
        }
    }

    void Cache(Animator a)
    {
        if (cached)
        {
            return;
        }
        cached = true;
        spine = a.GetBoneTransform(HumanBodyBones.Spine);
        chest = a.GetBoneTransform(HumanBodyBones.Chest) ?? spine;
        neck = a.GetBoneTransform(HumanBodyBones.Neck);
        head = a.GetBoneTransform(HumanBodyBones.Head);
        leftArm = a.GetBoneTransform(HumanBodyBones.LeftUpperArm);
        rightArm = a.GetBoneTransform(HumanBodyBones.RightUpperArm);
        scale = Mathf.Clamp(Vector3.Distance(leftArm.position, rightArm.position) / Shoulders, 0.7f, 1.4f);
    }

    // Where the hands go for the gesture now. Returns 1 for left, 2 for right, 3 for both.
    int Targets(Vector3 core, float s, out Vector3 leftAt, out Vector3 rightAt)
    {
        var r = transform.right * s;
        var f = transform.forward * s;
        var u = transform.up * s;
        var t = Time.time - startedAt;
        leftAt = rightAt = core;
        switch (gesture)
        {
            case "point":
                rightAt = core + r * 0.2f + u * 0.1f + f * 0.45f;
                return 2;
            case "facepalm":
                rightAt = head.position + f * 0.09f + r * 0.03f;
                return 2;
            case "cross arms":
                leftAt = core + r * 0.13f + f * 0.16f - u * 0.1f;
                rightAt = core - r * 0.13f + f * 0.16f - u * 0.1f;
                return 3;
            case "clap":
                var gap = 0.02f + 0.1f * (0.5f + 0.5f * Mathf.Cos(t * Mathf.PI * 4f));
                leftAt = core - r * gap + f * 0.3f - u * 0.05f;
                rightAt = core + r * gap + f * 0.3f - u * 0.05f;
                return 3;
            case "thumbs up":
                rightAt = core + r * 0.25f + u * 0.25f + f * 0.3f;
                return 2;
            case "high five":
                rightAt = core + r * 0.42f + u * 0.5f + f * 0.2f;
                return 2;
            case "hug":
                leftAt = core - r * 0.25f + f * 0.35f - u * 0.05f;
                rightAt = core + r * 0.25f + f * 0.35f - u * 0.05f;
                return 3;
            case "hands up":
                leftAt = core - r * 0.2f + u * 0.6f;
                rightAt = core + r * 0.2f + u * 0.6f;
                return 3;
            case "laugh":
                leftAt = core - r * 0.08f + f * 0.15f - u * 0.25f;
                rightAt = core + r * 0.08f + f * 0.15f - u * 0.25f;
                return 3;
            default:
                return 0;
        }
    }

    // Hands never go below the desk line, so they do not pass through the desk.
    Vector3 AboveDesk(Vector3 at, Vector3 core) => new Vector3(at.x, Mathf.Max(at.y, core.y - 0.18f * scale), at.z);

    void Hand(Animator a, AvatarIKGoal goal, Vector3 at, float side, float amount)
    {
        var weight = a.GetIKPositionWeight(goal);
        var turnWeight = a.GetIKRotationWeight(goal);
        var from = weight > 0.01f ? a.GetIKPosition(goal) : at;
        var turnFrom = turnWeight > 0.01f ? a.GetIKRotation(goal) : transform.rotation;
        var palm = transform.rotation * Quaternion.Euler(0f, 0f, 80f * side);
        a.SetIKPositionWeight(goal, Mathf.Lerp(weight, 1f, amount));
        a.SetIKPosition(goal, Vector3.Lerp(from, at, amount));
        a.SetIKRotationWeight(goal, Mathf.Lerp(turnWeight, 1f, amount));
        a.SetIKRotation(goal, Quaternion.Slerp(turnFrom, palm, amount));
    }

    static void Turn(Transform bone, Vector3 axis, float degrees)
    {
        if (bone != null)
        {
            bone.rotation = Quaternion.AngleAxis(degrees, axis) * bone.rotation;
        }
    }
}
