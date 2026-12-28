using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// What the boss does with somebody besides talking: a high five, a handshake, a hug, praise,
// a telling-off, a coffee, or having them come along. E opens the list, a number picks.
public class BossTouch : MonoBehaviour
{
    public readonly struct Choice
    {
        public readonly string what;
        public readonly string label;
        public readonly float distance;     // how close the two stand
        public readonly float seconds;

        public Choice(string what, string label, float distance, float seconds)
        {
            this.what = what;
            this.label = label;
            this.distance = distance;
            this.seconds = seconds;
        }
    }

    public static readonly Choice[] Choices =
    {
        new Choice("high five", "High five", 0.95f, 0.9f), new Choice("handshake", "Shake hands", 0.95f, 1.7f), new Choice("fist bump", "Fist bump", 0.95f, 1f),
        new Choice("pat", "Pat on the shoulder", 0.8f, 1.3f), new Choice("hug", "Hug", 0.5f, 2f), new Choice("praise", "Well done!", 1.3f, 1.6f),
        new Choice("scold", "Tell them off", 1.15f, 1.9f), new Choice("coffee", "Let's get a coffee", 0f, 0f), new Choice("follow", "Come with me", 0f, 0f)
    };

    [SerializeField] BossController boss;
    [SerializeField] OfficeServer server;
    [SerializeField] OfficeFloor floor;
    [SerializeField] Transform view;
    [SerializeField] AudioSource sound;
    [SerializeField] AudioClip clap;
    [SerializeField] float within = 2.4f;

    InputActionMap keys;
    InputAction open;
    InputAction[] numbers;
    Choice now;
    Worker with;
    float progress = -1f;       // 0 to 1 while the hands move
    float weight;

    public bool Open { get; private set; }
    public Worker Near => with == null && !boss.Busy && boss.Sitting == null && boss.LookingAt != null && !boss.LookingAt.IsDown
        && Flat(boss.LookingAt.transform.position - transform.position) < within ? boss.LookingAt : null;

    static float Flat(Vector3 way) => new Vector2(way.x, way.z).magnitude;

    void Awake()
    {
        keys = new InputActionMap("With somebody");
        open = keys.AddAction("Open", InputActionType.Button, "<Keyboard>/e");
        numbers = new InputAction[Choices.Length];
        for (var i = 0; i < numbers.Length; i++)
        {
            numbers[i] = keys.AddAction($"Choice {i + 1}", InputActionType.Button, $"<Keyboard>/{i + 1}");
        }
    }

    void OnEnable() => keys.Enable();
    void OnDisable() => keys.Disable();
    void OnDestroy() => keys.Dispose();

    void Update()
    {
        var near = Near;
        if (Open && near == null)
        {
            Show(false);
        }
        if (near != null && open.WasPressedThisFrame())
        {
            Show(!Open);
        }
        for (var i = 0; Open && i < numbers.Length; i++)
        {
            if (numbers[i].WasPressedThisFrame())
            {
                Do(near, i);
            }
        }
    }

    void Show(bool on)
    {
        Open = on;
        boss.Choosing = on;
    }

    public string Label(int index, Worker who) =>
        Choices[index].what == "follow" && who.FollowsBoss ? "That's all, thanks" : Choices[index].label;

    public void Do(Worker who, int index)
    {
        Show(false);
        var choice = Choices[index];
        if (choice.what == "coffee")
        {
            _ = server.GoForCoffee(who.Info.id);
        }
        else if (choice.what == "follow")
        {
            _ = who.FollowsBoss ? server.SendBack(who.Info.id) : server.Follow(who.Info.id);
        }
        else
        {
            StartCoroutine(Together(who, choice));
        }
    }

    // Both turn to each other and step closer, then the hands meet.
    IEnumerator Together(Worker who, Choice choice)
    {
        with = who;
        now = choice;
        boss.GiveMug();
        boss.Facing = who;
        boss.FacingDistance = choice.distance + (who.IsSeated ? 0.25f : 0.05f);
        who.Touch(this, choice.distance);
        floor.Met(who);
        for (var time = 0f; who != null && time < 2.2f && (time < 0.25f || !who.FacesBoss || Flat(who.transform.position - transform.position) > boss.FacingDistance + 0.18f); time += Time.deltaTime)
        {
            yield return null;
        }
        if (who != null && !who.IsDown)
        {
            server.Touch(who.Info.id, choice.what);
            var heard = false;
            for (var time = 0f; who != null && time < choice.seconds; time += Time.deltaTime)
            {
                progress = time / choice.seconds;
                weight = Mathf.SmoothStep(0f, 1f, Mathf.Min(progress * 4f, (1f - progress) * 3.5f));
                if (!heard && progress > 0.38f && (choice.what == "high five" || choice.what == "fist bump" || choice.what == "pat"))
                {
                    heard = true;
                    sound.pitch = choice.what == "high five" ? 1f : 0.7f;
                    sound.PlayOneShot(clap, choice.what == "high five" ? 0.8f : 0.35f);
                }
                yield return null;
            }
        }
        progress = -1f;
        weight = 0f;
        boss.Facing = null;
        if (who != null)
        {
            who.Touch(null, 0f);
        }
        with = null;
    }

    // Where the two hands meet, between the boss and the other person.
    Vector3 Meeting(out Vector3 ahead)
    {
        ahead = with.transform.position - transform.position;
        ahead.y = 0f;
        ahead.Normalize();
        var middle = Vector3.Lerp(view.position, with.HeadPosition, 0.5f);
        var height = with.IsSeated ? -0.12f : 0f;
        switch (now.what)
        {
            case "high five": return middle + Vector3.up * (Mathf.Lerp(-0.2f, 0.06f, Mathf.Clamp01(progress * 3f)) + height) + Side(ahead) * 0.12f;
            case "handshake": return middle + Vector3.up * (-0.5f + Mathf.Sin(progress * Mathf.PI * 7f) * 0.035f + height * 0.5f) + Side(ahead) * 0.06f;
            default: return middle + Vector3.up * (-0.32f + height) + Side(ahead) * 0.08f;
        }
    }

    static Vector3 Side(Vector3 ahead) => Vector3.Cross(Vector3.up, ahead);

    // True while the boss's hands are taken.
    public bool PoseBoss(Animator animator)
    {
        if (with == null || progress < 0f)
        {
            return false;
        }
        var at = Meeting(out var ahead);
        var facing = Quaternion.LookRotation(ahead);
        var side = Side(ahead);
        switch (now.what)
        {
            case "high five": Hand(animator, AvatarIKGoal.RightHand, at - ahead * 0.07f - Vector3.up * 0.09f, facing * Quaternion.Euler(-80f, 0f, 0f)); break;
            case "handshake": Hand(animator, AvatarIKGoal.RightHand, at - ahead * 0.07f, facing * Quaternion.Euler(0f, 0f, -90f)); break;
            case "fist bump": Hand(animator, AvatarIKGoal.RightHand, at - ahead * 0.11f, facing); break;
            case "pat": Hand(animator, AvatarIKGoal.RightHand, with.Shoulder + Vector3.up * (0.09f + Mathf.Abs(Mathf.Sin(progress * Mathf.PI * 3f)) * 0.05f) - ahead * 0.06f, facing * Quaternion.Euler(10f, -10f, 0f)); break;
            case "hug":
                Hand(animator, AvatarIKGoal.RightHand, with.transform.position + Vector3.up * 1.26f + ahead * 0.13f + side * 0.13f, facing * Quaternion.Euler(0f, -80f, 0f));
                Hand(animator, AvatarIKGoal.LeftHand, with.transform.position + Vector3.up * 1.12f + ahead * 0.13f - side * 0.13f, facing * Quaternion.Euler(0f, 80f, 0f));
                break;
            case "praise": Hand(animator, AvatarIKGoal.RightHand, view.position + ahead * 0.42f + side * 0.15f + Vector3.down * 0.2f, facing * Quaternion.Euler(0f, -25f, -90f)); break;
            case "scold":
                var wag = Mathf.Sin(progress * Mathf.PI * 8f);
                Hand(animator, AvatarIKGoal.RightHand, view.position + ahead * 0.42f + side * (0.14f + wag * 0.03f) + Vector3.down * 0.22f, facing * Quaternion.Euler(-65f, wag * 14f, 0f));
                break;
        }
        return true;
    }

    // The other person's side of it.
    public void PoseOther(Animator animator, Worker who)
    {
        if (who != with || progress < 0f)
        {
            return;
        }
        var at = Meeting(out var ahead);
        var facing = Quaternion.LookRotation(-ahead);
        var side = Side(ahead);
        switch (now.what)
        {
            case "high five": Hand(animator, AvatarIKGoal.RightHand, at + ahead * 0.07f - Vector3.up * 0.09f, facing * Quaternion.Euler(-80f, 0f, 0f)); break;
            case "handshake": Hand(animator, AvatarIKGoal.RightHand, at + ahead * 0.07f, facing * Quaternion.Euler(0f, 0f, -90f)); break;
            case "fist bump": Hand(animator, AvatarIKGoal.RightHand, at + ahead * 0.11f, facing); break;
            case "hug":
                var back = transform.position - ahead * 0.13f;
                Hand(animator, AvatarIKGoal.RightHand, back + Vector3.up * 1.2f - side * 0.14f, facing * Quaternion.Euler(0f, -80f, 0f));
                Hand(animator, AvatarIKGoal.LeftHand, back + Vector3.up * 1.3f + side * 0.14f, facing * Quaternion.Euler(0f, 80f, 0f));
                break;
        }
    }

    // How far a finger of the boss's right hand is bent: a fist, or a fist with one finger out.
    public float Curl(Transform finger)
    {
        if (with == null || progress < 0f)
        {
            return 0f;
        }
        switch (now.what)
        {
            case "fist bump":
            case "praise": return 1.7f * weight;
            case "scold": return finger.name.Contains("Finger1") ? 0f : 1.7f * weight;
            case "handshake": return 0.7f * weight;
            default: return 0f;
        }
    }

    void Hand(Animator animator, AvatarIKGoal hand, Vector3 position, Quaternion rotation)
    {
        animator.SetIKPositionWeight(hand, weight);
        animator.SetIKRotationWeight(hand, weight);
        animator.SetIKPosition(hand, position);
        animator.SetIKRotation(hand, rotation);
    }
}
