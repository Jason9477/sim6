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
        new Choice("high five", "High five", 0.7f, 0.9f), new Choice("handshake", "Shake hands", 0.68f, 1.7f), new Choice("fist bump", "Fist bump", 0.72f, 1f),
        new Choice("pat", "Pat on the shoulder", 0.8f, 1.3f), new Choice("hug", "Hug", 0.42f, 2f), new Choice("praise", "Well done!", 1.3f, 1.6f),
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
        Choices[index].what == "follow" && who.FollowsBoss ? "That's all, thanks" : Gives(index, who) ? "Give them your coffee" : Choices[index].label;

    bool Gives(int index, Worker who) => Choices[index].what == "coffee" && boss.Sips > 0 && who.OnFeet;

    public void Do(Worker who, int index)
    {
        Show(false);
        var choice = Choices[index];
        if (Gives(index, who))
        {
            who.TakeCoffee();
        }
        else if (choice.what == "coffee")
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
        for (var time = 0f; who != null && time < 2.2f && (time < 0.25f || !who.FacesBoss || Flat(who.transform.position - transform.position) > boss.FacingDistance + 0.07f); time += Time.deltaTime)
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
        var middle = Vector3.Lerp(view.position, with.HeadPosition, 0.45f);      // the boss's shoulders are further back
        var height = with.IsSeated ? -0.12f : 0f;
        switch (now.what)
        {
            case "high five": return middle + Vector3.up * (Mathf.Lerp(-0.2f, 0.06f, Mathf.Clamp01(progress * 3f)) + height) + Side(ahead) * 0.12f;
            case "handshake": return middle + Vector3.up * (-0.5f + Mathf.Sin(progress * Mathf.PI * 7f) * 0.035f + height * 0.5f) + Side(ahead) * 0.06f;
            default: return middle + Vector3.up * (-0.32f + height) + Side(ahead) * 0.08f;
        }
    }

    static Vector3 Side(Vector3 ahead) => Vector3.Cross(Vector3.up, ahead);

    static Quaternion Palm(Vector3 fingers, Vector3 thumb) => Quaternion.LookRotation(fingers, thumb);

    // True while the boss's hands are taken.
    public bool PoseBoss(HandReach hands)
    {
        if (with == null || progress < 0f)
        {
            return false;
        }
        var at = Meeting(out var ahead);
        var side = Side(ahead);
        var up = Vector3.up;
        var front = view.position + ahead * 0.45f;
        switch (now.what)
        {
            case "high five":
            case "handshake":
            case "fist bump": Meet(hands, at, ahead, side); break;
            case "pat":
                var tap = 0.03f + Mathf.Abs(Mathf.Sin(progress * Mathf.PI * 3f)) * 0.06f;
                hands.Reach(true, with.Shoulder + up * tap, Palm(ahead - up * 0.15f, -side), weight);
                break;
            case "hug":
                hands.Reach(true, with.transform.position + up * 1.26f + ahead * 0.1f + side * 0.11f, Palm(-side, up), weight);
                hands.Reach(false, with.transform.position + up * 1.12f + ahead * 0.1f - side * 0.11f, Palm(side, up), weight);
                break;
            case "praise": hands.Reach(true, front + side * 0.14f - up * 0.2f, Palm(ahead - side * 0.8f, up), weight); break;
            case "scold":
                var wag = Mathf.Sin(progress * Mathf.PI * 8f);
                hands.Reach(true, front + side * (0.15f + wag * 0.03f) - up * 0.24f, Palm(up + ahead * 0.35f + side * (wag * 0.25f), -side), weight);
                break;
        }
        return true;
    }

    // The other person's side of it.
    public void PoseOther(HandReach hands, Worker who)
    {
        if (who != with || progress < 0f)
        {
            return;
        }
        var at = Meeting(out var ahead);
        var side = Side(ahead);
        if (now.what == "hug")
        {
            var back = new Vector3(transform.position.x, who.transform.position.y, transform.position.z) - ahead * 0.2f;
            hands.Reach(true, back + Vector3.up * 1.2f - side * 0.12f, Palm(side, Vector3.up), weight);
            hands.Reach(false, back + Vector3.up * 1.32f + side * 0.12f, Palm(-side, Vector3.up), weight);
        }
        else if (now.what == "high five" || now.what == "handshake" || now.what == "fist bump")
        {
            Meet(hands, at, -ahead, -side);
        }
    }

    // One right hand of the two, seen by its owner: their ahead, their right side.
    void Meet(HandReach hands, Vector3 at, Vector3 ahead, Vector3 side)
    {
        switch (now.what)
        {
            case "high five": hands.Reach(true, at - ahead * 0.005f, Palm(Vector3.up + ahead * 0.1f, -side), weight); break;
            case "handshake": hands.Reach(true, at, Palm(ahead - Vector3.up * 0.1f, Vector3.up), weight); break;
            case "fist bump": hands.Reach(true, at - ahead * 0.07f, Palm(ahead, -side), weight); break;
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
}
