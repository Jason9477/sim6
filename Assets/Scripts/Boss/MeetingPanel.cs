using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// The meeting, for the boss: who speaks, what was said, and a line to say something.
// T opens that line. The slides are on the wall screen.
public class MeetingPanel : MonoBehaviour
{
    [SerializeField] BossController boss;
    [SerializeField] OfficeFloor floor;
    [SerializeField] OfficeServer server;
    [SerializeField] CanvasGroup group;
    [SerializeField] TMP_Text heading;
    [SerializeField] TMP_Text progress;
    [SerializeField] ChatLog log;
    [SerializeField] TMP_Text hint;
    [SerializeField] CanvasGroup writing;
    [SerializeField] TMP_InputField words;
    [SerializeField] Button send;
    [SerializeField] Button end;

    InputActionMap keys;
    InputAction speak;
    InputAction leave;
    bool was;
    float nextText;

    void Awake()
    {
        keys = new InputActionMap("Meeting");
        speak = keys.AddAction("Speak", InputActionType.Button, "<Keyboard>/t");
        leave = keys.AddAction("Leave", InputActionType.Button, "<Keyboard>/escape");
    }

    void OnEnable()
    {
        keys.Enable();
        floor.MeetingHeard += OnHeard;
        send.onClick.AddListener(OnSend);
        end.onClick.AddListener(OnEnd);
        words.onSubmit.AddListener(OnSubmit);
        Write(false);
    }

    void OnDisable()
    {
        keys.Disable();
        floor.MeetingHeard -= OnHeard;
        send.onClick.RemoveListener(OnSend);
        end.onClick.RemoveListener(OnEnd);
        words.onSubmit.RemoveListener(OnSubmit);
    }

    void OnDestroy() => keys.Dispose();

    void OnHeard(string who, string said) => log.Add(who == "You", who == "You" ? "" : who, said);
    void OnSubmit(string typed) => OnSend();

    void OnEnd()
    {
        Write(false);
        floor.EndMeeting();
    }

    void Write(bool on)
    {
        if (boss.MeetingTyping != on)
        {
            boss.SetMeetingTyping(on);
        }
        writing.alpha = on ? 1f : 0f;
        group.interactable = on;
        group.blocksRaycasts = on;
        hint.gameObject.SetActive(!on);
        if (on)
        {
            words.text = "";
            words.ActivateInputField();
        }
    }

    async void OnSend()
    {
        var typed = words.text.Trim();
        if (typed.Length == 0)
        {
            return;
        }
        words.text = "";
        var problem = await server.MeetingSay(typed);
        if (this == null)
        {
            return;
        }
        if (problem.Length > 0)
        {
            words.text = typed;
            log.Add(false, "", problem);
            return;
        }
        Write(false);
    }

    void Update()
    {
        if (floor.Meeting != was)
        {
            was = floor.Meeting;
            if (was)
            {
                log.Clear();
                log.Add(false, "", "Everybody is on the way to the table.");
            }
            else
            {
                Write(false);
            }
        }
        group.alpha = Mathf.MoveTowards(group.alpha, was && !boss.Paused && !boss.AtComputer && boss.Partner == null ? 1f : 0f, Time.unscaledDeltaTime * 5f);
        if (!was)
        {
            return;
        }
        if (!boss.Busy && speak.WasPressedThisFrame())
        {
            Write(true);
        }
        else if (boss.MeetingTyping && leave.WasPressedThisFrame())
        {
            Write(false);
        }
        if (Time.unscaledTime < nextText)
        {
            return;
        }
        nextText = Time.unscaledTime + 0.3f;
        heading.text = floor.Speaker != null ? floor.Speaker.Name : "Meeting";
        progress.text = floor.Turns == 0 ? $"{floor.AtTheTable} at the table"
            : floor.TurnsDone >= floor.Turns ? "Next steps are on the screen" : $"Update {floor.TurnsDone + 1} of {floor.Turns}";
    }
}
