using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Everything drawn over the view: how the office is doing, who you're looking
// at, who needs you, and the menu for managing the office.
public class BossHud : MonoBehaviour
{
    const string VolumeKey = "Volume";

    [SerializeField] BossController boss;
    [SerializeField] OfficeFloor floor;
    [SerializeField] OfficeServer server;

    [Header("In view")]
    [SerializeField] CanvasGroup view;
    [SerializeField] TMP_Text status;
    [SerializeField] Image statusDot;
    [SerializeField] CanvasGroup card;
    [SerializeField] TMP_Text cardName;
    [SerializeField] TMP_Text cardState;
    [SerializeField] TMP_Text cardPrompt;
    [SerializeField] CanvasGroup hint;
    [SerializeField] CanvasGroup toast;
    [SerializeField] TMP_Text toastText;

    [Header("Menu")]
    [SerializeField] CanvasGroup menu;
    [SerializeField] TMP_Text menuAnswer;
    [SerializeField] Button resume;
    [SerializeField] Button callAll;
    [SerializeField] Button skip;
    [SerializeField] TMP_Text skipLabel;
    [SerializeField] Button meeting;
    [SerializeField] TMP_Text meetingLabel;
    [SerializeField] Button everyoneHome;
    [SerializeField] TMP_Text everyoneHomeLabel;
    [SerializeField] Button quit;
    [SerializeField] Slider lookSpeed;
    [SerializeField] Slider volume;

    [Header("Sounds")]
    [SerializeField] AudioSource chime;

    float toastUntil;
    float hintUntil;
    float nextText;
    float confirmUntil;

    void Awake()
    {
        foreach (var label in GetComponentsInChildren<TMP_Text>(true))
        {
            label.font = OfficeFonts.Text;
        }
        card.alpha = 0f;
        toast.alpha = 0f;
        hintUntil = Time.time + 14f;
        AudioListener.volume = PlayerPrefs.GetFloat(VolumeKey, 0.8f);
    }

    void OnEnable()
    {
        boss.PauseChanged += OnPause;
        floor.NeedsBoss += OnNeedsBoss;
        boss.Called += OnCalled;
        floor.Noticed += Notice;
        floor.Posted += OnPosted;
        resume.onClick.AddListener(OnResume);
        callAll.onClick.AddListener(OnCallAll);
        skip.onClick.AddListener(OnSkip);
        meeting.onClick.AddListener(OnMeeting);
        everyoneHome.onClick.AddListener(OnEveryoneHome);
        quit.onClick.AddListener(OnQuit);
        lookSpeed.SetValueWithoutNotify(boss.LookScale);
        volume.SetValueWithoutNotify(AudioListener.volume);
        lookSpeed.onValueChanged.AddListener(boss.SetLookScale);
        volume.onValueChanged.AddListener(OnVolume);
        OnPause(boss.Paused);
    }

    void OnDisable()
    {
        boss.PauseChanged -= OnPause;
        floor.NeedsBoss -= OnNeedsBoss;
        boss.Called -= OnCalled;
        floor.Noticed -= Notice;
        floor.Posted -= OnPosted;
        resume.onClick.RemoveListener(OnResume);
        callAll.onClick.RemoveListener(OnCallAll);
        skip.onClick.RemoveListener(OnSkip);
        meeting.onClick.RemoveListener(OnMeeting);
        everyoneHome.onClick.RemoveListener(OnEveryoneHome);
        quit.onClick.RemoveListener(OnQuit);
        lookSpeed.onValueChanged.RemoveListener(boss.SetLookScale);
        volume.onValueChanged.RemoveListener(OnVolume);
    }

    void OnResume() => boss.SetPaused(false);


    // Everybody who went home comes back to work.
    async void OnCallAll()
    {
        menuAnswer.text = "\u2026\u2026";
        var people = await server.People();
        var called = 0;
        foreach (var person in people ?? System.Array.Empty<PersonInfo>())
        {
            if (person.state == "home")
            {
                await server.CallToWork(person.id);
                called++;
            }
        }
        if (this != null)
        {
            menuAnswer.text = people == null ? "The office server does not answer." : called > 0 ? $"{called} on their way in." : "Everybody is here already.";
        }
    }

    void OnSkip() => Answer(server.SkipTo(IsDay ? "evening" : "morning"));

    static bool IsDay => OfficeTime.Hour >= 7f && OfficeTime.Hour < 18f;

    void OnMeeting()
    {
        if (floor.Meeting)
        {
            floor.EndMeeting();
            menuAnswer.text = "The meeting is over.";
            return;
        }
        var called = floor.CallMeeting();
        menuAnswer.text = called > 0 ? $"{called} on their way to the meeting room." : "Nobody is in for a meeting right now.";
    }

    // Sending everybody home takes a second press, because the office is empty then.
    void OnEveryoneHome()
    {
        if (Time.unscaledTime > confirmUntil)
        {
            confirmUntil = Time.unscaledTime + 4f;
            return;
        }
        confirmUntil = 0f;
        Answer(server.DismissAll());
    }

    async void Answer(Task<string> request)
    {
        menuAnswer.text = "\u2026\u2026";
        var words = await request;
        if (this != null)
        {
            menuAnswer.text = words;
        }
    }

    void OnQuit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void OnVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat(VolumeKey, value);
    }

    void OnPause(bool paused)
    {
        menu.interactable = paused;
        menu.blocksRaycasts = paused;
        menuAnswer.text = "";
        confirmUntil = 0f;
        if (paused)
        {
            resume.Select();
        }
    }

    void OnCalled(Worker worker) => _ = server.CallOver(worker.Info.id);

    void OnNeedsBoss(Worker worker)
    {
        var reason = worker.Info.state == "error" ? " ran into a problem" : " needs your approval";
        Notice($"{worker.Info.name}{reason}   <color=#B9C6CE>{worker.SeatName}</color>");
    }

    // A message in the company chat. Only what is meant for the boss pops up.
    void OnPosted(AgentMessage message)
    {
        if (message.@event == "direct" && message.to == "boss" && !boss.AtComputer && !boss.PhoneOut)
        {
            Notice($"{message.sender}   <color=#D9E2E6><noparse>{StatusText.Short(message.say, 70)}</noparse></color>");
        }
    }

    void Notice(string words)
    {
        toastText.text = words;
        toastUntil = Time.time + 6f;
        chime.Play();
    }

    void Update()
    {
        var inView = !boss.Busy;
        if (Time.unscaledTime >= nextText)
        {
            nextText = Time.unscaledTime + 0.2f;
            WriteStatus();
            WriteCard();
        }
        skipLabel.text = IsDay ? "Skip to the Evening" : "Skip to the Morning";
        meetingLabel.text = floor.Meeting ? "Dismiss Meeting" : "Call a Meeting";
        everyoneHomeLabel.text = Time.unscaledTime < confirmUntil ? "Press Again to Confirm" : "Send Everyone Home";

        Fade(view, inView);
        Fade(card, inView && !(boss.LookingAt != null && boss.LookingAt.Offering) && (boss.LookingAt != null || boss.Thing != null || boss.Sitting != null || boss.HandsFull));
        Fade(toast, Time.time < toastUntil && !boss.Paused);
        Fade(hint, inView && Time.time < hintUntil);
        Fade(menu, boss.Paused);
    }

    static void Fade(CanvasGroup group, bool visible)
    {
        group.alpha = Mathf.MoveTowards(group.alpha, visible ? 1f : 0f, Time.unscaledDeltaTime * 7f);
    }

    void WriteStatus()
    {
        var waiting = 0;
        var idle = 0;
        foreach (var worker in floor.Workers)
        {
            waiting += worker.Info.state == "waiting" ? 1 : 0;
            idle += worker.Info.state == "idle" ? 1 : 0;
        }
        var color = !floor.Connected || waiting > 0 ? "#F0A83C" : "#62C48A";
        ColorUtility.TryParseHtmlString(color, out var parsed);
        statusDot.color = parsed;
        status.text = !floor.Connected ? "Waiting for the office server"
            : $"<b>{OfficeTime.Clock}</b>  {OfficeTime.Day}     {floor.Workers.Count - idle} working   {idle} free" + (waiting > 0 ? $"   <color=#F0A83C>{waiting} need your approval</color>" : "")
              + (floor.WithoutSeat > 0 ? $"   {floor.WithoutSeat} without a desk" : "");
    }

    void WriteCard()
    {
        if (boss.Page != null)
        {
            Card("", "", "Put the page away");
        }
        else if (boss.Thing != null)
        {
            var use = boss.Thing.Prompt(boss);
            Card(boss.Thing.Title, boss.Thing.Detail, use);
        }
        else if (boss.LookingAt != null)
        {
            var info = boss.LookingAt.Info;
            var company = info.state == "idle" ? floor.Company.With(info.id) : "";
            Card($"{info.name}  <size=70%><color=#646D75>{info.role}</color></size>",
                $"{StatusText.Marked(info)}   {StatusText.Short(company.Length > 0 ? company : info.task, 56)}",
                boss.CanTalk ? "Talk      <b>E</b>  High five and more" : boss.CanCall ? "Call over" : "", "Walk closer to talk");
        }
        else if (boss.Sips > 0)
        {
            Card("Coffee", "", "Take a sip");
        }
        else if (boss.Sitting != null)
        {
            Card("", "", "Stand up");
        }
        else if (boss.HasMug)
        {
            Card("Empty Cup", "", "", "Put it down on a table");
        }
        else if (boss.Snack != null)
        {
            Card(boss.Snack.Title, "", boss.Snack.Taste);
        }
    }

    void Card(string name, string state, string use, string otherwise = "")
    {
        cardName.text = name;
        cardState.text = state;
        cardPrompt.text = use.Length > 0 ? $"<b>F</b>  {use}" : otherwise;
        cardName.gameObject.SetActive(name.Length > 0);
        cardState.gameObject.SetActive(state.Length > 0);
        cardPrompt.gameObject.SetActive(cardPrompt.text.Length > 0);
    }
}
