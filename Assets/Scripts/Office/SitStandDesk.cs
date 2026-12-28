using System.Collections;
using UnityEngine;

// The small control at the front edge of the boss's desk. F raises or lowers the desk top
// and everything on it. Pressed again on the way, the desk turns around.
public class SitStandDesk : Usable
{
    [SerializeField] Transform top;             // its height is the height of the desk top
    [SerializeField] float low = 0.74f;
    [SerializeField] float high = 1.1f;
    [SerializeField] float fastest = 0.12f;     // meters per second: all the way in 4 seconds
    [SerializeField] float push = 0.12f;        // how quickly it speeds up and slows down
    [SerializeField] AudioSource motor;
    [SerializeField] float loudness = 0.25f;

    float height;
    float goal;
    float speed;
    bool moving;

    void Awake()
    {
        height = top.localPosition.y;
        goal = height;
    }

    public override string Prompt(BossController boss) => boss.Sitting != null ? "" : goal > low ? "Lower the desk" : "Raise the desk";

    public override void Use(BossController boss)
    {
        if (boss.Sitting != null)
        {
            return;
        }
        goal = goal > low ? low : high;
        if (!moving)
        {
            StartCoroutine(Move());
        }
    }

    IEnumerator Move()
    {
        moving = true;
        motor.volume = 0f;
        motor.Play();
        while (moving)
        {
            // As fast as it can go and still stop softly.
            var left = goal - height;
            var wish = Mathf.Sign(left) * Mathf.Min(fastest, Mathf.Sqrt(2f * push * Mathf.Abs(left)));
            speed = Mathf.MoveTowards(speed, wish, push * Time.deltaTime);
            var step = speed * Time.deltaTime;
            moving = step * left < 0f || Mathf.Abs(left) > Mathf.Abs(step) + 0.0001f;
            height = moving ? height + step : goal;
            var at = top.localPosition;
            at.y = height;
            top.localPosition = at;

            var effort = Mathf.Abs(speed) / fastest;
            motor.volume = loudness * effort;
            motor.pitch = Mathf.Lerp(0.8f, 1f, effort);
            yield return null;
        }
        speed = 0f;
        motor.Stop();
    }
}
