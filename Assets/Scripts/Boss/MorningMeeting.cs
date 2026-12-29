using UnityEngine;
using UnityEngine.InputSystem;

// At half past nine office time, once a day, the boss is asked about a morning meeting.
// Only the M key calls it, and only within thirty seconds of the question.
public class MorningMeeting : MonoBehaviour
{
    const float AskAt = 9.5f;       // office hour when the question comes
    const float Wait = 30f;         // seconds the boss has to press M
    const int DayMinutes = 24 * 60;

    [SerializeField] OfficeFloor floor;

    InputAction key;
    int askedOn = -1;
    float askedAt = float.NegativeInfinity;

    void OnEnable()
    {
        key = new InputAction("Morning meeting", InputActionType.Button, "<Keyboard>/m");
        key.Enable();
    }

    void OnDisable()
    {
        key.Disable();
        key.Dispose();
    }

    void Update()
    {
        var day = (int)(OfficeTime.Minutes / DayMinutes);
        if (floor.Connected && askedOn != day && OfficeTime.Hour >= AskAt && !floor.Meeting)
        {
            askedOn = day;
            askedAt = Time.time;
            floor.Tell("Morning meeting? Press M to call everybody.");
            return;
        }
        if (Time.time < askedAt + Wait && !floor.Meeting && key.WasPressedThisFrame())
        {
            askedAt = float.NegativeInfinity;
            floor.CallMeeting();
        }
    }
}
