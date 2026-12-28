using UnityEngine;

// Something with an on and an off: a light switch or a tap.
public class Appliance : Usable
{
    [SerializeField] string turnOn = "Turn on";
    [SerializeField] string turnOff = "Turn off";
    [SerializeField] bool on;
    [SerializeField] GameObject[] whileOn;
    [SerializeField] GameObject[] whileOff;
    [SerializeField] AudioSource click;
    [SerializeField] AudioSource running;
    [SerializeField] float seconds;     // turns itself off after this long; 0 = never

    float offAt;

    public bool On => on;

    void Start() => Switch(on);

    public override string Prompt(BossController boss) => on ? turnOff : turnOn;

    public override void Use(BossController boss)
    {
        Switch(!on);
        if (click != null)
        {
            click.Play();
        }
    }

    void Switch(bool now)
    {
        on = now;
        offAt = Time.time + seconds;
        foreach (var part in whileOn)
        {
            part.SetActive(on);
        }
        foreach (var part in whileOff)
        {
            part.SetActive(!on);
        }
        if (running != null && on)
        {
            running.Play();
        }
        else if (running != null)
        {
            running.Stop();
        }
    }

    void Update()
    {
        if (on && seconds > 0f && Time.time > offAt)
        {
            Switch(false);
        }
    }
}
