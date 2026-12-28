using UnityEngine;

// Employees arrive and leave by elevator. The doors stay open while anyone is
// in the way.
public class Elevator : Usable
{
    [SerializeField] Transform leftDoor;
    [SerializeField] Transform rightDoor;
    [SerializeField] Transform inside;
    [SerializeField] Transform outside;
    [SerializeField] LayerMask people;
    [SerializeField] AudioSource bell;
    [SerializeField] float slide = 0.58f;
    [SerializeField] float openSeconds = 3f;

    float leftClosed;
    float rightClosed;
    float open;
    float speed;
    float closeAt = float.NegativeInfinity;

    public Vector3 Inside => inside.position;
    public Vector3 Outside => outside.position;
    public bool IsOpen => open > 0.85f;

    public override string Prompt(BossController boss) => IsOpen ? "" : "Call the elevator";

    public override void Use(BossController boss) => Call();

    void Awake()
    {
        leftClosed = leftDoor.localPosition.x;
        rightClosed = rightDoor.localPosition.x;
    }

    public void Call()
    {
        if (Time.time > closeAt && open < 0.2f && bell != null)
        {
            bell.Play();
        }
        closeAt = Time.time + openSeconds;
    }

    void Update()
    {
        if (open > 0.1f && Physics.CheckSphere(transform.position + Vector3.up, 0.75f, people))
        {
            closeAt = Mathf.Max(closeAt, Time.time + 0.8f);
        }
        open = Mathf.SmoothDamp(open, Time.time < closeAt ? 1f : 0f, ref speed, 0.28f);
        leftDoor.localPosition = new Vector3(leftClosed - slide * open, leftDoor.localPosition.y, leftDoor.localPosition.z);
        rightDoor.localPosition = new Vector3(rightClosed + slide * open, rightDoor.localPosition.y, rightDoor.localPosition.z);
    }
}
