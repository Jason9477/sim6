using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

// One employee, standing in for one subagent. Comes in by elevator, sits down, acts
// out what the subagent is doing, runs errands, visits coworkers, and goes home when
// dismissed. Whatever they are doing, they stop and face the boss for a conversation.
[RequireComponent(typeof(Animator), typeof(NavMeshAgent), typeof(BodyLanguage))]
public class Worker : MonoBehaviour, ISpeaker
{
    [Header("Sitting")]
    [SerializeField] float seatedDrop = 0.1f;
    [SerializeField] float seatedBack = 0.02f;
    [SerializeField] float typingLean = 8f;
    [SerializeField] float ankleHeight = 0.1f;

    [Header("Hands on the keyboard")]
    [SerializeField] Vector3 leftHand = new Vector3(-0.1f, 0.065f, -0.13f);
    [SerializeField] Vector3 rightHand = new Vector3(0.1f, 0.065f, -0.13f);
    [SerializeField] Vector3 leftWrist = new Vector3(8f, 12f, 0f);
    [SerializeField] Vector3 rightWrist = new Vector3(8f, -12f, 0f);
    [SerializeField] Vector3 mouseHand = new Vector3(0f, 0.055f, -0.11f);

    [Header("Parts")]
    [SerializeField] AudioSource typing;
    [SerializeField] AudioSource steps;
    [SerializeField] Transform[] fingers;
    [SerializeField] Face face;
    [SerializeField] Badge badge;

    [Header("Carrying a mug, from the middle of the feet")]
    [SerializeField] Transform mug;
    [SerializeField] Transform[] gripFingers;
    [SerializeField] float gripCurl = 42f;
    [SerializeField] Vector3 mugInHand = new Vector3(-0.09f, 0.045f, 0.02f);     // from the hand bone, while drinking
    [SerializeField] Vector3 mugAt = new Vector3(0.17f, 1.06f, 0.33f);
    [SerializeField] Vector3 gripAt = new Vector3(0.055f, 0.045f, -0.05f);
    [SerializeField] Vector3 gripTurn = new Vector3(0f, -25f, -80f);
    [SerializeField] Vector3 mugSeated = new Vector3(0.17f, 0.88f, 0.34f);      // on a chair, between sips
    [SerializeField] Vector3 mugAtMouth = new Vector3(0.02f, 0.03f, 0.17f);     // from the head bone

    static readonly int Speed = Animator.StringToHash("Speed");

    Animator animator;
    BodyLanguage body;
    NavMeshAgent walker;
    Seat seat;          // where they sit now
    Seat home;          // their own place. The secretary has none, and stands at her post.
    Transform post;
    Seat meeting;       // their chair at the meeting table while one is on
    Elevator elevator;
    OfficeFloor floor;
    Worker friend;
    float friendUntil;
    string nextLine;
    float lineSince;
    float lineUntil;
    string pose = "";
    string line = "";
    float seated;
    float hands;
    float mouse;
    float lean;
    float head;
    float greetUntil;
    Vector3 glance;
    float glanceUntil;
    float nextFidget;
    float fidgetUntil;
    float seed;
    float talk;         // how far the mouth is open
    float carry;        // 0 = arm down, 1 = hand held out in front
    float reach;        // 0 = hand in front, 1 = hand at reachFor
    float reachGoal;
    Vector3 reachFor;
    Vector3 heldAt;
    bool leaving;
    bool listening;     // the boss is in a conversation with them
    bool together;      // on the way somewhere with the boss
    float waited;       // for the boss, on that way
    bool served;
    bool keepMug;
    GameObject closedLaptop;
    GameObject meetingLaptop;
    GameObject laptopSource;
    bool laptopReturning;
    bool pickingLaptop;
    float pace;         // how fast the legs go; the animation follows it smoothly
    float usualPace;
    float turning;
    bool stepping;      // turning round on the spot, with small steps
    float bow;          // degrees the upper body leans forward to sit down or get up
    float sipSince = float.NegativeInfinity;
    float nextSip;
    string gesture = "";
    float gestureUntil;
    Vector3 lookPoint;
    Transform boss;     // the eyes
    BossController bossSelf;

    public AgentInfo Info { get; private set; }
    public string Line => Time.time < lineUntil ? line : "";
    public string Name => Info.name;
    public bool Urgent => Info.state == "waiting";
    public string Role => Info.role;
    public string SeatName => home != null ? home.Label : "Reception";
    public bool IsSecretary => home == null;
    public bool AtPost => post != null && Wanted() == "desk" && (transform.position - post.position).sqrMagnitude < 0.3f;
    public bool CanMeet => Info.state == "idle" && Info.where.Length == 0 && Info.activity != "serve" && !leaving && meeting == null && home != null;
    public bool AtMeeting => meeting != null && seat == meeting && IsSeated;
    public bool InMeeting => meeting != null;
    public DeskScreen ActiveScreen => meetingLaptop != null ? meetingLaptop.GetComponentInChildren<DeskScreen>()
        : seat != null ? seat.Screen : null;
    public bool IsSeated => seated > 0.95f;
    public Vector3 HeadPosition => animator.GetBoneTransform(HumanBodyBones.Head).position;
    public event Action<Worker> Left;

    void Awake()
    {
        animator = GetComponent<Animator>();
        walker = GetComponent<NavMeshAgent>();
        body = GetComponent<BodyLanguage>();
        walker.enabled = false;
        walker.obstacleAvoidanceType = ObstacleAvoidanceType.HighQualityObstacleAvoidance;
        walker.avoidancePriority = Random.Range(35, 66);
        walker.angularSpeed = 150f;
        usualPace = walker.speed * Random.Range(0.92f, 1.08f);
        seed = Random.value * 100f;
        nextFidget = Time.time + Random.Range(12f, 40f);
        mug.gameObject.SetActive(false);
    }

    // place: their desk. stand: where the secretary stands instead.
    public void Begin(AgentInfo info, Seat place, Transform stand, Elevator lift, OfficeFloor office, bool alreadyHere)
    {
        Info = info;
        seat = place;
        home = place;
        post = stand;
        elevator = lift;
        floor = office;
        boss = Camera.main.transform;
        bossSelf = boss.GetComponentInParent<BossController>();
        badge.Write(info.name, info.role);
        if (seat != null)
        {
            seat.Take(this);
        }
        if (seat == null)
        {
            transform.SetPositionAndRotation(post.position, post.rotation);
            Play("Stand", 0f);
        }
        else if (alreadyHere)
        {
            seat.MoveChair(1f);
            seated = 1f;
            transform.SetPositionAndRotation(SeatedPosition(), seat.transform.rotation);
        }
        else
        {
            Say(info.say);
        }
        StartCoroutine(Day(alreadyHere));
    }

    public void Apply(AgentInfo info)
    {
        if (info.say != Info.say)
        {
            Say(info.say);
        }
        Info = info;
        if (meetingLaptop != null)
        {
            var screen = meetingLaptop.GetComponentInChildren<DeskScreen>();
            if (screen != null) screen.Show(info);
        }
    }

    public void Leave()
    {
        leaving = true;
    }

    // Come to the meeting table. Their own desk stays theirs.
    public void Meet(Seat chair)
    {
        meeting = chair;
        // A few people bring a laptop from their own desk.
        laptopSource = home != null && (Info.seat == "A1" || Info.seat == "A3" || Info.seat == "A5"
            || Info.seat == "B2" || Info.seat == "B4" || Info.seat == "B6") ? chair.LaptopTemplate : null;
        laptopReturning = false;
        chair.Take(this);
    }

    public void EndMeeting()
    {
        if (meetingLaptop != null)
        {
            Destroy(meetingLaptop);
            meetingLaptop = null;
            laptopReturning = true;
            CarryLaptop();
        }
        else if (closedLaptop != null)
        {
            // A meeting can be dismissed while the laptop is still in transit.
            laptopReturning = true;
        }
        if (meeting != null && meeting != seat)
        {
            meeting.Free();     // they never got there
        }
        meeting = null;
    }

    // The boss starts or ends a conversation with them.
    public void Listen(bool on)
    {
        listening = on;
        waited = 0f;
    }

    public void Glance(Vector3 at, float seconds = 0.5f)
    {
        glance = at;
        glanceUntil = Time.time + seconds;
    }

    // The boss says hello: look up for a few seconds.
    public void Greet()
    {
        greetUntil = Time.time + 5f;
        if (!IsSeated && !walker.enabled && !mug.gameObject.activeSelf)
        {
            Gesture("Wave", 2.4f);
        }
    }

    void Gesture(string name, float seconds)
    {
        gesture = name;
        gestureUntil = Time.time + seconds;
    }

    public void TalkTo(Worker listener, string words)
    {
        Say(words);
        if (listener != null)
        {
            TurnTo(listener);
            listener.TurnTo(this);
        }
    }

    void TurnTo(Worker other)
    {
        friend = other;
        friendUntil = Time.time + 5f;
    }

    // Real agents change task within a second. Each line stays up long enough to read.
    public void Say(string words)
    {
        if (string.IsNullOrEmpty(words))
        {
            return;
        }
        if (Time.time < lineSince + 3f && line.Length > 0)
        {
            nextLine = words;
            return;
        }
        nextLine = null;
        line = words;
        lineSince = Time.time;
        lineUntil = Time.time + Mathf.Clamp(2.5f + words.Length * 0.065f, 3.5f, 15f);
        body.Speak(words);
        if (IsSeated && !mug.gameObject.activeSelf && Random.value < 0.4f)
        {
            Gesture("Shrug", 2.8f);
        }
    }

    // Where they should be now. The server decides; the coroutines below follow it.
    string Wanted()
    {
        if (leaving)
        {
            return "home";
        }
        if (Info.where.Length > 0)
        {
            return Info.where == "desk" ? "front" : "wait";
        }
        // A few words with the boss change nothing. A real job calls them to their computer.
        if (Info.state != "idle" && Info.state != "thinking")
        {
            EndMeeting();
            return "desk";
        }
        if (meeting != null)
        {
            return "meeting";
        }
        switch (Info.activity)
        {
            case "coffee":
            case "serve":
            case "join":
            case "plants":
            case "window":
            case "stretch": return Info.activity;
            case "visit": return "visit " + Info.partner;
            default: return "desk";
        }
    }

    IEnumerator Day(bool alreadyHere)
    {
        if (!alreadyHere && home != null)
        {
            yield return Enter();
        }
        while (true)
        {
            var task = Wanted();
            served = served && task == "serve";
            switch (task)
            {
                case "home":
                    yield return GoHome();
                    yield break;
                case "desk":
                    yield return home != null ? SitAt(home, task) : StandAt(post, "Stand", task);
                    break;
                case "meeting":
                    yield return SitAt(meeting, task);
                    break;
                case "wait":
                    var sofa = floor.WaitingSeat(this);
                    yield return sofa != null ? SitAt(sofa, task) : StandAt(floor.GuestSpot, "Stand", task);
                    break;
                case "front":
                    // Whoever sat there before needs a moment to get up.
                    yield return StandAt(floor.GuestSpot, "Stand", task, () => floor.FrontIsFree(this));
                    var chair = floor.FrontSeat(this);
                    if (chair != null)
                    {
                        yield return SitAt(chair, task);
                    }
                    break;
                case "serve":
                    yield return Serve();
                    break;
                case "join":
                    yield return JoinBoss();
                    break;
                default:
                    yield return task.StartsWith("visit ") ? Visit(task) : TakeBreak(task);
                    break;
            }
            yield return null;
        }
    }

    IEnumerator SitAt(Seat place, string task)
    {
        if (seat != place || !IsSeated)
        {
            yield return SitDownAt(place, () => Wanted() != task);
            if (Wanted() != task)
            {
                yield break;
            }
            if (task == "front" && Line.Length == 0)
            {
                Say("You wanted to see me?");
            }
        }
        while (Wanted() == task)
        {
            if (seat.IsDesk)
            {
                seat.Screen.Show(Info);
            }
            if (Time.time >= fidgetUntil)
            {
                Act(0.5f);
            }
            TurnChair();
            yield return null;
        }
    }

    IEnumerator SitDownAt(Seat place, Func<bool> cancel)
    {
        yield return GetUp();
        if (place == meeting && laptopSource != null && closedLaptop == null)
        {
            yield return PickUpLaptop();
        }
        seat = place;
        yield return WalkTo(seat.ApproachPosition, cancel);
        if (cancel())
        {
            LetGo();
            yield break;
        }
        yield return SitDown();
        if (place == meeting && laptopSource != null)
        {
            if (closedLaptop != null) Destroy(closedLaptop);
            closedLaptop = null;
            meetingLaptop = Instantiate(laptopSource, laptopSource.transform.parent);
            meetingLaptop.transform.SetPositionAndRotation(laptopSource.transform.position, laptopSource.transform.rotation);
            meetingLaptop.SetActive(true);
            var screen = meetingLaptop.GetComponentInChildren<DeskScreen>();
            if (screen != null) screen.Show(Info);
        }
        else if (place == home && laptopReturning)
        {
            if (closedLaptop != null) Destroy(closedLaptop);
            closedLaptop = null;
            laptopReturning = false;
            laptopSource = null;
        }
    }

    IEnumerator PickUpLaptop()
    {
        CarryLaptop();
        if (home == null || closedLaptop == null) yield break;
        pickingLaptop = true;
        var from = home.transform.TransformPoint(new Vector3(0.42f, 0.76f, 0f));
        for (var t = 0f; t < 1f && closedLaptop != null; t += Time.deltaTime / 0.7f)
        {
            var hand = animator.GetBoneTransform(HumanBodyBones.RightHand);
            var ease = Mathf.SmoothStep(0f, 1f, t);
            closedLaptop.transform.position = Vector3.Lerp(from, hand.position + transform.right * 0.045f, ease)
                + Vector3.up * (Mathf.Sin(ease * Mathf.PI) * 0.12f);
            closedLaptop.transform.rotation = Quaternion.Slerp(home.transform.rotation,
                transform.rotation * Quaternion.Euler(0f, 0f, 85f), ease);
            yield return null;
        }
        pickingLaptop = false;
    }

    static Material laptopMetal;

    void CarryLaptop()
    {
        if (closedLaptop != null) return;
        closedLaptop = GameObject.CreatePrimitive(PrimitiveType.Cube);
        closedLaptop.name = "Carried laptop";
        Destroy(closedLaptop.GetComponent<Collider>());
        closedLaptop.transform.localScale = new Vector3(0.31f, 0.025f, 0.22f);
        if (laptopMetal == null)
        {
            laptopMetal = OfficeMaterials.Lit();
            laptopMetal.color = new Color(0.38f, 0.40f, 0.43f);
            laptopMetal.SetFloat("_Metallic", 0.65f);
        }
        closedLaptop.GetComponent<Renderer>().sharedMaterial = laptopMetal;
        PlaceCarriedLaptop();
    }

    void PlaceCarriedLaptop()
    {
        if (closedLaptop == null || animator == null || pickingLaptop) return;
        var hand = animator.GetBoneTransform(HumanBodyBones.RightHand);
        if (hand != null)
        {
            closedLaptop.transform.SetPositionAndRotation(hand.position + transform.right * 0.045f,
                transform.rotation * Quaternion.Euler(0f, 0f, 85f));
        }
    }

    // enough: when to stop, besides having something else to do.
    IEnumerator StandAt(Transform place, string stance, string task, Func<bool> enough = null)
    {
        if (enough != null && enough())
        {
            yield break;
        }
        yield return GetUp();
        if ((transform.position - place.position).sqrMagnitude > 0.04f)
        {
            yield return WalkTo(place.position, () => Wanted() != task || enough != null && enough());
        }
        while (Wanted() == task && (enough == null || !enough()))
        {
            StandStill(place.rotation, stance);
            yield return null;
        }
    }

    // On their feet: turn to whoever they are talking with, or stay as they were.
    void StandStill(Quaternion facing, string stance)
    {
        var focus = Focus();
        if (focus.HasValue)
        {
            var to = focus.Value - transform.position;
            to.y = 0f;
            facing = Quaternion.LookRotation(to);
            stance = mug.gameObject.activeSelf ? "Drink" : Line.Length > 0 ? "Chat" : "Stand";
        }
        if (Face(facing))
        {
            Play(gesture == "Wave" && Time.time < gestureUntil ? "Wave" : stance, 0.5f);
        }
    }

    // Turns round on the spot, with small steps when it is far. True once they face that way.
    bool Face(Quaternion facing)
    {
        var yaw = transform.eulerAngles.y;
        var goal = facing.eulerAngles.y;
        stepping = Mathf.Abs(Mathf.DeltaAngle(yaw, goal)) > (stepping ? 8f : 35f);
        transform.rotation = Quaternion.Euler(0f, Mathf.SmoothDampAngle(yaw, goal, ref turning, 0.3f, 240f), 0f);
        pace = stepping ? 0.5f * Mathf.Clamp01(Mathf.Abs(turning) / 120f) : 0f;
        if (stepping)
        {
            Play("Move", 0.3f);
        }
        return !stepping;
    }

    // In the chair: roll back and swivel round when that person is off to the side.
    void TurnChair()
    {
        var turn = 0f;
        var focus = Focus();
        if (focus.HasValue && seat.CanSwivel)
        {
            var to = focus.Value - seat.transform.position;
            to.y = 0f;
            turn = Vector3.SignedAngle(seat.transform.forward, to, Vector3.up);
            turn = Mathf.Abs(turn) < 40f ? 0f : Mathf.Clamp(turn, -135f, 135f);
        }
        var clear = turn != 0f || Mathf.Abs(seat.Turn) > 10f;
        seat.MoveChair(Mathf.MoveTowards(seat.ChairIn, clear ? 0f : 1f, Time.deltaTime / 0.7f));
        // Knees first have to come out from under the desk.
        seat.Turn = Mathf.MoveTowards(seat.Turn, seat.ChairIn < 0.4f ? turn : 0f, 150f * Time.deltaTime);
        transform.SetPositionAndRotation(SeatedPosition(), seat.ChairRotation);
    }

    // Whoever they are in a conversation with, if that person is close by.
    Vector3? Focus()
    {
        if (listening && boss != null && (Info.state != "working" || Line.Length > 0))
        {
            return boss.position;
        }
        if (Info.activity == "talk" || Info.activity == "visit")
        {
            var other = floor.Find(Info.partner);
            if (other != null && (other.transform.position - transform.position).sqrMagnitude < 7f)
            {
                return other.HeadPosition;
            }
        }
        return null;
    }

    IEnumerator GetUp()
    {
        if (seated > 0f)
        {
            yield return StandUp();
        }
        LetGo();
    }

    void LetGo()
    {
        if (seat != null && seat != home)
        {
            seat.Free();
        }
        seat = home;
    }

    IEnumerator Enter()
    {
        transform.SetPositionAndRotation(elevator.Inside + new Vector3(0.1f, 0f, Random.Range(-0.35f, 0.35f)), elevator.transform.rotation);
        Play("Move", 0f);
        yield return new WaitForSeconds(Random.Range(0f, 0.6f));
        while (!elevator.IsOpen)
        {
            elevator.Call();
            yield return null;
        }
    }

    IEnumerator TakeBreak(string errand)
    {
        var spot = errand == "stretch" ? null : floor.FindSpot(errand, transform.position);
        yield return GetUp();
        if (spot == null)
        {
            var here = transform.rotation;
            while (Wanted() == errand)
            {
                StandStill(here, "Stand");
                yield return null;
            }
            yield break;
        }
        spot.Occupant = this;
        if (errand == "coffee")
        {
            yield return MakeCoffee(spot, () => Wanted() != errand);
        }
        if (Wanted() == errand)
        {
            yield return StandAt(spot.transform, spot.Pose, errand);
        }
        spot.Occupant = null;
    }

    // Has a coffee with the boss: walks along to the snack room, makes one for each of them,
    // and stays to chat until the boss has gone.
    IEnumerator JoinBoss()
    {
        yield return GetUp();
        Func<bool> cancel = () => Wanted() != "join";
        var spot = floor.FindSpot("coffee", transform.position);
        if (spot != null)
        {
            spot.Occupant = this;
        }
        together = true;
        waited = 0f;
        yield return MakeCoffee(spot, cancel);
        var machine = floor.CoffeeMachine;
        if (!cancel() && BossDistance() < 9f && !bossSelf.HasMug && machine.Reserve(this))
        {
            Say("This one's for you, boss.");
            machine.Brew();
            machine.Release(this);
        }
        if (!cancel() && spot != null)
        {
            yield return WalkTo(spot.transform.position, cancel);
        }
        together = false;
        var alone = 0f;
        var rather = Random.value < 0.5f;       // sit down with it
        while (!cancel())
        {
            var chair = seated == 0f && BossDistance() < 7f && (rather || bossSelf.Sitting != null) ? floor.CafeSeat(this, boss.position) : null;
            rather = false;
            if (chair != null)
            {
                keepMug = true;
                yield return SitDownAt(chair, cancel);
                keepMug = false;
                continue;
            }
            alone = BossDistance() > 7f ? alone + Time.deltaTime : 0f;
            if (alone > 20f)
            {
                floor.Server.Did(Info.id, "join");
                alone = 0f;
            }
            var facing = transform.rotation;
            if (BossDistance() < 7f)
            {
                var to = boss.position - transform.position;
                to.y = 0f;
                facing = Quaternion.LookRotation(to);
            }
            if (seated > 0f)
            {
                Act(0.5f);
                TurnChair();
            }
            else
            {
                StandStill(facing, "Drink");
            }
            yield return null;
        }
        if (spot != null)
        {
            spot.Occupant = null;
        }
    }

    float BossDistance()
    {
        var to = boss.position - transform.position;
        to.y = 0f;
        return to.magnitude;
    }

    // Waits on the way for a boss who is coming along, but not forever.
    bool BossIsBehind(Vector3 destination)
    {
        var distance = BossDistance();
        if (waited > 25f || distance < 3.5f || distance < 5f && !walker.isStopped)
        {
            return false;
        }
        // Close to the place, or closer than this person: then the boss is there already.
        var ahead = Apart(boss.position, destination);
        if (ahead < 6f || ahead < Apart(transform.position, destination) + 1f)
        {
            return false;
        }
        waited += Time.deltaTime;
        Glance(boss.position);
        return true;
    }

    static float Apart(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

    // Uses the coffee machine, waiting for it if someone else is there. Leaves with a
    // full mug, unless something more important comes up. wait: where to stand meanwhile.
    IEnumerator MakeCoffee(Spot wait, Func<bool> cancel)
    {
        var machine = floor.CoffeeMachine;
        while (!machine.Reserve(this))
        {
            if (cancel())
            {
                yield break;
            }
            if (wait != null && (transform.position - wait.transform.position).sqrMagnitude > 0.1f)
            {
                yield return WalkTo(wait.transform.position, cancel);
            }
            StandStill(wait != null ? wait.transform.rotation : transform.rotation, "Stand");
            yield return null;
        }
        yield return WalkTo(machine.Stand.position, cancel);
        for (var time = 0f; !cancel() && time < 0.8f; time += Time.deltaTime)
        {
            StandStill(machine.Stand.rotation, "Stand");
            yield return null;
        }
        if (!cancel() && !machine.Ready)
        {
            reachFor = machine.Button;
            reachGoal = 1f;
            yield return new WaitForSeconds(0.6f);
            machine.Brew();
            reachGoal = 0f;
        }
        while (!cancel() && machine.Running)
        {
            StandStill(machine.Stand.rotation, "Stand");
            yield return null;
        }
        if (!cancel())
        {
            reachFor = machine.Tray;
            reachGoal = 1f;
            yield return new WaitForSeconds(0.7f);
            machine.Take();
            mug.gameObject.SetActive(true);
            reachGoal = 0f;
            yield return new WaitForSeconds(0.5f);
        }
        machine.Release(this);
    }

    // Walks over to a coworker. The server waits for them before either says a word.
    IEnumerator Visit(string task)
    {
        yield return GetUp();
        var other = floor.Find(Info.partner);
        if (other == null)
        {
            yield break;
        }
        yield return WalkTo(other.Beside(transform.position), () => Wanted() != task);
        if (Wanted() != task)
        {
            yield break;
        }
        floor.Server.Did(Info.id, "visit");
        while (Wanted() == task)
        {
            StandStill(transform.rotation, "Stand");
            yield return null;
        }
    }

    // Where a visitor stands to talk with them.
    Vector3 Beside(Vector3 from)
    {
        if (!IsSeated)
        {
            return transform.position + (from - transform.position).normalized * 1.1f;
        }
        var best = seat.ApproachPosition;
        var nearest = float.MaxValue;
        foreach (var side in new[] { -1f, 1f })
        {
            var place = seat.transform.TransformPoint(new Vector3(side * 1.05f, 0f, -1.05f));
            if (NavMesh.SamplePosition(place, out var hit, 0.35f, NavMesh.AllAreas) && (hit.position - from).sqrMagnitude < nearest)
            {
                nearest = (hit.position - from).sqrMagnitude;
                best = hit.position;
            }
        }
        return best;
    }

    // Makes a coffee and puts it on the boss's desk.
    IEnumerator Serve()
    {
        yield return GetUp();
        if (served)
        {
            while (Wanted() == "serve")
            {
                StandStill(transform.rotation, "Stand");
                yield return null;
            }
            yield break;
        }
        Func<bool> cancel = () => Wanted() != "serve";
        if (!mug.gameObject.activeSelf)
        {
            yield return MakeCoffee(floor.FindSpot("coffee", transform.position), cancel);
        }
        var cup = floor.BossCup;
        if (!cancel())
        {
            yield return WalkTo(cup.Stand.position, cancel);
        }
        for (var time = 0f; !cancel() && time < 0.5f; time += Time.deltaTime)
        {
            StandStill(cup.Stand.rotation, "Stand");
            yield return null;
        }
        if (cancel())
        {
            yield break;
        }
        reachFor = cup.transform.position;
        reachGoal = 1f;
        yield return new WaitForSeconds(0.8f);
        mug.gameObject.SetActive(false);
        cup.Fill();
        served = true;
        reachGoal = 0f;
        Say("Here's your coffee, boss.");
        for (var time = 0f; time < 1.8f; time += Time.deltaTime)
        {
            Glance(boss.position);
            yield return null;
        }
        floor.Server.Did(Info.id, "serve");
    }

    IEnumerator GoHome()
    {
        if (seated > 0f)
        {
            yield return StandUp();
        }
        LetGo();
        if (home != null)
        {
            home.Free();
        }
        yield return WalkTo(elevator.Outside, null);
        while (!elevator.IsOpen)
        {
            elevator.Call();
            yield return null;
        }
        yield return WalkTo(elevator.Inside, null);
        yield return new WaitForSeconds(0.4f);
        Left?.Invoke(this);
    }

    IEnumerator WalkTo(Vector3 destination, Func<bool> cancel)
    {
        walker.enabled = true;
        walker.speed = usualPace * (mug.gameObject.activeSelf ? 0.8f : 1f);     // not to spill it
        walker.Warp(transform.position);
        walker.SetDestination(destination);
        walker.isStopped = true;
        walker.updateRotation = false;
        while (walker.pathPending)
        {
            yield return null;
        }
        // Turn that way first, then set off.
        for (var time = 0f; time < 1.5f; time += Time.deltaTime)
        {
            var way = walker.steeringTarget - transform.position;
            way.y = 0f;
            if (way.sqrMagnitude < 0.04f || Vector3.Angle(transform.forward, way) < 40f)
            {
                break;
            }
            Face(Quaternion.LookRotation(way));
            yield return null;
        }
        turning = 0f;
        stepping = false;
        walker.isStopped = false;
        walker.updateRotation = true;
        Play("Move", 0.25f);
        var giveUp = Time.time + 45f;
        var nextCheck = Time.time;
        var detouring = false;
        var detourUntil = 0f;
        var stuckSince = Time.time;
        while (detouring || walker.pathPending || walker.remainingDistance > 0.14f)
        {
            pace = walker.velocity.magnitude;
            if ((transform.position - elevator.Outside).sqrMagnitude < 2.2f)
            {
                elevator.Call();
            }
            if (Time.time > giveUp || cancel != null && cancel())
            {
                break;
            }
            if (listening || together && BossIsBehind(destination))
            {
                // Stop on the spot for the boss, then carry on.
                walker.isStopped = true;
                walker.updateRotation = false;
                StandStill(transform.rotation, "Stand");
                giveUp += Time.deltaTime;
                yield return null;
                continue;
            }
            if (walker.isStopped)
            {
                walker.isStopped = false;
                walker.updateRotation = true;
                Play("Move", 0.3f);
            }
            if (Time.time >= nextCheck && !walker.pathPending)
            {
                nextCheck = Time.time + 0.2f;
                if (detouring)
                {
                    if (walker.remainingDistance < 0.3f || Time.time > detourUntil)
                    {
                        detouring = false;
                        walker.SetDestination(destination);
                    }
                }
                else if ((destination - transform.position).sqrMagnitude > 1.44f
                         && TryPassingPoint(walker.steeringTarget, out var passing))
                {
                    detouring = walker.SetDestination(passing);
                    detourUntil = Time.time + 2.5f;
                }

                // Refresh a blocked path without snapping the person to a new position.
                if (walker.velocity.sqrMagnitude > 0.04f)
                {
                    stuckSince = Time.time;
                }
                else if (!detouring && Time.time - stuckSince > 2f)
                {
                    walker.SetDestination(destination);
                    stuckSince = Time.time;
                }
            }
            yield return null;
        }
        walker.updateRotation = true;
        walker.enabled = false;
        pace = 0f;
    }

    // Give stationary people space too. Their navigation agents are off while seated or idle.
    bool TryPassingPoint(Vector3 destination, out Vector3 point)
    {
        point = default;
        var origin = transform.position;
        var forward = destination - origin;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.01f || floor == null)
        {
            return false;
        }
        forward.Normalize();
        var right = Vector3.Cross(Vector3.up, forward);
        var blocked = false;
        foreach (var other in floor.Everyone)
        {
            if (other != null && other != this && BlocksPath(other.transform.position, origin, forward, right))
            {
                blocked = true;
                break;
            }
        }
        if (!blocked && Camera.main != null)
        {
            var bossFeet = Camera.main.transform.position - Vector3.up * 1.6f;
            blocked = BlocksPath(bossFeet, origin, forward, right);
        }
        if (!blocked)
        {
            return false;
        }

        // Prefer passing on the right. Use the other side near a wall.
        for (var pass = 0; pass < 2; pass++)
        {
            var side = pass == 0 ? 1f : -1f;
            var candidate = origin + forward * 0.9f + right * (0.75f * side);
            if (NavMesh.SamplePosition(candidate, out var hit, 0.3f, walker.areaMask)
                && !NavMesh.Raycast(origin, hit.position, out _, walker.areaMask))
            {
                point = hit.position;
                return true;
            }
        }
        return false;
    }

    static bool BlocksPath(Vector3 other, Vector3 origin, Vector3 forward, Vector3 right)
    {
        var delta = other - origin;
        if (Mathf.Abs(delta.y) > 0.8f)
        {
            return false;
        }
        var ahead = Vector3.Dot(delta, forward);
        return ahead > 0.05f && ahead < 1.35f && Mathf.Abs(Vector3.Dot(delta, right)) < 0.56f;
    }

    IEnumerator SitDown()
    {
        if (!keepMug)
        {
            mug.gameObject.SetActive(false);    // it joins the things on the desk
        }
        // The chair rolls out, they step in front of it, sit, and roll in.
        yield return Over(0.35f, t => seat.MoveChair(1f - t));
        var from = transform.position;
        var turn = transform.rotation;
        Play("Move", 0.25f);
        yield return Over(1f, t =>
        {
            transform.SetPositionAndRotation(Vector3.Lerp(from, seat.StandPosition, t), Quaternion.Slerp(turn, seat.transform.rotation, t));
            pace = Mathf.Sin(t * Mathf.PI) * 0.8f;
        });
        pace = 0f;
        Play("Rest", 1f);
        var stand = transform.position;
        yield return Over(1.15f, t =>
        {
            seated = t;
            bow = Mathf.Sin(t * Mathf.PI) * 24f;
            transform.position = Vector3.Lerp(stand, SeatedPosition(), t);
        });
        bow = 0f;
        if (seat.IsDesk)
        {
            seat.Screen.Show(Info);
        }
        yield return Over(0.75f, t =>
        {
            seat.MoveChair(t);
            transform.position = SeatedPosition();
        });
        Act(0.6f);
    }

    IEnumerator StandUp()
    {
        if (seat.Screen != null)
        {
            seat.Screen.TurnOff();
        }
        Play("Rest", 0.4f);
        while (Mathf.Abs(seat.Turn) > 0.5f)
        {
            seat.Turn = Mathf.MoveTowards(seat.Turn, 0f, 170f * Time.deltaTime);
            seat.MoveChair(seat.ChairIn);
            transform.SetPositionAndRotation(SeatedPosition(), seat.ChairRotation);
            yield return null;
        }
        var rolled = seat.ChairIn;
        yield return Over(0.75f, t =>
        {
            seat.MoveChair(rolled * (1f - t));
            transform.position = SeatedPosition();
        });
        Play("Move", 0.9f);
        pace = 0f;
        var sit = transform.position;
        yield return Over(1.05f, t =>
        {
            seated = 1f - t;
            bow = Mathf.Sin(Mathf.Sqrt(t) * Mathf.PI) * 28f;    // weight forward first, then up
            transform.position = Vector3.Lerp(sit, seat.StandPosition, t);
        });
        bow = 0f;
        var from = transform.position;
        yield return Over(0.85f, t =>
        {
            transform.position = Vector3.Lerp(from, seat.ApproachPosition, t);
            pace = Mathf.Sin(t * Mathf.PI) * 0.8f;
        });
        pace = 0f;
        var left = seat;
        StartCoroutine(Over(0.8f, t => left.MoveChair(t)));
    }

    static IEnumerator Over(float seconds, Action<float> step)
    {
        for (var time = 0f; time < seconds; time += Time.deltaTime)
        {
            step(Mathf.SmoothStep(0f, 1f, time / seconds));
            yield return null;
        }
        step(1f);
    }

    Vector3 SeatedPosition()
    {
        return seat.ChairPosition - seat.ChairRotation * Vector3.forward * seatedBack - Vector3.up * seatedDrop;
    }

    // Picks the body language for what the subagent is doing right now.
    void Act(float fade)
    {
        if (!seat.IsDesk || Focus().HasValue)
        {
            // At the meeting table, in the boss's office, or talking.
            Play(gesture == "Shrug" && Time.time < gestureUntil ? "Shrug" : "Rest", fade);
            return;
        }
        switch (Info.state)
        {
            case "waiting": Play("Wait", fade); return;
            case "error": Play("Error", fade); return;
            case "thinking": Play("Think", fade); return;
            case "arriving": Play("Rest", fade); return;
        }
        switch (Info.activity)
        {
            case "reading":
            case "searching":
            case "browsing":
            case "browse": Play("Read", fade); return;
            case "delegating":
            case "tidy": Play("Look Around", fade); return;
            case "ready": Play("Rest", fade); return;
            default: Play("Type", fade); return;
        }
    }

    void Play(string next, float fade)
    {
        if (next == pose)
        {
            return;
        }
        pose = next;
        animator.CrossFadeInFixedTime(next, fade, 0, next == "Move" || next == gesture ? 0f : Random.Range(0f, 6f));
    }

    void Update()
    {
        if (nextLine != null && Time.time >= lineSince + 3f)
        {
            Say(nextLine);
        }

        var atWork = IsSeated && !leaving;
        if (atWork && pose == "Type" && Time.time > nextFidget)
        {
            Play(Random.value < 0.5f ? "Touch Face" : "Look Around", 0.5f);
            fidgetUntil = Time.time + Random.Range(2.5f, 4f);
            nextFidget = Time.time + Random.Range(20f, 60f);
        }

        animator.SetFloat(Speed, pace, 0.14f, Time.deltaTime);
        if (IsSeated && mug.gameObject.activeSelf && Time.time > nextSip && Line.Length == 0)
        {
            sipSince = Time.time;
            nextSip = Time.time + Random.Range(9f, 20f);
        }

        var isTyping = atWork && pose == "Type";
        var isReading = atWork && pose == "Read";
        Ease(ref hands, isTyping || isReading ? 1f : 0f, 3f);
        Ease(ref mouse, isReading ? 1f : 0f, 3f);
        Ease(ref lean, isTyping || isReading ? 1f : 0f, 2f);
        // A hand comes out to hold the mug or reach for something, except while drinking.
        Ease(ref carry, reachGoal > 0f || mug.gameObject.activeSelf && pose != "Drink" ? 1f : 0f, 2.4f);
        Ease(ref reach, reachGoal, 1.8f);
        Sound(isTyping);
        WatchBoss();
        Speak();
    }

    static void Ease(ref float value, float target, float speed)
    {
        value = Mathf.MoveTowards(value, target, speed * Time.deltaTime);
    }

    void Sound(bool isTyping)
    {
        if (isTyping && !typing.isPlaying)
        {
            typing.pitch = Random.Range(0.93f, 1.07f);
            typing.time = Random.Range(0f, typing.clip.length * 0.8f);
            typing.Play();
        }
        else if (!isTyping && typing.isPlaying)
        {
            typing.Pause();
        }

        var isWalking = pace > 0.45f && !IsSeated;
        if (isWalking != steps.isPlaying)
        {
            if (isWalking)
            {
                steps.Play();
            }
            else
            {
                steps.Stop();
            }
        }
    }

    // The mouth moves while there are words above their head.
    void Speak()
    {
        var saying = Time.time < lineSince + line.Length * 0.062f && Line.Length > 0;
        var open = saying ? Mathf.Clamp01(Mathf.PerlinNoise(Time.time * 9f, seed) * 1.7f - 0.45f) : 0f;
        talk = Mathf.Lerp(talk, open, 1f - Mathf.Exp(-18f * Time.deltaTime));
        face.Talk = talk;
        face.Smile = Info.state == "error" || Info.state == "waiting" ? -0.5f : listening || Focus().HasValue || Time.time < greetUntil ? 0.5f : 0f;
    }

    void WatchBoss()
    {
        var target = transform.position + transform.forward * 3f + Vector3.up * 1.4f;
        var weight = 0f;
        if (IsSeated && !leaving && seat.Gaze != null)
        {
            target = seat.Gaze.position + seat.transform.right * (Mathf.PerlinNoise(seed, Time.time * 0.25f) - 0.5f) * 0.4f;
            weight = pose == "Think" ? 0.35f : 0.7f;
        }
        if (friend != null && Time.time < friendUntil)
        {
            var toFriend = friend.HeadPosition - HeadPosition;
            if (Vector3.Dot(toFriend.normalized, transform.forward) > -0.4f && toFriend.magnitude < 9f)
            {
                target = friend.HeadPosition;
                weight = 0.85f;
            }
        }
        if (boss != null)
        {
            var toBoss = boss.position - (transform.position + Vector3.up * 1.2f);
            var inFront = Vector3.Dot(toBoss.normalized, transform.forward) > -0.35f;
            var called = Time.time < greetUntil || Info.state == "waiting" || meeting != null || Info.where.Length > 0;
            if (inFront && toBoss.magnitude < (meeting != null ? 9f : called ? 5f : 1.5f))
            {
                target = boss.position;
                weight = 0.9f;
            }
        }
        if (Time.time < glanceUntil)
        {
            target = glance;
            weight = 0.85f;
        }
        var focus = Focus();
        if (focus.HasValue)
        {
            target = focus.Value;
            weight = 0.95f;
        }
        lookPoint = Vector3.Lerp(lookPoint == Vector3.zero ? target : lookPoint, target, 1f - Mathf.Exp(-5f * Time.deltaTime));
        head = Mathf.Lerp(head, weight, 1f - Mathf.Exp(-4f * Time.deltaTime));
    }

    void OnAnimatorIK(int layer)
    {
        Pose();
        body.Hands(animator);
    }

    void Pose()
    {
        animator.SetLookAtWeight(head, 0.08f, 0.85f, 0.7f, 0.55f);
        animator.SetLookAtPosition(lookPoint);
        if (seated <= 0f || seat == null)
        {
            Carry();
            return;
        }

        // Sit a little lower than the animation did, but keep both feet on the floor.
        animator.bodyRotation = Quaternion.AngleAxis(bow - typingLean * lean, transform.right) * animator.bodyRotation;
        Foot(AvatarIKGoal.LeftFoot);
        Foot(AvatarIKGoal.RightFoot);

        var key = seat.Keyboard;
        if (key == null)
        {
            // No table in front of them: hands on the lap.
            Lap(AvatarIKGoal.LeftHand, HumanBodyBones.LeftUpperLeg, HumanBodyBones.LeftLowerLeg, 1f);
            if (mug.gameObject.activeSelf)
            {
                Sip();
            }
            else
            {
                Lap(AvatarIKGoal.RightHand, HumanBodyBones.RightUpperLeg, HumanBodyBones.RightLowerLeg, -1f);
            }
            return;
        }
        Hand(AvatarIKGoal.LeftHand, key.TransformPoint(leftHand + Tap(0f)), key.rotation * Quaternion.Euler(leftWrist), hands);
        var typed = key.TransformPoint(rightHand + Tap(5f));
        var held = seat.Mouse.TransformPoint(mouseHand + new Vector3(Mathf.PerlinNoise(seed, Time.time * 0.8f) - 0.5f, 0f, Mathf.PerlinNoise(Time.time * 0.8f, seed) - 0.5f) * 0.05f);
        Hand(AvatarIKGoal.RightHand, Vector3.Lerp(typed, held, mouse), key.rotation * Quaternion.Euler(rightWrist), hands);
    }

    // The right hand holds the mug out in front, or reaches for something.
    void Carry()
    {
        var far = Mathf.SmoothStep(0f, 1f, reach);
        heldAt = Vector3.Lerp(transform.TransformPoint(mugAt), reachFor, far);
        animator.bodyRotation = Quaternion.AngleAxis(20f * far * carry, transform.right) * animator.bodyRotation;
        Hand(AvatarIKGoal.RightHand, heldAt + transform.rotation * gripAt, transform.rotation * Quaternion.Euler(gripTurn), Mathf.SmoothStep(0f, 1f, carry));
        Hand(AvatarIKGoal.LeftHand, Vector3.zero, Quaternion.identity, 0f);
    }

    // On a chair with a coffee: the mug stays in the hand and now and then goes to the mouth.
    void Sip()
    {
        var up = SipAmount();
        heldAt = Vector3.Lerp(transform.TransformPoint(Vector3.Lerp(mugAt, mugSeated, seated)), HeadPosition + transform.rotation * mugAtMouth, up);
        var tilt = transform.rotation * Quaternion.Euler(-35f * up, 0f, 0f);
        Hand(AvatarIKGoal.RightHand, heldAt + tilt * gripAt, tilt * Quaternion.Euler(gripTurn), Mathf.SmoothStep(0f, 1f, carry));
    }

    float SipAmount() => Mathf.SmoothStep(0f, 1f, Mathf.Sin(Mathf.Clamp01((Time.time - sipSince) / 2.6f) * Mathf.PI) * 1.4f);

    void Lap(AvatarIKGoal hand, HumanBodyBones hip, HumanBodyBones knee, float inward)
    {
        var at = Vector3.Lerp(animator.GetBoneTransform(hip).position, animator.GetBoneTransform(knee).position, 0.62f);
        Hand(hand, at + Vector3.up * 0.1f + transform.right * inward * 0.03f - transform.forward * 0.06f, transform.rotation * Quaternion.Euler(12f, inward * 18f, 0f), seated);
    }

    void Foot(AvatarIKGoal foot)
    {
        var position = animator.GetIKPosition(foot);
        position.y = Mathf.Max(position.y + seatedDrop, ankleHeight);
        animator.SetIKPositionWeight(foot, seated);
        animator.SetIKPosition(foot, position);
        animator.SetIKRotationWeight(foot, seated * 0.6f);
        animator.SetIKRotation(foot, animator.GetIKRotation(foot));
    }

    void Hand(AvatarIKGoal hand, Vector3 position, Quaternion rotation, float weight)
    {
        animator.SetIKPositionWeight(hand, weight);
        animator.SetIKRotationWeight(hand, weight);
        animator.SetIKPosition(hand, position);
        animator.SetIKRotation(hand, rotation);
    }

    // Hands drift along the keys and dip a little with each stroke.
    Vector3 Tap(float offset)
    {
        var time = Time.time + seed + offset;
        return new Vector3((Mathf.PerlinNoise(time * 1.3f, offset) - 0.5f) * 0.07f, Mathf.PerlinNoise(time * 6f, offset) * 0.012f, (Mathf.PerlinNoise(offset, time * 1.1f) - 0.5f) * 0.03f);
    }

    void LateUpdate()
    {
        PlaceCarriedLaptop();
        if (mug.gameObject.activeSelf)
        {
            var hand = animator.GetBoneTransform(HumanBodyBones.RightHand);
            mug.SetPositionAndRotation(Vector3.Lerp(hand.TransformPoint(mugInHand), heldAt, carry),
                transform.rotation * Quaternion.Euler(seated > 0f ? -35f * SipAmount() : 0f, 0f, 0f) * Quaternion.Euler(0f, 90f, 0f));
            foreach (var finger in gripFingers)
            {
                finger.localRotation *= Quaternion.Euler(0f, 0f, -gripCurl * carry);
            }
        }
        for (var i = 0; i < fingers.Length; i++)
        {
            var stroke = Mathf.PerlinNoise(Time.time * 7f + seed, i * 1.7f);
            fingers[i].localRotation *= Quaternion.Euler(0f, 0f, -(8f + Mathf.Max(0f, stroke - 0.5f) * 60f) * hands * (1f - mouse * 0.6f));
        }
        body.Bones();
    }
}
