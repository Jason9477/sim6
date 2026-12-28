using TMPro;
using UnityEngine;

// A place to sit: a desk, a chair at the meeting table, or a guest chair in the
// boss's office. +Z points at the table. Guest chairs have no screen or keyboard.
public class Seat : MonoBehaviour
{
    [SerializeField] string label = "Desk 1";
    [SerializeField] string code = "";
    [SerializeField] bool isDesk = true;
    [SerializeField] Transform chair;
    [SerializeField] Transform keyboard;
    [SerializeField] Transform mouse;
    [SerializeField] Transform gaze;
    [SerializeField] DeskScreen screen;
    [SerializeField] GameObject laptop;
    [SerializeField] TMP_Text nameplate;
    [SerializeField] float pulledIn = -0.56f;
    [SerializeField] float pushedOut = -0.98f;
    [SerializeField] Vector3 approach = new Vector3(-0.62f, 0f, -0.02f);

    float chairTurn;

    public string Label => label;
    public string Code => code;     // A1 to B6 for a desk
    public bool IsDesk => isDesk;
    public Transform Keyboard => keyboard;
    public Transform Mouse => mouse;
    public Transform Gaze => gaze;
    public DeskScreen Screen => screen;
    public GameObject LaptopTemplate => laptop;
    public Worker Occupant { get; private set; }

    // Degrees the chair is swivelled away from the table.
    public float Turn { get; set; }
    public bool CanSwivel => chair != null;
    public Quaternion ChairRotation => transform.rotation * Quaternion.Euler(0f, Turn, 0f);

    // 0 = chair rolled back so someone can sit down, 1 = rolled in to the table.
    public float ChairIn { get; private set; } = 1f;

    public Vector3 ChairPosition => transform.TransformPoint(new Vector3(0f, 0f, Mathf.Lerp(pushedOut, pulledIn, ChairIn)));
    public Vector3 StandPosition => transform.TransformPoint(new Vector3(0f, 0f, pushedOut + 0.36f));
    public Vector3 ApproachPosition => transform.TransformPoint(approach + Vector3.forward * pushedOut);

    void Awake()
    {
        chairTurn = chair != null ? chair.localEulerAngles.y : 0f;
        SetLaptop(false);
        if (nameplate != null)
        {
            nameplate.text = "";
        }
    }

    public void Take(Worker worker)
    {
        Occupant = worker;
        // Meeting laptops arrive with their owners. The seat copy is a placement template.
        SetLaptop(false);
        if (nameplate != null)
        {
            nameplate.font = OfficeFonts.Text;
            nameplate.text = worker.Info.name;
        }
    }

    public void Free()
    {
        Occupant = null;
        Turn = 0f;
        SetLaptop(false);
        if (screen != null)
        {
            screen.TurnOff();
        }
        if (nameplate != null)
        {
            nameplate.text = "";
        }
    }

    public void MoveChair(float amount)
    {
        ChairIn = Mathf.Clamp01(amount);
        if (chair != null)
        {
            chair.SetPositionAndRotation(ChairPosition, Occupant != null ? ChairRotation : transform.rotation * Quaternion.Euler(0f, chairTurn, 0f));
        }
    }

    void SetLaptop(bool open)
    {
        if (laptop != null)
        {
            laptop.SetActive(open);
        }
    }
}
