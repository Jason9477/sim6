using UnityEngine;
using UnityEngine.InputSystem;

// The boss crumples a sheet and throws it: into a bin, or at somebody.
public class BossPaper : MonoBehaviour
{
    const float Reach = 9f;
    const float Gap = 0.7f;

    [SerializeField] BossController boss;
    [SerializeField] OfficeServer server;
    [SerializeField] PaperBall ball;
    [SerializeField] LayerMask people;
    [SerializeField] LayerMask blocks;

    [SerializeField] AudioSource sound;
    [SerializeField] AudioClip drop;
    [SerializeField] OfficeFloor floor;

    BinShot bins;
    InputAction key;
    float next;

    void OnEnable()
    {
        if (bins == null)
        {
            bins = gameObject.AddComponent<BinShot>();
            bins.Scored += OnScored;
        }
        key = new InputAction("Throw paper", InputActionType.Button, "<Keyboard>/4");
        key.Enable();
    }

    void OnDisable()
    {
        key.Disable();
        key.Dispose();
    }

    void Update()
    {
        if (key.WasPressedThisFrame() && Time.time > next && !boss.HandsFull && !boss.Busy && !boss.Choosing)
        {
            Throw();
        }
    }

    void OnScored(int inARow)
    {
        if (inARow > 0)
        {
            sound.PlayOneShot(drop);
            floor.Tell(inARow == 1 ? "In the bin!" : $"In the bin! {inARow} in a row.");
        }
    }

    public void Throw()
    {
        next = Time.time + Gap;
        var from = transform.position + transform.right * 0.18f + transform.forward * 0.3f - transform.up * 0.1f;
        var to = transform.position + transform.forward * Reach;
        if (Physics.Raycast(transform.position, transform.forward, out var hit, Reach, people | blocks, QueryTriggerInteraction.Ignore))
        {
            to = hit.point + transform.forward * 0.1f;
        }
        else
        {
            to.y = PaperBall.Radius;
        }
        var paper = Instantiate(ball, from, Random.rotation);
        paper.gameObject.SetActive(true);
        paper.Hit += worker =>
        {
            worker.Glance(transform.position, 4f);
            server.Touch(worker.Info.id, "paper");
            worker.GetComponent<ThrowBack>().Hit(transform, ball);
        };
        bins.Watch(paper);
        paper.Throw(to, Mathf.Max(0.35f, Vector3.Distance(from, to) / 9f));
    }
}
