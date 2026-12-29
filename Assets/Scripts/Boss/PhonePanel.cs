using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// The boss's own phone. P takes it out anywhere: every group and person in the company
// chat, also people at home, and what is going on in the office besides work.
public class PhonePanel : MonoBehaviour
{
    [SerializeField] BossController boss;
    [SerializeField] OfficeFloor floor;
    [SerializeField] OfficeServer server;
    [SerializeField] CompanyChat company;
    [SerializeField] CanvasGroup group;
    [SerializeField] RectTransform phone;
    [SerializeField] AudioSource sound;
    [SerializeField] AudioClip buzz;
    [SerializeField] TMP_Text time;
    [SerializeField] TMP_Text title;
    [SerializeField] TMP_Text about;
    [SerializeField] Button back;
    [SerializeField] Button chatsTab;
    [SerializeField] Button lifeTab;
    [SerializeField] TMP_Text chatsLabel;
    [SerializeField] Button away;

    [Header("Pages")]
    [SerializeField] CanvasGroup listPage;
    [SerializeField] ListRow row;
    [SerializeField] CanvasGroup talkPage;
    [SerializeField] ChatLog log;
    [SerializeField] TMP_InputField words;
    [SerializeField] Button send;
    [SerializeField] CanvasGroup lifePage;
    [SerializeField] TMP_Text life;
    [SerializeField] Button cameraTab;
    [SerializeField] CanvasGroup photoPage;
    [SerializeField] RawImage photo;
    [SerializeField] Button shutter;
    [SerializeField] PhonePhoto lens;

    [Header("While it is in the pocket")]
    [SerializeField] CanvasGroup pocket;
    [SerializeField] TMP_Text pocketLabel;

    const float Below = -960f;      // out of sight

    readonly List<ListRow> rows = new List<ListRow>();
    PersonInfo[] staff = System.Array.Empty<PersonInfo>();
    InputAction key;
    string room = "";       // the open chat, or nothing
    bool onLife;
    bool onCamera;
    string shown = "";
    string news = "";       // the chat of the last message that made it buzz
    float newsUntil;
    float waitUntil;        // somebody is probably typing an answer
    float nextLook;
    float up;

    void Awake()
    {
        row.gameObject.SetActive(false);
        key = new InputAction("Phone", InputActionType.Button, "<Keyboard>/p");
    }

    void OnDestroy() => key.Dispose();

    void OnEnable()
    {
        key.Enable();
        boss.PhoneChanged += OnPhone;
        company.Changed += Write;
        floor.Posted += OnPosted;
        back.onClick.AddListener(OnBack);
        chatsTab.onClick.AddListener(OnBack);
        lifeTab.onClick.AddListener(OnLife);
        cameraTab.onClick.AddListener(OnCamera);
        shutter.onClick.AddListener(lens.Take);
        lens.Taken += Write;
        away.onClick.AddListener(OnAway);
        send.onClick.AddListener(OnSend);
        words.onSubmit.AddListener(OnSubmit);
        OnPhone(false);
    }

    void OnDisable()
    {
        key.Disable();
        boss.PhoneChanged -= OnPhone;
        company.Changed -= Write;
        floor.Posted -= OnPosted;
        back.onClick.RemoveListener(OnBack);
        chatsTab.onClick.RemoveListener(OnBack);
        lifeTab.onClick.RemoveListener(OnLife);
        cameraTab.onClick.RemoveListener(OnCamera);
        shutter.onClick.RemoveListener(lens.Take);
        lens.Taken -= Write;
        away.onClick.RemoveListener(OnAway);
        send.onClick.RemoveListener(OnSend);
        words.onSubmit.RemoveListener(OnSubmit);
    }

    // Only a private message makes it buzz; the groups just count up.
    void OnPosted(AgentMessage message)
    {
        if (message.@event == "direct" && message.to == "boss" && !(boss.PhoneOut && room == message.room))
        {
            news = message.room;
            newsUntil = Time.unscaledTime + 9f;
            sound.PlayOneShot(buzz);
        }
    }

    void OnPhone(bool open)
    {
        group.interactable = open;
        group.blocksRaycasts = open;
        if (!open)
        {
            words.DeactivateInputField();
            return;
        }
        if (Time.unscaledTime < newsUntil)
        {
            room = news;
            onLife = onCamera = false;
        }
        newsUntil = 0f;
        shown = "";
        nextLook = 0f;
        company.Load();
        Write();
    }

    void OnAway() => boss.TakeOutPhone(false);

    void OnCamera()
    {
        room = "";
        onLife = false;
        onCamera = true;
        Write();
    }

    void OnBack()
    {
        room = "";
        onLife = onCamera = false;
        Write();
    }

    void OnLife()
    {
        room = "";
        onLife = true;
        onCamera = false;
        nextLook = 0f;
        Write();
    }

    void OnChat(string id)
    {
        room = company.Find(id)?.id ?? id;
        shown = "";
        waitUntil = 0f;
        Write();
        words.ActivateInputField();
    }

    void Update()
    {
        if (key.WasPressedThisFrame() && !boss.Busy)
        {
            boss.TakeOutPhone(true);
        }
        up = Mathf.MoveTowards(up, boss.PhoneOut ? 1f : 0f, Time.unscaledDeltaTime * 4f);
        var eased = Mathf.SmoothStep(0f, 1f, up);
        group.alpha = up > 0f ? 1f : 0f;
        phone.gameObject.SetActive(up > 0f);
        phone.anchoredPosition = new Vector2(phone.anchoredPosition.x, Mathf.Lerp(Below, 40f, eased));
        var fresh = Time.unscaledTime < newsUntil;
        phone.localRotation = Quaternion.Euler(0f, 0f, (1f - eased) * -8f);
        pocket.alpha = Mathf.MoveTowards(pocket.alpha, !boss.Busy && (company.Unread > 0 || fresh) ? 1f : 0f, Time.unscaledDeltaTime * 5f);
        pocketLabel.text = fresh ? "<b>P</b>  Read the message" : $"<b>P</b>  Phone   <color=#D9822B>{company.Unread}</color>";
        if (!boss.PhoneOut)
        {
            return;
        }
        time.text = OfficeTime.Words;
        if (Time.unscaledTime > nextLook)
        {
            nextLook = float.MaxValue;
            Look();
        }
        if (waitUntil > 0f && Time.unscaledTime > waitUntil)
        {
            waitUntil = 0f;
            log.Wait(false);
        }
    }

    // Who works here, also at home, and what is going on.
    async void Look()
    {
        var people = await server.People();
        var going = await server.Life();
        if (this == null)
        {
            return;
        }
        nextLook = Time.unscaledTime + 5f;
        staff = people ?? staff;
        if (going != null)
        {
            var text = new StringBuilder();
            foreach (var one in going)
            {
                text.Append($"<size=78%><color=#646D75>{one.day}</color></size>\n<noparse>{one.text}</noparse>\n\n");
            }
            var minds = staff.Where(p => p.want.Length > 0).ToArray();
            if (minds.Length > 0)
            {
                text.Append("<b>On their minds today</b>\n\n");
                foreach (var person in minds)
                {
                    text.Append($"<b>{person.name}</b>\n<noparse>{char.ToUpper(person.want[0])}{person.want.Substring(1)}</noparse>\n\n");
                }
            }
            life.text = text.Length > 0 ? text.ToString() : "Nothing special so far. Give them a little time.";
        }
        Write();
    }

    void Write()
    {
        if (!boss.PhoneOut)
        {
            return;
        }
        var talking = room.Length > 0;
        Page(listPage, !talking && !onLife && !onCamera);
        Page(talkPage, talking);
        Page(lifePage, onLife);
        Page(photoPage, onCamera);
        back.gameObject.SetActive(talking);
        chatsTab.interactable = onLife || onCamera || talking;
        cameraTab.interactable = !onCamera;
        lifeTab.interactable = !onLife;
        chatsLabel.text = company.Unread > 0 ? $"Chats  <color=#D9822B>{company.Unread}</color>" : "Chats";
        if (onCamera)
        {
            title.text = "Camera";
            about.text = lens.Count > 0 ? "Saved in Photos" : "Takes a picture of what you see";
            photo.enabled = lens.Last != null;
            photo.texture = lens.Last;
            if (lens.Last != null)
            {
                photo.GetComponent<AspectRatioFitter>().aspectRatio = lens.Last.width / (float)lens.Last.height;
            }
        }
        else if (onLife)
        {
            title.text = "Office Life";
            about.text = "What people are up to besides work";
        }
        else if (talking)
        {
            WriteTalk();
        }
        else
        {
            title.text = "Chats";
            about.text = $"{staff.Count(p => p.state != "home")} in the office, {staff.Count(p => p.state == "home")} at home";
            WriteList();
        }
    }

    static void Page(CanvasGroup page, bool visible)
    {
        page.alpha = visible ? 1f : 0f;
        page.interactable = visible;
        page.blocksRaycasts = visible;
    }

    void WriteList()
    {
        var index = 0;
        var rooms = company.Rooms ?? System.Array.Empty<ChatRoom>();
        foreach (var chat in rooms.OrderBy(r => r.id == "all" ? 0 : 1).ThenByDescending(CompanyChat.Last))
        {
            var last = chat.messages.Length > 0 ? chat.messages[^1] : null;
            var from = last == null || chat.kind == "direct" && last.who != "boss" ? "" : last.who == "boss" ? "You: " : last.name + ": ";
            Row(index++).Show(chat.id, chat.name, last != null ? $"<noparse>{from}{StatusText.Short(last.text, 36)}</noparse>" : "No messages yet",
                company.IsNew(chat) ? "<color=#D9822B>\u25CF</color>" : "", false);
        }
        foreach (var person in staff.Where(p => rooms.All(r => r.person != p.id)))
        {
            Row(index++).Show(person.id, person.name, person.state == "home" ? "At home" : person.role, "", false);
        }
        for (var i = index; i < rows.Count; i++)
        {
            rows[i].gameObject.SetActive(false);
        }
    }

    ListRow Row(int index)
    {
        if (index == rows.Count)
        {
            var added = Instantiate(row, row.transform.parent);
            added.Clicked += OnChat;
            rows.Add(added);
        }
        return rows[index];
    }

    void WriteTalk()
    {
        var chat = company.Find(room);
        room = chat?.id ?? room;
        var person = staff.FirstOrDefault(p => p.id == (chat != null ? chat.person : room));
        title.text = chat?.name ?? person?.name ?? "";
        about.text = person != null ? person.state == "home" ? "At home" : StatusText.Marked(person) : chat != null ? string.Join(", ", chat.members) : "";
        var lines = chat?.messages ?? System.Array.Empty<ChatLine>();
        if (chat != null)
        {
            company.Read(chat);
        }
        var before = shown;
        CompanyChat.Write(log, room, lines, ref shown);
        if (shown != before && waitUntil > 0f)
        {
            // The dots stay until somebody else has written.
            var waiting = lines.Length == 0 || lines[^1].who == "boss";
            waitUntil = waiting ? waitUntil : 0f;
            log.Wait(waiting);
        }
    }

    void OnSubmit(string typed) => OnSend();

    async void OnSend()
    {
        var typed = words.text.Trim();
        if (typed.Length == 0 || room.Length == 0)
        {
            return;
        }
        words.text = "";
        words.ActivateInputField();
        waitUntil = Time.unscaledTime + 25f;
        var problem = await company.Send(room, typed);
        if (this != null && problem.Length > 0)
        {
            // Not delivered: give the words back, so nothing has to be retyped.
            waitUntil = 0f;
            words.text = typed;
            about.text = $"<color=#D9822B>{problem}</color>";
        }
    }
}
