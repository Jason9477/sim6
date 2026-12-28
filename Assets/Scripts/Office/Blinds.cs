using UnityEngine;

// The wall switch for a group of roller blinds. They slide down and up together.
public class Blinds : Usable
{
    [SerializeField] Transform[] cloths;    // one metre long, hanging from their top edge
    [SerializeField] Transform[] bars;      // the bar at the end of each cloth
    [SerializeField] float shortest = 0.047f;
    [SerializeField] float longest = 3.495f;
    [SerializeField] float seconds = 3f;
    [SerializeField] AudioSource click;

    bool down;
    float drop;         // 0 = up, 1 = down
    float speed;        // change of drop, per whole movement
    float from;         // drop and speed when F was pressed
    float push;
    float began;

    // Update only has work while they move.
    void Awake() => enabled = false;

    public override string Prompt(BossController boss) => down ? "Raise" : "Lower";

    public override void Use(BossController boss)
    {
        down = !down;
        from = drop;
        push = speed;
        began = Time.time;
        enabled = true;
        if (click != null)
        {
            click.Play();
        }
    }

    // Goes on from the place and speed they have now to a soft stop, so turning back
    // halfway is smooth as well.
    void Update()
    {
        var t = Mathf.Clamp01((Time.time - began) / seconds);
        var left = 1f - t;
        var goal = down ? 1f : 0f;
        drop = Mathf.Clamp01(goal + (from - goal) * (1f + 2f * t) * left * left + push * t * left * left);
        speed = (goal - from) * 6f * t * left + push * left * (1f - 3f * t);
        Hang(Mathf.Lerp(shortest, longest, drop));
        enabled = t < 1f;
    }

    void Hang(float length)
    {
        for (var i = 0; i < cloths.Length; i++)
        {
            cloths[i].localScale = new Vector3(1f, length, 1f);
            bars[i].localPosition = cloths[i].localPosition + Vector3.down * length;
        }
    }
}
