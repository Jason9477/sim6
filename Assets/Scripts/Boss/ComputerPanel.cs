using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// What is on the boss's own computer. One page shows what everybody is doing, with a
// live view of their screen. The other is the company chat: groups and private messages.
public class ComputerPanel : MonoBehaviour
{
    const float PictureEvery = 1.2f;

    [SerializeField] BossController boss;
    [SerializeField] OfficeFloor floor;
    [SerializeField] OfficeServer server;
    [SerializeField] OfficeComputer computer;
    [SerializeField] CanvasGroup group;
    [SerializeField] Button peopleTab;
    [SerializeField] Button chatTab;
    [SerializeField] TMP_Text chatTabLabel;
    [SerializeField] Button close;

    [Header("Everyone")]
    [SerializeField] CanvasGroup peoplePage;
    [SerializeField] ListRow personRow;
    [SerializeField] TMP_Text personName;
    [SerializeField] TMP_Text personState;
    [SerializeField] RawImage screen;
    [SerializeField] TMP_Text noScreen;
    [SerializeField] Button message;
    [SerializeField] Button callIn;
    [SerializeField] TMP_Text callInLabel;
    [SerializeField] Button stop;
    [SerializeField] TMP_Text stopLabel;
    [SerializeField] Button goHome;
    [SerializeField] Button hire;
    [SerializeField] Button meeting;
    [SerializeField] TMP_Text meetingLabel;
    [SerializeField] TMP_Text answer;

    [Header("Company chat")]
    [SerializeField] CanvasGroup chatPage;
    [SerializeField] ListRow roomRow;
    [SerializeField] TMP_Text roomName;
    [SerializeField] TMP_Text roomMembers;
    [SerializeField] ChatLog log;
    [SerializeField] TMP_InputField words;
    [SerializeField] Button send;

    readonly List<ListRow> people = new List<ListRow>();
    readonly List<ListRow> chats = new List<ListRow>();
    readonly Dictionary<string, double> read = new Dictionary<string, double>();
    ChatRoom[] rooms;
    Texture2D picture;
    string person = "secretary";
    string room = "all";        // a room's id, or an employee's id before the first private message
    bool onChat;
    bool loading;
    float nextWrite;
    float nextPicture;
    float loadAt;
    string shown = "";

    void Awake()
    {
        picture = new Texture2D(2, 2);
        personRow.gameObject.SetActive(false);
        roomRow.gameObject.SetActive(false);
    }

    void OnDestroy() => Destroy(picture);

    void OnEnable()
    {
        boss.ComputerChanged += OnComputer;
        floor.Posted += OnPosted;
        floor.Talked += OnTalked;
        floor.Translated += OnTalked;
        peopleTab.onClick.AddListener(OnPeopleTab);
        chatTab.onClick.AddListener(OnChatTab);
        close.onClick.AddListener(OnClose);
        message.onClick.AddListener(OnMessage);
        callIn.onClick.AddListener(OnCallIn);
        stop.onClick.AddListener(OnStop);
        goHome.onClick.AddListener(OnGoHome);
        hire.onClick.AddListener(OnHire);
        meeting.onClick.AddListener(OnMeeting);
        send.onClick.AddListener(OnSend);
        words.onSubmit.AddListener(OnSubmit);
        OnComputer(false);
    }

    void OnDisable()
    {
        boss.ComputerChanged -= OnComputer;
        floor.Posted -= OnPosted;
        floor.Talked -= OnTalked;
        floor.Translated -= OnTalked;
        peopleTab.onClick.RemoveListener(OnPeopleTab);
        chatTab.onClick.RemoveListener(OnChatTab);
        close.onClick.RemoveListener(OnClose);
        message.onClick.RemoveListener(OnMessage);
        callIn.onClick.RemoveListener(OnCallIn);
        stop.onClick.RemoveListener(OnStop);
        goHome.onClick.RemoveListener(OnGoHome);
        hire.onClick.RemoveListener(OnHire);
        meeting.onClick.RemoveListener(OnMeeting);
        send.onClick.RemoveListener(OnSend);
        words.onSubmit.RemoveListener(OnSubmit);
    }

    void OnComputer(bool open)
    {
        group.interactable = open;
        group.blocksRaycasts = open;
        answer.text = "";
        nextWrite = 0f;
        nextPicture = 0f;
        if (open)
        {
            Load();
        }
        Turn(onChat);
    }

    void OnClose() => boss.OpenComputer(false);
    void OnPeopleTab() => Turn(false);
    void OnChatTab() => Turn(true);

    void Turn(bool chat)
    {
        onChat = chat;
        Page(peoplePage, !chat);
        Page(chatPage, chat);
        peopleTab.interactable = chat;
        chatTab.interactable = !chat;
        nextWrite = 0f;
        if (chat)
        {
            shown = "";
            WriteRoom();
        }
    }

    static void Page(CanvasGroup page, bool visible)
    {
        page.alpha = visible ? 1f : 0f;
        page.interactable = visible;
        page.blocksRaycasts = visible;
    }

    void Update()
    {
        group.alpha = Mathf.MoveTowards(group.alpha, boss.AtComputer ? 1f : 0f, Time.unscaledDeltaTime * 7f);
        if (rooms == null && floor.Connected && loadAt == 0f)
        {
            loadAt = Time.unscaledTime + 1f;
        }
        if (loadAt > 0f && Time.unscaledTime > loadAt)
        {
            Load();
        }
        if (!boss.AtComputer)
        {
            return;
        }
        if (Time.unscaledTime > nextWrite)
        {
            nextWrite = Time.unscaledTime + 0.3f;
            WritePeople();
            WriteChats();
        }
        if (!onChat && Time.unscaledTime > nextPicture)
        {
            nextPicture = float.MaxValue;
            ShowScreen(person);
        }
    }

    // ---- Everyone

    void WritePeople()
    {
        var index = 0;
        foreach (var worker in floor.Everyone)
        {
            var info = worker.Info;
            Row(people, personRow, index++, OnPerson).Show(info.id, info.name, worker.SeatName,
                StatusText.Marked(info), info.id == person);
        }
        Hide(people, index);

        var chosen = floor.Find(person);
        if (chosen == null)
        {
            person = floor.Secretary.Info.id;
            return;
        }
        var who = chosen.Info;
        personName.text = $"{who.name}  <size=62%><color=#646D75>{who.role}</color></size>";
        personState.text = StatusText.Marked(who)
            + (who.task.Length > 0 ? $"   <noparse>{StatusText.Short(who.task, 80)}</noparse>" : "");
        callInLabel.text = who.where == "desk" ? "Back to work" : who.where == "office" ? "Call over" : "Call in";
        stopLabel.text = who.where == "office" ? "Back to work" : "Stop";
        meetingLabel.text = floor.Meeting ? "End the Meeting" : "Call a Meeting";
        goHome.interactable = !chosen.IsSecretary;
    }

    void OnPerson(string id)
    {
        person = id;
        answer.text = "";
        screen.enabled = false;
        noScreen.text = "Connecting to this computer";
        nextWrite = 0f;
        nextPicture = 0f;
    }

    async void ShowScreen(string id)
    {
        var jpeg = await server.Picture(id, true);
        if (this == null)
        {
            return;
        }
        nextPicture = id == person ? Time.unscaledTime + PictureEvery : 0f;
        if (id != person)
        {
            return;
        }
        if (jpeg != null && picture.LoadImage(jpeg))
        {
            screen.texture = picture;
            screen.enabled = true;
            noScreen.text = "";
        }
        else if (!screen.enabled)
        {
            noScreen.text = "This screen cannot be shown";
        }
    }

    void OnMessage()
    {
        room = rooms?.FirstOrDefault(r => r.kind == "direct" && r.person == person)?.id ?? person;
        Turn(true);
        words.ActivateInputField();
    }

    // Into the office first, then over to the desk, then back to work.
    void OnCallIn()
    {
        var where = floor.Find(person).Info.where;
        Answer(where == "desk" ? server.SendBack(person) : where == "office" ? server.CallOver(person) : server.CallIn(person));
    }

    void OnStop() => Answer(floor.Find(person).Info.where == "office" ? server.SendBack(person) : server.Stop(person));
    void OnGoHome() => Answer(server.Dismiss(person));
    void OnHire() => Answer(server.Hire());

    void OnMeeting()
    {
        if (floor.Meeting)
        {
            floor.EndMeeting();
            answer.text = "The meeting is over.";
            return;
        }
        var called = floor.CallMeeting();
        answer.text = called > 0 ? $"{called} on their way to the meeting room." : "Nobody is free for a meeting right now.";
    }

    async void Answer(Task<string> request)
    {
        answer.text = "\u2026\u2026";
        var said = await request;
        if (this != null)
        {
            answer.text = said;
        }
    }

    // ---- Company chat

    void OnPosted(AgentMessage posted) => Soon();
    void OnTalked(Worker who, bool byBoss, string said) => Soon();
    void Soon() => loadAt = loadAt > 0f ? loadAt : Time.unscaledTime + 0.15f;

    async void Load()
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
        var first = rooms == null;
        rooms = now;
        // A first private message turns an employee into a room.
        room = rooms.FirstOrDefault(r => r.kind == "direct" && r.person == room)?.id ?? room;
        foreach (var chat in rooms)
        {
            // Whatever was there before the game started is not news.
            if (first)
            {
                read[chat.id] = Last(chat);
            }
        }
        nextWrite = 0f;
        WriteRoom();
        CountUnread();
    }

    static double Last(ChatRoom chat) => chat.messages.Length > 0 ? chat.messages[^1].at : 0;

    bool IsNew(ChatRoom chat)
    {
        return chat.messages.Length > 0 && chat.messages[^1].who != "boss" && Last(chat) > (read.TryGetValue(chat.id, out var at) ? at : 0);
    }

    void CountUnread()
    {
        computer.Unread = rooms.Count(IsNew);
        chatTabLabel.text = computer.Unread > 0 ? $"Company Chat  <color=#D9822B>{computer.Unread}</color>" : "Company Chat";
    }

    void WriteChats()
    {
        if (rooms == null)
        {
            return;
        }
        var index = 0;
        foreach (var chat in rooms.OrderBy(r => r.kind == "group" ? 0 : 1).ThenByDescending(r => r.kind == "group" ? 0 : Last(r)))
        {
            var last = chat.messages.Length > 0 ? chat.messages[^1] : null;
            Row(chats, roomRow, index++, OnRoom).Show(chat.id, chat.name,
                last != null ? $"<noparse>{last.name}: {StatusText.Short(last.text, 34)}</noparse>" : "No messages yet",
                IsNew(chat) ? "<color=#D9822B>\u25CF</color>" : "", chat.id == room);
        }
        foreach (var worker in floor.Everyone.Where(w => rooms.All(r => r.person != w.Info.id)))
        {
            Row(chats, roomRow, index++, OnRoom).Show(worker.Info.id, worker.Info.name, worker.Info.role, "", worker.Info.id == room);
        }
        Hide(chats, index);
    }

    void OnRoom(string id)
    {
        room = id;
        shown = "";
        nextWrite = 0f;
        WriteRoom();
        words.ActivateInputField();
    }

    void WriteRoom()
    {
        var chat = rooms?.FirstOrDefault(r => r.id == room);
        roomName.text = chat != null ? chat.name : floor.Find(room)?.Info.name ?? "";
        roomMembers.text = chat != null && chat.kind == "group" ? string.Join(", ", chat.members) : "Private message";
        var lines = chat?.messages ?? System.Array.Empty<ChatLine>();
        if (chat != null && onChat && boss.AtComputer)
        {
            read[chat.id] = Last(chat);
        }
        var now = $"{room} {lines.Length} {(lines.Length > 0 ? lines[^1].at : 0)} {lines.Sum(l => l.text.Length)}";
        if (now == shown)
        {
            return;
        }
        shown = now;
        log.Clear();
        foreach (var line in lines)
        {
            var time = System.DateTimeOffset.FromUnixTimeMilliseconds((long)(line.at * 1000)).ToLocalTime().ToString("HH:mm");
            log.Add(line.who == "boss", line.who == "boss" ? time : $"{line.name}   {time}", line.text);
        }
    }

    void OnSubmit(string typed) => OnSend();

    async void OnSend()
    {
        var typed = words.text.Trim();
        if (typed.Length == 0)
        {
            return;
        }
        words.text = "";
        var problem = await server.Write(room, typed);
        if (this == null)
        {
            return;
        }
        if (problem.Length > 0)
        {
            // Not delivered: give the words back, so nothing has to be retyped.
            words.text = typed;
            roomMembers.text = $"<color=#D9822B>{problem}</color>";
        }
        Load();
        words.ActivateInputField();
    }

    // ---- Lists

    static ListRow Row(List<ListRow> list, ListRow template, int index, System.Action<string> clicked)
    {
        if (index == list.Count)
        {
            var row = Instantiate(template, template.transform.parent);
            row.gameObject.SetActive(true);
            row.Clicked += clicked;
            list.Add(row);
        }
        return list[index];
    }

    static void Hide(List<ListRow> list, int from)
    {
        for (var i = from; i < list.Count; i++)
        {
            list[i].gameObject.SetActive(false);
        }
    }
}
