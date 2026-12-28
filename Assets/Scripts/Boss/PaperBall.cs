using System;
using UnityEngine;

// A sheet the boss has crumpled, thrown in an arc. It stops at the first person or wall on its way,
// or else in the bin. Hit says who it struck; Landed says it came to rest.
public class PaperBall : MonoBehaviour
{
    public const float Radius = 0.04f;      // metres, about a crumpled A4 sheet
    const float Arc = 0.9f;                 // how high the throw goes, metres
    const float Gravity = 9.8f;
    const float StaySeconds = 6f;

    [SerializeField] LayerMask people;
    [SerializeField] LayerMask blocks;
    [SerializeField] AudioSource sound;
    [SerializeField] AudioClip bounce;

    public event Action<Worker> Hit;
    public event Action Landed;

    Vector3 start;
    Vector3 target;
    Vector3 last;
    Vector3 fallSpeed;
    float seconds;
    float time;
    float stayed;
    bool flying;
    bool falling;
    bool resting;

    void Update()
    {
        var dt = Time.deltaTime;
        if (flying)
        {
            Fly(dt);
        }
        else if (falling)
        {
            Drop(dt);
        }
        else if (resting)
        {
            stayed += dt;
            if (stayed >= StaySeconds)
            {
                Destroy(gameObject);
            }
        }
    }

    // Throw from where the ball is now to target (its centre at rest), taking the given seconds.
    public void Throw(Vector3 to, float flightSeconds)
    {
        start = transform.position;
        target = to;
        last = start;
        seconds = Mathf.Max(0.05f, flightSeconds);
        time = 0f;
        flying = true;
        falling = false;
        resting = false;
    }

    void Fly(float dt)
    {
        time += dt;
        var t = Mathf.Clamp01(time / seconds);
        var next = Vector3.Lerp(start, target, t) + Vector3.up * (Arc * Mathf.Sin(Mathf.PI * t));
        if (Physics.Linecast(last, next, out var touch, people | blocks, QueryTriggerInteraction.Ignore))
        {
            transform.position = touch.point + touch.normal * Radius;
            flying = false;
            var worker = touch.collider.GetComponentInParent<Worker>();
            if (worker != null)
            {
                Hit?.Invoke(worker);
                falling = true;
                fallSpeed = Vector3.down * 0.5f;
            }
            else
            {
                Rest();
            }
            return;
        }
        transform.position = next;
        last = next;
        if (t >= 1f)
        {
            flying = false;
            Rest();
        }
    }

    // After a hit it drops to the floor, like a sheet of paper does.
    void Drop(float dt)
    {
        fallSpeed.y -= Gravity * dt;
        var at = transform.position + fallSpeed * dt;
        if (at.y <= Radius)
        {
            at.y = Radius;
            falling = false;
            transform.position = at;
            Rest();
            return;
        }
        transform.position = at;
    }

    void Rest()
    {
        resting = true;
        stayed = 0f;
        Play();
        Landed?.Invoke();
    }

    void Play()
    {
        if (sound != null && bounce != null)
        {
            sound.PlayOneShot(bounce, 0.5f);
        }
    }
}
