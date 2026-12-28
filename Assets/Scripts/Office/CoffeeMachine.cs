using UnityEngine;

// Makes one cup at a time, for the boss or for an employee.
public class CoffeeMachine : Usable
{
    [SerializeField] Transform stand;       // where to stand, facing the machine
    [SerializeField] Transform button;
    [SerializeField] Transform tray;
    [SerializeField] GameObject cup;        // the cup on the tray
    [SerializeField] GameObject stream;
    [SerializeField] AudioSource sound;
    [SerializeField] float seconds = 5f;

    float doneAt;

    public Transform Stand => stand;
    public Vector3 Button => button.position;
    public Vector3 Tray => tray.position;
    public bool Running { get; private set; }
    public bool Ready { get; private set; }

    // The employee who is using it. Others wait for their turn.
    Worker user;

    public override string Detail => Running ? "Making coffee" : Ready ? "Your coffee is ready" : "";

    void Awake()
    {
        cup.SetActive(false);
        stream.SetActive(false);
    }

    public bool Reserve(Worker worker)
    {
        if (user == null && !Running)
        {
            user = worker;
        }
        return user == worker;
    }

    public void Release(Worker worker)
    {
        user = user == worker ? null : user;
    }

    public override string Prompt(BossController boss)
    {
        return Running || user != null ? "" : !Ready ? "Make a coffee" : boss.HandsFull ? "" : "Take the coffee";
    }

    public override void Use(BossController boss)
    {
        if (Running || user != null)
        {
            return;
        }
        if (Ready)
        {
            Take();
            boss.TakeMug(BossController.FullMug);
        }
        else
        {
            Brew();
        }
    }

    public void Brew()
    {
        Running = true;
        Ready = false;
        doneAt = Time.time + seconds;
        cup.SetActive(true);
        stream.SetActive(true);
        sound.Play();
    }

    public void Take()
    {
        Ready = false;
        cup.SetActive(false);
    }

    void Update()
    {
        if (Running && Time.time > doneAt)
        {
            Running = false;
            Ready = true;
            stream.SetActive(false);
        }
    }
}
