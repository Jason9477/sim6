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

    [Header("The boss's office")]
    [SerializeField] Seat[] waitingSeats;
    [SerializeField] Seat frontSeat;
    [SerializeField] Transform guestSpot;
    [SerializeField] CoffeeMachine coffeeMachine;
    [SerializeField] CupPlace bossCup;

    [Header("The snack room")]
    [SerializeField] Seat[] cafeSeats;

    [Header("Meeting")]
    [SerializeField] Transform meetingTable;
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
    public CupPlace BossCup => bossCup;
    public int WithoutSeat => standby.Count;
    public bool Connected => feed.Connected;
    public bool Meeting { get; private set; }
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
        gameObject.AddComponent<OfficeRoster>().Initialize(this);
        gameObject.AddComponent<OfficeSocial>().Initialize(this);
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
    float nextEncounterScan;
    float nextEncounter;
    readonly Dictionary<string, float> greetedAt = new Dictionary<string, float>();
    readonly HashSet<string> nearby = new HashSet<string>();
    readonly HashSet<string> seenNearby = new HashSet<string>();

    // A passing hello happens once per approach, with time between greetings.
    void Update()
    {
        if (boss == null) boss = FindFirstObjectByType<BossController>();
        if (Meeting && boss != null && !boss.Busy && UnityEngine.InputSystem.Keyboard.current != null
            && UnityEngine.InputSystem.Keyboard.current.tKey.wasPressedThisFrame)
        {
            boss.SetMeetingTyping(true);
            focusMeetingInput = true;
        }
        if (!Meeting && boss != null && boss.MeetingTyping) CloseMeetingInput();
        if (!Connected || Meeting || Time.time < nextEncounterScan || Camera.main == null)
        {
            return;
        }
        nextEncounterScan = Time.time + 0.5f;
        if (boss == null)
        {
            boss = FindFirstObjectByType<BossController>();
        }
        var view = Camera.main.transform;
        seenNearby.Clear();
        Worker closest = null;
        var distance = 3.2f;
        foreach (var worker in Everyone)
        {
            if (worker == null || worker == secretary || worker.Info == null)
            {
                continue;
            }
            var toward = worker.HeadPosition - view.position;
            var range = toward.magnitude;
            if (range > 4.5f)
            {
                continue;
            }
            seenNearby.Add(worker.Info.id);
            if (nearby.Contains(worker.Info.id) || range > distance || Vector3.Dot(view.forward, toward.normalized) < 0.15f
                || worker.Line.Length > 0 || worker.InMeeting || worker.Info.where.Length > 0
                || worker.Info.state == "waiting" || worker.Info.state == "arriving" || worker.Info.state == "leaving")
            {
                continue;
            }
            if (greetedAt.TryGetValue(worker.Info.id, out var last) && Time.time < last + 120f)
            {
                continue;
            }
            if (Physics.Linecast(view.position, worker.HeadPosition, out var hit, ~0, QueryTriggerInteraction.Ignore)
                && !hit.transform.IsChildOf(worker.transform))
            {
                continue;
            }
            closest = worker;
            distance = range;
        }
        nearby.IntersectWith(seenNearby);
        if (closest != null && Time.time >= nextEncounter && boss != null && !boss.Busy)
        {
            nearby.Add(closest.Info.id);
            greetedAt[closest.Info.id] = Time.time;
            nextEncounter = Time.time + 45f;
            closest.Glance(view.position, 3f);
            closest.Say(PassingTalk(closest.Info));
        }
    }

    // These lines are local game dialogue. No server or model is needed.
    static readonly Dictionary<string, string[]> PassingLines = new Dictionary<string, string[]>
    {
        { "Jay", new[] { "Hey boss, how's it going?", "Morning! Looking busy already.", "Hey, what's good?" } },
        { "Tina", new[] { "Hey boss, everything okay?", "Hi! How's your day going?", "Morning, boss." } },
        { "Ryan", new[] { "Hey boss. Had your coffee yet?", "How's your day been?", "Good to see you, boss." } },
        { "Jack", new[] { "Hey boss.", "Long day already, huh?", "How's it going?" } },
        { "Kai", new[] { "Hey boss! How's it going?", "Looking good today!", "Hey! How's your day?" } },
        { "Ken", new[] { "Hey boss.", "Morning.", "All good, boss?" } },
        { "Amy", new[] { "Oh, hey boss!", "Hi! How's your day?", "Hey, good to see you." } },
        { "Claire", new[] { "Hey boss. How's it going?", "Hi, boss.", "Good to see you." } },
        { "Chloe", new[] { "Hey boss!", "How's your day going?", "Hi, boss. All good?" } },
        { "Emma", new[] { "Hey boss! How are you?", "Hi, good to see you!", "Morning, boss!" } },
        { "Mia", new[] { "Hey boss, what's up?", "Hi! Surviving the day?", "Hey, boss!" } },
        { "Sophie", new[] { "Hello, boss. How's your day?", "Hi, boss.", "Good to see you." } }
    };

    readonly Dictionary<string, int> lastLine = new Dictionary<string, int>();

    string PassingTalk(AgentInfo person)
    {
        if (person.state == "working" || person.state == "thinking")
        {
            return person.name == "Ken" || person.name == "Jack" ? "Hey boss." : "Hey boss, working on this.";
        }
        if (!PassingLines.TryGetValue(person.name, out var lines))
        {
            lines = new[] { "Hey boss.", "How's it going?", "Good to see you." };
        }
        var hour = System.DateTime.Now.Hour;
        var previous = lastLine.TryGetValue(person.id, out var last) ? last : -1;
        var choices = new List<int>();
        for (var i = 0; i < lines.Length; i++)
        {
            if (i != previous && (hour < 12 || !lines[i].StartsWith("Morning")))
            {
                choices.Add(i);
            }
        }
        if (choices.Count == 0)
        {
            return "Hey boss.";
        }
        var index = choices[UnityEngine.Random.Range(0, choices.Count)];
        lastLine[person.id] = index;
        return lines[index];
    }

    readonly List<string> meetingLines = new List<string>();
    public IReadOnlyList<string> MeetingLines => meetingLines;
    public string MeetingSpeaker { get; private set; } = "";

    void RecordMeetingPost(AgentMessage message)
    {
        if (!Meeting) return;
        meetingLines.Add("Chat · " + message.sender + ": " + message.say);
        if (meetingLines.Count > 12) meetingLines.RemoveAt(0);
    }

    void RecordMeetingLine(AgentMessage message)
    {
        if (!Meeting || message.@event != "meeting" || message.agents.Length == 0)
        {
            return;
        }
        MeetingSpeaker = message.agents[0].id;
        var person = Find(message.agents[0].id);
        var name = person != null ? person.Info.name : message.agents[0].name;
        meetingLines.Add(name + ": " + message.say);
        if (meetingLines.Count > 12) meetingLines.RemoveAt(0);
    }

    bool focusMeetingInput;
    string meetingInput = "";
    bool sendingMeeting;
    GUIStyle meetingText;

    void CloseMeetingInput()
    {
        if (boss != null) boss.SetMeetingTyping(false);
        meetingInput = "";
        focusMeetingInput = false;
    }

    async void SendMeetingInput()
    {
        var text = meetingInput.Trim();
        if (text.Length == 0 || sendingMeeting) return;
        sendingMeeting = true;
        var result = await server.MeetingSay(text);
        sendingMeeting = false;
        if (this == null) return;
        if (result.Length == 0) CloseMeetingInput();
        else Noticed?.Invoke(result);
    }
    void OnGUI()
    {
        if (!Meeting) return;
        meetingText ??= new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(Screen.height / 55f), wordWrap = true };
        var width = Mathf.Min(Screen.width * 0.46f, 680f);
        var height = Mathf.Min(Screen.height * 0.25f, 260f);
        var box = new Rect(20f, Screen.height - height - 24f, width, height);
        GUI.Box(box, "");
        GUI.Label(new Rect(box.x + 12, box.y + 8, width - 135, 28), "MEETING  •  Live conversation", meetingText);
        if (GUI.Button(new Rect(box.xMax - 120, box.y + 6, 110, 28), "Dismiss"))
        {
            CloseMeetingInput();
            EndMeeting();
            return;
        }
        var lines = meetingLines.Count == 0 ? "Waiting for the first update…" :
            string.Join("\n", meetingLines.Skip(Mathf.Max(0, meetingLines.Count - 3)));
        GUI.Label(new Rect(box.x + 12, box.y + 38, width - 24, height - 82), lines, meetingText);
        if (boss != null && boss.MeetingTyping)
        {
            GUI.SetNextControlName("MeetingInput");
            meetingInput = GUI.TextField(new Rect(box.x + 12, box.yMax - 38, width - 100, 28), meetingInput, 500);
            if (focusMeetingInput)
            {
                GUI.FocusControl("MeetingInput");
                focusMeetingInput = false;
            }
            var e = Event.current;
            if (e.type == EventType.KeyDown && (e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter))
            {
                e.Use();
                SendMeetingInput();
            }
            else if (e.type == EventType.KeyDown && e.keyCode == KeyCode.Escape)
            {
                e.Use();
                CloseMeetingInput();
            }
            if (GUI.Button(new Rect(box.xMax - 78, box.yMax - 38, 66, 28), "Send")) SendMeetingInput();
        }
        else GUI.Label(new Rect(box.x + 12, box.yMax - 32, width - 24, 26), "Press T to speak", meetingText);
    }

    void OnEnable()
    {
        feed.MessageReceived += OnMessage;
        Spoken += RecordMeetingLine;
        Posted += RecordMeetingPost;
    }

    void OnDisable()
    {
        if (boss != null && boss.MeetingTyping) CloseMeetingInput();
        feed.MessageReceived -= OnMessage;
        Spoken -= RecordMeetingLine;
        Posted -= RecordMeetingPost;
    }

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
                if (speaker != null)
                {
                    if (message.@event == "boss" || message.to == "boss")
                    {
                        speaker.Greet();
                        if (message.@event != "boss")
                        {
                            speaker.TalkTo(null, StatusText.Short(message.say, 220));
                        }
                        Talked?.Invoke(speaker, message.@event == "boss", message.say);
                        break;
                    }
                    speaker.TalkTo(Find(message.to), message.say);
                    if (message.@event == "meeting")
                    {
                        foreach (var worker in workers.Where(w => w.InMeeting && w != speaker))
                        {
                            worker.Glance(speaker.HeadPosition, 6f);
                        }
                    }
                }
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
                    case "call": CallMeeting(); break;
                    case "end": EndMeeting(); break;
                    case "reported": Noticed?.Invoke(message.say); break;
                    case "boss_said":
                        meetingLines.Add("Boss: " + message.say);
                        if (meetingLines.Count > 12) meetingLines.RemoveAt(0);
                        MeetingSpeaker = "";
                        break;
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

    // Everyone who is free comes to the meeting table. Returns how many.
    public int CallMeeting()
    {
        var called = 0;
        foreach (var worker in workers)
        {
            var chair = seats.FirstOrDefault(s => !s.IsDesk && s.Occupant == null);
            if (chair != null && worker.CanMeet)
            {
                worker.Meet(chair);
                called++;
            }
        }
        if (called > 0)
        {
            meetingLines.Clear();
            MeetingSpeaker = "";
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
        while (Time.time < latest && workers.Any(w => w.InMeeting && !w.AtMeeting))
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
