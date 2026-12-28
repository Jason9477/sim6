using UnityEngine;

// Opens by itself for employees. The boss opens and closes it with F. It swings away
// from whoever opened it, and closes once nobody is near.
public class Door : Usable
{
    [SerializeField] LayerMask people;
    [SerializeField] float width = 0.92f;
    [SerializeField] float reach = 1.15f;
    [SerializeField] float openAngle = 88f;
    [SerializeField] float seconds = 0.55f;
    [SerializeField] AudioSource sound;

    readonly Collider[] found = new Collider[6];
    Collider shape;
    Quaternion closed;
    float angle;
    float target;
    float speed;
    float nextLook;
    bool heldByBoss;

    Vector3 Middle => transform.position + transform.parent.rotation * closed * new Vector3(width / 2f, 1f, 0f);

    void Awake()
    {
        shape = GetComponent<Collider>();
        closed = transform.localRotation;
    }

    public override string Prompt(BossController boss) => target == 0f ? "Open" : "Close";

    public override void Use(BossController boss)
    {
        heldByBoss = target == 0f;
        if (heldByBoss)
        {
            Open(boss.transform.position);
        }
        else
        {
            target = 0f;
        }
    }

    void Update()
    {
        if (Time.time >= nextLook)
        {
            nextLook = Time.time + 0.1f;
            Look();
        }
        angle = Mathf.SmoothDamp(angle, target, ref speed, seconds * 0.4f);
        transform.localRotation = closed * Quaternion.Euler(0f, angle, 0f);
        // A closed door stops the boss. A moving or open one never pushes anybody.
        shape.isTrigger = Mathf.Abs(angle) > 3f;
    }

    void Look()
    {
        var count = Physics.OverlapSphereNonAlloc(Middle, reach * 2.2f, found, people);
        var keep = false;
        for (var i = 0; i < count; i++)
        {
            var to = found[i].transform.position - Middle;
            to.y = 0f;
            if (found[i].TryGetComponent<BossController>(out _))
            {
                keep |= heldByBoss || to.magnitude < 0.85f && target != 0f;
            }
            else if (to.magnitude < reach)
            {
                keep = true;
                if (target == 0f)
                {
                    Open(found[i].transform.position);
                }
            }
        }
        if (!keep)
        {
            heldByBoss = false;
            target = 0f;
        }
    }

    void Open(Vector3 from)
    {
        var side = Vector3.Dot(from - Middle, transform.parent.rotation * closed * Vector3.forward);
        target = side > 0f ? openAngle : -openAngle;
        if (sound != null)
        {
            sound.pitch = Random.Range(0.94f, 1.06f);
            sound.Play();
        }
    }
}
