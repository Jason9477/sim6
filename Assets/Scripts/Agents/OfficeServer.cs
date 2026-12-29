using System;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

// Everything the boss can ask of agent-office/server.py on this computer:
// talking, quick questions, stopping, hiring, going home, and pictures of screens.
public class OfficeServer : MonoBehaviour
{
    const string Offline = "The office server is not running. Start it with: python3 server.py";
    const string Missing = "They are not here right now.";

    [Serializable]
    class Request
    {
        public string id = "";
        public string text = "";
        public string room = "";
        public string where = "";
        public string what = "";
        public string with = "";
        public string pace = "";
        public string until = "";
        public string kind = "";
        public string[] ids = Array.Empty<string>();
        public string[] saw = Array.Empty<string>();
        public bool all;
        public bool near;
    }

    [Serializable]
    class History
    {
        public TalkLine[] lines = Array.Empty<TalkLine>();
    }

    [Serializable]
    class Rooms
    {
        public ChatRoom[] rooms = Array.Empty<ChatRoom>();
    }

    [Serializable]
    class LifeLines
    {
        public LifeLine[] lines = Array.Empty<LifeLine>();
    }

    [Serializable]
    class Staff
    {
        public PersonInfo[] people = Array.Empty<PersonInfo>();
    }

    [Serializable]
    class Reply
    {
        public string say = "";
    }

    [SerializeField] int port = 8787;

    HttpClient client;

    int Port => int.TryParse(Environment.GetEnvironmentVariable("OFFICE_SERVER_PORT"), out var value)
        && value > 0 && value <= 65535 ? value : port;
    public string FeedAddress => $"ws://127.0.0.1:{Port}/ws?game";

    void Awake()
    {
        client = new HttpClient { BaseAddress = new Uri($"http://127.0.0.1:{Port}"), Timeout = TimeSpan.FromSeconds(20) };
    }

    void OnDestroy()
    {
        client.Dispose();
    }

    // The boss comes up to somebody, who may say something first. near: only getting closer.
    public void Meet(string id, bool near) => _ = Send("/meet", new Request { id = id, near = near });

    // with: bat, gun, aim, miss or swing. saw: the ids of those who were close enough to see it.
    public void Hit(string id, string with, string[] saw) => _ = Send("/hit", new Request { id = id, with = with, saw = saw });

    // what: high five, handshake, fist bump, pat, hug, praise or scold.
    public void Touch(string id, string what) => _ = Send("/touch", new Request { id = id, what = what });

    // Has them walk along with the boss, until they are sent back.
    public Task<string> Follow(string id) => Send("/call", new Request { id = id, where = "follow" });

    // Has somebody who went home come back to work.
    public Task<string> CallToWork(string id) => Send("/call", new Request { id = id, where = "work" });

    // Lets the time in the office jump ahead. until: morning or evening.
    public Task<string> SkipTo(string until) => Send("/clock", new Request { until = until });

    // Everybody who works here, also those at home, or null when offline.
    public async Task<PersonInfo[]> People()
    {
        try
        {
            using var response = await client.GetAsync("/people");
            if (response.StatusCode == HttpStatusCode.OK)
            {
                return JsonUtility.FromJson<Staff>($"{{\"people\":{await response.Content.ReadAsStringAsync()}}}").people;
            }
        }
        catch (Exception e) when (e is HttpRequestException || e is OperationCanceledException || e is ObjectDisposedException || e is ArgumentException)
        {
            // Offline: the panel keeps what it has.
        }
        return null;
    }

    // Says something to this employee's own Claude agent, which uses the boss's Claude
    // plan. The answer comes through the feed. Returns what went wrong, or "".
    public async Task<string> Talk(string id, string words)
    {
        var said = await Send("/talk", new Request { id = id, text = words });
        return said == Offline || said == Missing ? said : "";
    }

    // Everything the boss and this employee said to each other so far.
    public async Task<TalkLine[]> Conversation(string id)
    {
        try
        {
            using var response = await client.GetAsync("/talk?id=" + Uri.EscapeDataString(id));
            if (response.StatusCode == HttpStatusCode.OK)
            {
                return JsonUtility.FromJson<History>($"{{\"lines\":{await response.Content.ReadAsStringAsync()}}}").lines;
            }
        }
        catch (Exception e) when (e is HttpRequestException || e is OperationCanceledException || e is ObjectDisposedException || e is ArgumentException)
        {
            // Offline: start with an empty conversation.
        }
        return Array.Empty<TalkLine>();
    }

    // Everything in the company chat that the boss can read, or null when offline.
    public async Task<ChatRoom[]> Chats()
    {
        try
        {
            using var response = await client.GetAsync("/rooms");
            if (response.StatusCode == HttpStatusCode.OK)
            {
                return JsonUtility.FromJson<Rooms>($"{{\"rooms\":{await response.Content.ReadAsStringAsync()}}}").rooms;
            }
        }
        catch (Exception e) when (e is HttpRequestException || e is OperationCanceledException || e is ObjectDisposedException || e is ArgumentException)
        {
            // Offline: the panel keeps what it has.
        }
        return null;
    }

    // What goes on in the office besides work, the newest first, or null when offline.
    // The figures of every team, or null when the server is off.
    public async Task<ChartInfo[]> Charts()
    {
        try
        {
            using var response = await client.GetAsync("/charts");
            if (response.StatusCode == HttpStatusCode.OK)
            {
                return JsonUtility.FromJson<ChartInfos>($"{{\"charts\":{await response.Content.ReadAsStringAsync()}}}").charts;
            }
        }
        catch (Exception e) when (e is HttpRequestException || e is OperationCanceledException || e is ObjectDisposedException || e is ArgumentException)
        {
            // Offline: the screens keep what they have.
        }
        return null;
    }

    public async Task<LifeLine[]> Life() => (await Read<LifeLines>("/life", "lines"))?.lines;
    public async Task<LifeLine[]> Board() => (await Read<LifeLines>("/board", "lines"))?.lines;     // with today's markets
    public async Task<CardInfo[]> Cards() => (await Read<CardInfos>("/cards", "cards"))?.cards;

    // A list from the server, or null while it cannot be reached: whoever shows it keeps what it has.
    async Task<T> Read<T>(string path, string field) where T : class
    {
        try
        {
            using var response = await client.GetAsync(path);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                return JsonUtility.FromJson<T>($"{{\"{field}\":{await response.Content.ReadAsStringAsync()}}}");
            }
        }
        catch (Exception e) when (e is HttpRequestException || e is OperationCanceledException || e is ObjectDisposedException || e is ArgumentException)
        {
        }
        return null;
    }

    public Task<string> MeetingSay(string words) => Send("/meeting-say", new Request { text = words });
    // Two people pass each other. "" when they stop for a chat.
    public Task<string> Passing(string first, string second) =>
        Send("/passing", new Request { ids = new[] { first, second } });

    public Task<string> Nearby(string first, string second) =>
        Send("/nearby", new Request { ids = new[] { first, second } });

    // Writes in the company chat. room: a room's id, or an employee's id. Returns what went wrong, or "".
    public async Task<string> Write(string room, string words)
    {
        var said = await Send("/message", new Request { room = room, text = words });
        return said == Offline || said == Missing ? said : "";
    }

    // Asks someone into the boss's office, where they wait on the sofa.
    public Task<string> CallIn(string id) => Send("/call", new Request { id = id, where = "office" });

    // Has them sit down right in front of the boss. Whoever sat there goes back to work.
    public Task<string> CallOver(string id) => Send("/call", new Request { id = id, where = "desk" });

    public Task<string> GoForCoffee(string id) => Send("/call", new Request { id = id, where = "coffee" });

    public Task<string> SendBack(string id) => Send("/call", new Request { id = id });

    // Tells the server that an employee has done or reached something: in, serve, visit or coffee.
    public void Did(string id, string what) => _ = Send("/did", new Request { id = id, what = what });

    // Who is at the meeting table. They report one by one. Nobody: the meeting is over.
    public void Meeting(string[] ids) => _ = Send("/meeting", new Request { ids = ids });

    public Task<string> Stop(string id) => Send("/stop", new Request { id = id });

    public Task<string> Dismiss(string id) => Send("/dismiss", new Request { id = id });

    public Task<string> DismissAll() => Send("/dismiss", new Request { all = true });

    // A JPEG of this employee's monitor, or null when there is none to show.
    // first: the boss is looking at this one, so it goes before the screens in the background.
    public async Task<byte[]> Picture(string id, bool first = false)
    {
        try
        {
            using var response = await client.GetAsync("/screen?id=" + Uri.EscapeDataString(id) + (first ? "&first=1" : ""));
            return response.StatusCode == HttpStatusCode.OK ? await response.Content.ReadAsByteArrayAsync() : null;
        }
        catch (Exception e) when (e is HttpRequestException || e is OperationCanceledException || e is ObjectDisposedException)
        {
            return null;
        }
    }

    async Task<string> Send(string path, Request request)
    {
        try
        {
            using var body = new StringContent(JsonUtility.ToJson(request), Encoding.UTF8, "application/json");
            using var response = await client.PostAsync(path, body);
            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return Missing;
            }
            var reply = JsonUtility.FromJson<Reply>(await response.Content.ReadAsStringAsync());
            return reply != null ? reply.say : Offline;
        }
        catch (Exception e) when (e is HttpRequestException || e is OperationCanceledException || e is ObjectDisposedException || e is ArgumentException)
        {
            return Offline;
        }
    }
}
