using System;
using UnityEngine;

// A desk phone that rings now and then. F picks it up: the ringing stops and the handset lifts, then goes back.
public class DeskPhone : Usable
{
    [SerializeField] Transform handset;
    [SerializeField] AudioSource ring;
    [SerializeField] float minWait = 20f;
    [SerializeField] float maxWait = 60f;
    [SerializeField] float ringFor = 15f;
    [SerializeField] float holdFor = 4f;
    [SerializeField] float rise = 0.5f;

    public event Action Answered;

    Vector3 restAt;
    float level;
    float nextRingAt;
    float ringEndAt;
    float backAt;
    bool ringing;
    bool lifted;

    void Start()
    {
        if (handset != null)
        {
            restAt = handset.localPosition;
        }
        nextRingAt = Wait();
    }

    public override string Prompt(BossController boss) => ringing ? "Answer" : "";

    public override void Use(BossController boss)
    {
        if (!ringing)
        {
            return;
        }
        ringing = false;
        if (ring != null)
        {
            ring.Stop();
        }
        lifted = true;
        backAt = Time.time + holdFor;
        Answered?.Invoke();
    }

    void Update()
    {
        if (ringing && Time.time >= ringEndAt)
        {
            ringing = false;
            if (ring != null)
            {
                ring.Stop();
            }
            nextRingAt = Wait();
        }
        else if (!ringing && !lifted && Time.time >= nextRingAt)
        {
            ringing = true;
            ringEndAt = Time.time + ringFor;
            if (ring != null)
            {
                ring.Play();
            }
        }

        if (lifted && Time.time >= backAt)
        {
            lifted = false;
            nextRingAt = Wait();
        }

        float before = level;
        level = Mathf.MoveTowards(level, lifted ? 1f : 0f, Time.deltaTime / rise);
        if (handset != null && level != before)
        {
            float e = level * level * (3f - 2f * level);
            handset.localPosition = restAt + Vector3.up * (0.12f * e);
        }
    }

    float Wait() => Time.time + UnityEngine.Random.Range(minWait, maxWait);
}
