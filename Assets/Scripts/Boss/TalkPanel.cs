using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// The conversation with an employee. What the boss types goes to that employee's
// own Claude agent, and the answer comes back through the office feed.
public class TalkPanel : MonoBehaviour
{
    [SerializeField] BossController boss;
    [SerializeField] OfficeFloor floor;
    [SerializeField] OfficeServer server;
    [SerializeField] CanvasGroup group;
    [SerializeField] TMP_Text initial;
    [SerializeField] TMP_Text heading;
    [SerializeField] TMP_Text role;
    [SerializeField] TMP_Text state;
    [SerializeField] TMP_Text thought;
    [SerializeField] ChatLog log;
    [SerializeField] LiveScreen screen;
    [SerializeField] TMP_InputField words;
    [SerializeField] Button send;
    [SerializeField] Button doing;
    [SerializeField] Button progress;
    [SerializeField] Button stuck;
    [SerializeField] Button stop;
    [SerializeField] Button goHome;
    [SerializeField] Button office;
    [SerializeField] Button coffee;
    [SerializeField] Button close;
    [SerializeField] TMP_Text doingLabel;
    [SerializeField] TMP_Text progressLabel;
    [SerializeField] TMP_Text stuckLabel;
    [SerializeField] TMP_Text officeLabel;
    [SerializeField] TMP_Text stopLabel;

    Worker worker;
    float nextState;
    float nextListen;
    float joinedAt;     // when they agreed to have a coffee together, during this conversation
    float shown;
    Vector2 place;

    void Awake() => place = ((RectTransform)transform).anchoredPosition;

    void OnEnable()
    {
        boss.ConversationChanged += OnConversation;
        floor.Talked += OnTalked;
        floor.Translated += OnTranslated;
        doing.onClick.AddListener(OnDoing);
        progress.onClick.AddListener(OnProgress);
        stuck.onClick.AddListener(OnStuck);
        send.onClick.AddListener(OnSend);
        words.onSubmit.AddListener(OnSubmit);
        stop.onClick.AddListener(OnStop);
        goHome.onClick.AddListener(OnGoHome);
        office.onClick.AddListener(OnOffice);
        coffee.onClick.AddListener(OnCoffee);
        close.onClick.AddListener(boss.StopTalking);
        Open(false);
    }

    void OnDisable()
    {
        boss.ConversationChanged -= OnConversation;
        floor.Talked -= OnTalked;
        floor.Translated -= OnTranslated;
        doing.onClick.RemoveListener(OnDoing);
        progress.onClick.RemoveListener(OnProgress);
        stuck.onClick.RemoveListener(OnStuck);
        send.onClick.RemoveListener(OnSend);
        words.onSubmit.RemoveListener(OnSubmit);
        stop.onClick.RemoveListener(OnStop);
        goHome.onClick.RemoveListener(OnGoHome);
        office.onClick.RemoveListener(OnOffice);
        coffee.onClick.RemoveListener(OnCoffee);
        close.onClick.RemoveListener(boss.StopTalking);
    }

    void Open(bool open)
    {
        group.interactable = open;
        group.blocksRaycasts = open;
    }

    async void OnConversation(Worker partner)
    {
        worker = partner;
        Open(partner != null);
        log.Clear();
        screen.Show(partner != null ? partner.Info.id : "", partner != null ? partner.Info.name : "");
        if (partner == null)
        {
            return;
        }
        words.text = "";
        nextState = 0f;
        nextListen = 0f;
        joinedAt = partner.Info.activity == "join" ? float.PositiveInfinity : 0f;
        initial.text = partner.Info.name.Length > 0 ? partner.Info.name[..1] : "";
        // The secretary takes orders. Everyone else answers questions about their work.
        doingLabel.text = partner.IsSecretary ? "Coffee, please" : "What's up?";
        progressLabel.text = partner.IsSecretary ? "Call a meeting" : "How far along?";
        stuckLabel.text = partner.IsSecretary ? "Who's busy?" : "Stuck?";
        goHome.gameObject.SetActive(!partner.IsSecretary);
        var before = await server.Conversation(partner.Info.id);
        if (this == null || worker != partner)
        {
            return;
        }
        // Anything said while the history was loading is already part of it.
        log.Clear();
        foreach (var line in before)
        {
            Write(line.who == "boss", line.text);
        }
        if (boss.OnPhone)
        {
            Write(false, "Front desk, Vicky speaking.");
        }
        else if (partner.Line.Length == 0)
        {
            server.Meet(partner.Info.id, false);    // people say hello first
        }
        floor.Met(partner);
        words.ActivateInputField();
    }

    void OnTalked(Worker who, bool byBoss, string said)
    {
        if (who == worker)
        {
            Write(byBoss, said);
        }
    }

    // Only English is shown in the office, so whatever was said in Chinese appears a moment later.
    void OnTranslated(Worker who, bool byBoss, string said)
    {
        if (who == worker)
        {
            log.Fill(byBoss, said);
        }
    }

    void OnDoing() => Say(worker.IsSecretary ? "Could you bring me a coffee, please?" : "What are you up to?");
    void OnProgress() => Say(worker.IsSecretary ? "Please call everyone to the meeting room." : "How far along are you?");
    void OnStuck() => Say(worker.IsSecretary ? "Who's busy right now, and who's free?" : "Are you stuck on anything?");

    // Into the office first, where they wait on the sofa, then over to the desk, then back to work.
    void OnOffice()
    {
        var info = worker.Info;
        _ = Answer(info.where == "desk" ? server.SendBack(info.id) : info.where == "office" ? server.CallOver(info.id) : server.CallIn(info.id));
    }

    void OnCoffee() => _ = Answer(server.GoForCoffee(worker.Info.id));
    void OnStop() => _ = Answer(worker.Info.where == "office" ? server.SendBack(worker.Info.id) : server.Stop(worker.Info.id));
    void OnGoHome() => _ = Answer(server.Dismiss(worker.Info.id));
    void OnSubmit(string typed) => OnSend();

    async Task Answer(Task<string> request)
    {
        var asked = worker;
        var said = await request;
        if (this != null && worker == asked && asked != null && said.Length > 0)
        {
            Write(false, said);
        }
    }

    void OnSend()
    {
        var typed = words.text.Trim();
        if (typed.Length > 0)
        {
            words.text = "";
            Say(typed);
        }
    }

    async void Say(string typed)
    {
        var asked = worker;
        // Both sides of the conversation come back through the feed.
        var problem = await server.Talk(asked.Info.id, typed);
        if (this == null || worker != asked)
        {
            return;
        }
        if (problem.Length > 0)
        {
            log.Wait(false);
            // Not delivered: give the words back, so nothing has to be retyped.
            Write(false, problem);
            words.text = typed;
        }
        words.ActivateInputField();
    }

    void Write(bool byBoss, string said)
    {
        log.Add(byBoss, "", said);
        log.Wait(byBoss);
    }

    void Update()
    {
        shown = Mathf.MoveTowards(shown, worker != null ? 1f : 0f, Time.unscaledDeltaTime * 4.5f);
        group.alpha = shown;
        var slide = 1f - Mathf.Pow(1f - shown, 3f);
        ((RectTransform)transform).anchoredPosition = place + Vector2.right * (60f * (1f - slide));
        if (boss.Partner == null)
        {
            return;
        }
        if (worker == null)
        {
            boss.StopTalking();     // they left the building in the middle of it
            return;
        }
        if (joinedAt == 0f && worker.Info.activity == "join" && worker.Info.state == "idle")
        {
            joinedAt = Time.unscaledTime;
        }
        if (joinedAt > 0f && Time.unscaledTime > joinedAt + 2.8f && words.text.Length == 0)
        {
            boss.StopTalking();     // off to the snack room
            return;
        }
        if (Time.unscaledTime >= nextListen)
        {
            nextListen = Time.unscaledTime + 15f;
            server.Did(worker.Info.id, "listen");
        }
        if (Time.unscaledTime >= nextState)
        {
            nextState = Time.unscaledTime + 0.3f;
            var info = worker.Info;
            officeLabel.text = info.where == "desk" ? "Back to work" : info.where == "office" ? "Sit with me" : "My office";
            stopLabel.text = info.where == "office" ? "Back to work" : "Stop";
            heading.text = info.name;
            role.text = info.role;
            thought.text = info.thought.Length > 0 ? $"<i>Thinks: <noparse>{StatusText.Short(info.thought, 130)}</noparse></i>" : "";
            thought.gameObject.SetActive(info.thought.Length > 0);
            state.text = StatusText.Marked(info) + (info.task.Length > 0 && info.state != "idle" ? $"   <noparse>{StatusText.Short(info.task, 44)}</noparse>" : "");
        }
    }
}
