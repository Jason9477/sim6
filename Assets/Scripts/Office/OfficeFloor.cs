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

    // Something the boss should know, wherever he is.
    public event Action<string> Noticed;

    void Start()
    {
        secretary.Begin(new AgentInfo { id = "secretary", name = "Vicky", role = "Executive Secretary", look = "female", state = "idle", activity = "ready", seat = "front" },
            null, secretaryPost, elevator, this, true);
    }

    void OnEnable()
    {
        feed.MessageReceived += OnMessage;
    }

    void OnDisable()
    {
        feed.MessageReceived -= OnMessage;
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
