using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

// The company chat as the boss sees it. The computer and the phone both show it, so a
// message read on one of them is read on the other too.
public class CompanyChat : MonoBehaviour
{
    [SerializeField] OfficeFloor floor;
    [SerializeField] OfficeServer server;

    readonly Dictionary<string, double> read = new Dictionary<string, double>();
    bool loading;
    float loadAt;

    public ChatRoom[] Rooms { get; private set; }
    public int Unread { get; private set; }
    public event Action Changed;

    void OnEnable()
    {
        floor.Posted += OnPosted;
        floor.Talked += OnTalked;
        floor.Translated += OnTalked;
    }

    void OnDisable()
    {
        floor.Posted -= OnPosted;
        floor.Talked -= OnTalked;
        floor.Translated -= OnTalked;
    }

    void OnPosted(AgentMessage posted) => Soon();
    void OnTalked(Worker who, bool byBoss, string said) => Soon();
    void Soon() => loadAt = loadAt > 0f ? loadAt : Time.unscaledTime + 0.15f;

    void Update()
    {
        if (Rooms == null && floor.Connected && loadAt == 0f)
        {
            loadAt = Time.unscaledTime + 1f;
        }
        if (loadAt > 0f && Time.unscaledTime > loadAt)
        {
            Load();
        }
    }

    public async void Load()
    {
        loadAt = 0f;
        if (loading)
        {
            Soon();
            return;
        }
        loading = true;
        var now = await server.Chats();
        loading = false;
        if (this == null || now == null)
        {
            return;
        }
        var first = Rooms == null;
        Rooms = now;
        foreach (var chat in Rooms)
        {
            // Whatever was there before the game started is not news.
            if (first)
            {
                read[chat.id] = Last(chat);
            }
        }
        Count();
    }

    // A room's id, or an employee's id before the first private message.
    public ChatRoom Find(string id) => Rooms?.FirstOrDefault(r => r.id == id) ?? Rooms?.FirstOrDefault(r => r.kind == "direct" && r.person == id);

    public static double Last(ChatRoom chat) => chat.messages.Length > 0 ? chat.messages[^1].at : 0;

    public bool IsNew(ChatRoom chat) =>
        chat.messages.Length > 0 && chat.messages[^1].who != "boss" && Last(chat) > (read.TryGetValue(chat.id, out var at) ? at : 0);

    // The boss has it open.
    public void Read(ChatRoom chat)
    {
        if (IsNew(chat))
        {
            read[chat.id] = Last(chat);
            Count();
        }
    }

    void Count()
    {
        Unread = Rooms.Count(IsNew);
        Changed?.Invoke();
    }

    // Returns what went wrong, or nothing.
    public async Task<string> Send(string room, string words)
    {
        var chat = Find(room);
        foreach (var worker in floor.Everyone.Where(w => chat != null && chat.kind == "group" ? chat.members.Contains(w.Info.name) : w.Info.id == (chat?.person ?? room)))
        {
            worker.Buzz();
        }
        var problem = await server.Write(room, words);
        if (this != null)
        {
            Load();
        }
        return problem;
    }

    // Fills a conversation, unless it already shows exactly this. shown: what it showed last.
    public static void Write(ChatLog log, string room, ChatLine[] lines, ref string shown)
    {
        var now = $"{room} {lines.Length} {(lines.Length > 0 ? lines[^1].at : 0)} {lines.Sum(l => l.text.Length)}";
        if (now == shown)
        {
            return;
        }
        shown = now;
        log.Clear();
        foreach (var line in lines)
        {
            var time = line.when.Length > 0 ? line.when : DateTimeOffset.FromUnixTimeMilliseconds((long)(line.at * 1000)).ToLocalTime().ToString("HH:mm");
            log.Add(line.who == "boss", line.who == "boss" ? line.read > 0 ? $"{time}   Read by {line.read}" : time : $"{line.name}   {time}", line.text);
        }
    }
}
