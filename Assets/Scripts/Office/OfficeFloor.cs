using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Turns the live feed into employees: one worker per subagent.
public class OfficeFloor : MonoBehaviour
{
    [SerializeField] AgentFeed feed;
    [SerializeField] OfficeServer server;
    [SerializeField] Elevator elevator;
    [SerializeField] Seat[] seats;
    [SerializeField] Spot[] spots;
    [SerializeField] Worker[] women;
    [SerializeField] Worker[] men;

    [Header("The secretary, who is always here")]
    [SerializeField] Worker secretary;
    [SerializeField] Transform secretaryPost;
    [SerializeField] Seat receptionSeat;
    [SerializeField] Printer printer;

    [Header("The boss's office")]
    [SerializeField] Seat[] waitingSeats;
    [SerializeField] Seat frontSeat;
    [SerializeField] Transform guestSpot;
    [SerializeField] CoffeeMachine coffeeMachine;
    [SerializeField] SnackRound biscuits;
    [SerializeField] CupPlace bossCup;

    [Header("The snack room")]
    [SerializeField] Seat[] cafeSeats;

    [Header("Meeting")]
    [SerializeField] Transform meetingTable;
    [SerializeField] Transform meetingScreen;
    [SerializeField] Transform hostSpot;
    [SerializeField] float patience = 45f;

    readonly Dictionary<string, Worker> employees = new Dictionary<string, Worker>();
    readonly List<Worker> workers = new List<Worker>();
    readonly Dictionary<Worker, Worker> looks = new Dictionary<Worker, Worker>();
    readonly List<AgentInfo> standby = new List<AgentInfo>();

    public IReadOnlyList<Worker> Workers => workers;
    public Worker Secretary => secretary;
    public IEnumerable<Worker> Everyone => workers.Prepend(secretary);
    public OfficeServer Server => server;
    public Transform GuestSpot => guestSpot;
    public CoffeeMachine CoffeeMachine => coffeeMachine;
    public SnackRound Biscuits => biscuits;
    public CompanyKept Company { get; private set; }
    public CupPlace BossCup => bossCup;
    public int WithoutSeat => standby.Count;
    public bool Connected => feed.Connected;

    // The meeting: who is speaking, what they show, and how far it is.
    public bool Meeting { get; private set; }
    public Worker Speaker { get; private set; }
    public string Slide { get; private set; } = "";         // lines: a title, then the points
    public string Summary { get; private set; } = "";       // lines: the whole meeting in a few points
    public IReadOnlyDictionary<string, string> Brief => brief;  // by name: what each of them had to say, in one line
    readonly Dictionary<string, string> brief = new Dictionary<string, string>();
    public string Actions { get; private set; } = "";       // lines: who does what next
    public string[] Agenda { get; private set; } = Array.Empty<string>();   // names, in order
    public int Turns => Agenda.Length;
    public int TurnsDone { get; private set; }
    public Transform HostSpot => hostSpot;
    public Seat ReceptionSeat => receptionSeat;
    public Printer Printer => printer;
    public bool Presenting { get; private set; }            // somebody shows the boss something on the big screen

    // lines: a title, then what they say about it. Nobody: they are done.
    public void Present(Worker who, string[] lines)
    {
        if (!Meeting)
        {
            Presenting = who != null;
            Speaker = who;
            Slide = who != null ? string.Join("\n", lines.Take(5).Select((line, i) => StatusText.Short(line.Trim(), i == 0 ? 40 : 58))) : "";
        }
    }

    public void Tell(string words) => Noticed?.Invoke(words);

    // True when nobody else stands there or is about to.
    public bool IsFree(Vector3 place, Worker me) =>
        Everyone.All(w => w == me || Flat(w.transform.position - place) > 0.6f && (w.Goal == null || Flat(w.Goal.Value - place) > 0.6f));

    static float Flat(Vector3 way) => new Vector2(way.x, way.z).magnitude;
    public Vector3 ScreenPoint => meetingScreen.position;
    public event Action<string, string> MeetingHeard;       // name, words

    public event Action<Worker> NeedsBoss;

    // The boss and an employee talked. True when it was the boss who spoke.
    public event Action<Worker, bool, string> Talked;

    // The English for something the boss or an employee said in another language.
    public event Action<Worker, bool, string> Translated;

    // Something was written in the company chat.
    public event Action<AgentMessage> Posted;
    public event Action<AgentMessage> Spoken;

    // Something the boss should know, wherever he is.
    public event Action<string> Noticed;

    void Start()
    {
        gameObject.AddComponent<OfficeSocial>().Initialize(this);
        gameObject.AddComponent<PersonalSpace>().Initialize(this);
        gameObject.AddComponent<Greeting>().Initialize(this);
        gameObject.AddComponent<OfficeCharts>().Initialize(this);
        gameObject.AddComponent<RainWatchers>().Initialize(this);
        gameObject.AddComponent<DeskCards>().Initialize(this);
        Company = gameObject.AddComponent<CompanyKept>();
        foreach (var item in transform.root.GetComponentsInChildren<Transform>(true))
        {
            if (item.name != "Whiteboard") continue;
            var parent = item.parent;
            while (parent != null && !parent.name.StartsWith("Work Room ")) parent = parent.parent;
            if (parent != null)
            {
                var studio = parent.name.EndsWith("A") ? "A" : "B";
                item.gameObject.AddComponent<StudioBrief>().Initialize(this, studio);
            }
        }
        secretary.Begin(new AgentInfo { id = "secretary", name = "Vicky", role = "Executive Secretary", look = "female", state = "idle", activity = "ready", seat = "front" },
            null, secretaryPost, elevator, this, true);
    }

    BossController boss;
    float nextLook;
    float nextGreeting;
    readonly Dictionary<string, float> greetedAt = new Dictionary<string, float>();
    readonly HashSet<string> close = new HashSet<string>();
    readonly HashSet<string> ready = new HashSet<string>();

    // People notice the boss, the way people do: a nod from further away, and a few words of
    // their own when the boss comes up to them. Their agent decides what those words are.
    void Update()
    {
        if (boss == null)
        {
            boss = FindFirstObjectByType<BossController>();
            return;
        }
        if (!Connected || Meeting || Time.time < nextLook)
        {
            return;
        }
        nextLook = Time.time + 0.4f;
        var view = Camera.main.transform;
        Worker closest = null;
        var nearest = 3f;
        foreach (var worker in Everyone)
        {
            var id = worker.Info.id;
            var toward = worker.HeadPosition - view.position;
            var range = toward.magnitude;
            if (range > 6.5f)
            {
                close.Remove(id);
                ready.Remove(id);
                continue;
            }
            if (close.Contains(id) || boss.Busy || worker.Info.talking || worker.IsDown || worker.Info.where.Length > 0 || worker.Info.partner.Length > 0
                || Vector3.Dot(view.forward, toward.normalized) < 0.35f || Hidden(view.position, worker))
            {
                continue;
            }
            var recently = greetedAt.TryGetValue(id, out var last) && Time.time < last + 150f;
            if (!ready.Contains(id))
            {
                ready.Add(id);
                if (recently)
                {
                    worker.Glance(view.position, 1.6f);
                    worker.Express("nod");
                }
                else if (range < 5f)
                {
                    server.Meet(id, true);
                }
            }
            if (!recently && range < nearest)
            {
                closest = worker;
                nearest = range;
            }
        }
        if (closest != null && Time.time > nextGreeting)
        {
            close.Add(closest.Info.id);
            greetedAt[closest.Info.id] = Time.time;
            nextGreeting = Time.time + 12f;
            closest.Glance(view.position, 4f);
            server.Meet(closest.Info.id, false);
        }
    }

    // The boss has just talked with them, so there is no need to say hello again.
    public void Met(Worker worker) => greetedAt[worker.Info.id] = Time.time;

    static bool Hidden(Vector3 from, Worker worker)
    {
        return Physics.Linecast(from, worker.HeadPosition, out var hit, ~0, QueryTriggerInteraction.Ignore)
            && !hit.transform.IsChildOf(worker.transform) && hit.collider.GetComponentInParent<BossController>() == null;
    }

    // The boss attacks somebody: their agent reacts, and so does whoever saw it.
    public void Attacked(Worker victim, string with)
    {
        greetedAt[victim.Info.id] = Time.time;
        var saw = Everyone.Where(w => w != victim && !w.IsDown && (w.HeadPosition - victim.HeadPosition).sqrMagnitude < 81f
            && !Physics.Linecast(w.HeadPosition, victim.HeadPosition, 1, QueryTriggerInteraction.Ignore))
            .OrderBy(w => (w.HeadPosition - victim.HeadPosition).sqrMagnitude).ToArray();
        if (with == "bat" || with == "gun" || with == "miss")
        {
            foreach (var witness in saw)
            {
                witness.Startle(victim.HeadPosition);
            }
        }
        server.Hit(victim.Info.id, with, saw.Select(w => w.Info.id).ToArray());
    }

    // They leave whatever they were using.
    public void Forget(Worker worker)
    {
        foreach (var spot in spots)
        {
            if (spot.Occupant == worker)
            {
                spot.Occupant = null;
            }
        }
        coffeeMachine.Release(worker);
    }

    void OnEnable() => feed.MessageReceived += OnMessage;
    void OnDisable() => feed.MessageReceived -= OnMessage;

    // Anyone in the office by id, or null.
    public Worker Find(string id)
    {
        return id == secretary.Info.id ? secretary : employees.TryGetValue(id, out var worker) ? worker : null;
    }

    // A free place on the sofas in the boss's office, or null when they are full.
    public Seat WaitingSeat(Worker guest) =>
        Claim(waitingSeats.FirstOrDefault(s => s.Occupant == guest) ?? waitingSeats.FirstOrDefault(s => s.Occupant == null && !BossSitsIn(s)), guest);

    // The free chair in the snack room that is nearest to the boss, or null when they are all taken.
    public Seat CafeSeat(Worker guest, Vector3 near) =>
        Claim(cafeSeats.Where(s => s.Occupant == null && !BossSitsIn(s)).OrderBy(s => (s.transform.position - near).sqrMagnitude).FirstOrDefault(), guest);

    // The chair right in front of the boss's desk, or null while somebody else is still in it.
    public Seat FrontSeat(Worker guest) => FrontIsFree(guest) ? Claim(frontSeat, guest) : null;

    public bool FrontIsFree(Worker guest) => (frontSeat.Occupant == null || frontSeat.Occupant == guest) && !BossSitsIn(frontSeat);

    static Seat Claim(Seat place, Worker guest)
    {
        if (place != null)
        {
            place.Take(guest);
        }
        return place;
    }

    static bool BossSitsIn(Seat place)
    {
        var apart = Camera.main.transform.position - place.transform.position;
        return new Vector2(apart.x, apart.z).magnitude < 0.45f;
    }

    // The nearest free place for a break of this kind.
    public Spot NearestSpot(string activity, Vector3 from) =>
        spots.Where(s => s.Activity == activity).OrderBy(s => (s.transform.position - from).sqrMagnitude).FirstOrDefault();

    public Spot FindSpot(string activity, Vector3 from)
    {
        return spots.Where(s => s.Activity == activity && s.Occupant == null)
            .OrderBy(s => (s.transform.position - from).sqrMagnitude).FirstOrDefault();
    }

    void OnMessage(AgentMessage message)
    {
        switch (message.type)
        {
            case "snapshot":
                // Sent on every (re)connect: whoever is missing has gone home.
                var present = new HashSet<string>(message.agents.Select(a => a.id));
                foreach (var id in employees.Keys.Where(id => !present.Contains(id)).ToArray())
                {
                    Farewell(id);
                }
                standby.RemoveAll(a => !present.Contains(a.id));
                foreach (var agent in message.agents)
                {
                    Refresh(agent, true);
                }
                break;
            case "update":
                foreach (var agent in message.agents)
                {
                    Refresh(agent, false);
                }
                break;
            case "leave":
                foreach (var agent in message.agents)
                {
                    standby.RemoveAll(a => a.id == agent.id);
                    if (employees.TryGetValue(agent.id, out var leaver))
                    {
                        leaver.Apply(agent);
                    }
                    Farewell(agent.id);
                }
                break;
            case "chat":
                Spoken?.Invoke(message);
                var speaker = message.agents.Length > 0 ? Find(message.agents[0].id) : null;
                if (speaker == null)
                {
                    break;
                }
                if (message.@event == "boss")
                {
                    speaker.Greet();
                    Talked?.Invoke(speaker, true, message.say);
                    break;
                }
                speaker.Apply(message.agents[0]);
                speaker.Express(message.agents[0].gesture);
                switch (message.@event)
                {
                    case "ouch":
                    case "aside":
                        speaker.Say(message.say);
                        break;
                    case "meeting":
                        Speaker = speaker;
                        speaker.Say(message.say);
                        MeetingHeard?.Invoke(speaker.Name, message.say);
                        break;
                    default:
                        if (message.to == "boss")
                        {
                            speaker.Chat(message.say);
                        }
                        else
                        {
                            speaker.TalkTo(Find(message.to), message.say);
                        }
                        break;
                }
                if (message.to == "boss")
                {
                    Met(speaker);
                    Talked?.Invoke(speaker, false, message.say);
                }
                break;
            case "clock":
                OfficeTime.Set(message.minutes, message.rate);
                OfficeTime.Rain = message.rain;
                break;
            case "notice":
                Noticed?.Invoke(message.say);
                break;
            case "translated":
                Translated?.Invoke(message.agents.Length > 0 ? Find(message.agents[0].id) : null, message.@event == "boss", message.say);
                break;
            case "message":
                Posted?.Invoke(message);
                break;
            case "meeting":
                switch (message.@event)
                {
                    case "call": CallMeeting(string.IsNullOrEmpty(message.say) ? null : message.say.Split('\n')); break;
                    case "leave" when message.agents.Length > 0: Find(message.agents[0].id)?.EndMeeting(); break;
                    case "end": EndMeeting(); break;
                    case "agenda": Agenda = message.say.Split('\n'); break;
                    case "turn":
                        Speaker = message.agents.Length > 0 ? Find(message.agents[0].id) : null;
                        TurnsDone = int.TryParse(message.say, out var turn) ? turn - 1 : TurnsDone;
                        Slide = "";
                        break;
                    case "slide": Slide = message.say; break;
                    case "brief" when message.agents.Length > 0: brief[message.agents[0].name] = message.say; break;
                    case "summary": Summary = message.say; break;
                    case "minutes":
                        Slide = "";
                        TurnsDone = Turns;
                        Actions = message.say;
                        break;
                    case "boss_said": MeetingHeard?.Invoke("You", message.say); break;
                }
                break;
        }
    }

    void Refresh(AgentInfo agent, bool alreadyHere)
    {
        if (agent.id == secretary.Info.id)
        {
            secretary.Apply(agent);
            return;
        }
        if (employees.TryGetValue(agent.id, out var worker))
        {
            var before = worker.Info.state;
            worker.Apply(agent);
            if (agent.state != before && (agent.state == "waiting" || agent.state == "error"))
            {
                NeedsBoss?.Invoke(worker);
            }
        }
        else if (agent.state != "leaving")
        {
            Welcome(agent, alreadyHere);
        }
    }

    // Everyone in the office comes to the meeting table, and work waits. Returns how many.
    // Everybody, or only these people.
    public int CallMeeting(string[] only = null)
    {
        var called = 0;
        foreach (var worker in workers)
        {
            var chair = seats.FirstOrDefault(s => !s.IsDesk && s.Occupant == null);
            if (chair != null && worker.CanMeet && (only == null || only.Contains(worker.Info.id)))
            {
                worker.Meet(chair);
                called++;
            }
        }
        if (called > 0)
        {
            Presenting = false;
            Speaker = null;
            Slide = Actions = Summary = "";
            brief.Clear();
            Agenda = Array.Empty<string>();
            TurnsDone = 0;
            Meeting = true;
            StopAllCoroutines();
            StartCoroutine(HoldMeeting());
        }
        return called;
    }

    // Reports start once everyone sits down and the boss is there to hear them.
    IEnumerator HoldMeeting()
    {
        var latest = Time.time + patience;
        while (Time.time < latest && workers.Any(w => w.InMeeting && !w.AtMeeting) || AtTheTable < 2 && Time.time < latest + 30f)
        {
            yield return null;
        }
        var view = Camera.main.transform;
        if (!InRoom(view.position))
        {
            Noticed?.Invoke("Everyone is in the meeting room, waiting for you.");
        }
        while (!InRoom(view.position))
        {
            yield return null;
        }
        yield return new WaitForSeconds(1.5f);
        server.Meeting(workers.Where(w => w.InMeeting).Select(w => w.Info.id).ToArray());
    }

    public int AtTheTable => workers.Count(w => w.AtMeeting);

    bool InRoom(Vector3 point)
    {
        var to = meetingTable.InverseTransformPoint(point);
        return Mathf.Abs(to.x) < 5.8f && Mathf.Abs(to.z) < 4.4f;
    }

    public void EndMeeting()
    {
        if (Meeting)
        {
            StopAllCoroutines();
            server.Meeting(Array.Empty<string>());
        }
        Meeting = false;
        Speaker = null;
        foreach (var worker in workers)
        {
            worker.EndMeeting();
        }
    }

    void Welcome(AgentInfo agent, bool alreadyHere)
    {
        // The server knows whose desk is whose. Without a desk, the meeting room will do.
        var seat = seats.FirstOrDefault(s => s.Occupant == null && s.Code == agent.seat)
            ?? seats.FirstOrDefault(s => s.Occupant == null);
        if (seat == null)
        {
            standby.RemoveAll(a => a.id == agent.id);
            standby.Add(agent);
            return;
        }

        var look = Cast(agent.name, agent.look);
        var worker = Instantiate(look, elevator.Inside, elevator.transform.rotation, transform);
        worker.name = agent.name;
        looks[worker] = look;
        employees[agent.id] = worker;
        workers.Add(worker);
        worker.Left += OnLeft;
        worker.Begin(agent, seat, null, elevator, this, alreadyHere);
    }

    // The same name always gets the same face when it is free, and nobody shares
    // one until everyone is taken.
    Worker Cast(string employee, string gender)
    {
        var first = gender == "male" ? men : women;
        var second = first == men ? women : men;
        var hash = 17;
        foreach (var letter in employee)
        {
            hash = hash * 31 + letter;
        }
        foreach (var group in new[] { first, second })
        {
            for (var i = 0; i < group.Length; i++)
            {
                var look = group[(Mathf.Abs(hash) + i) % group.Length];
                if (!looks.ContainsValue(look))
                {
                    return look;
                }
            }
        }
        return first[Mathf.Abs(hash) % first.Length];
    }

    void Farewell(string id)
    {
        if (employees.Remove(id, out var worker))
        {
            workers.Remove(worker);
            worker.Leave();
        }
    }

    void OnLeft(Worker worker)
    {
        looks.Remove(worker);
        Destroy(worker.gameObject);
        if (standby.Count > 0)
        {
            var next = standby[0];
            standby.RemoveAt(0);
            Welcome(next, false);
        }
    }
}
