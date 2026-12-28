using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

// The boss's baseball bat (key 2) or handgun (key 3) in the right hand. Key 1 empties it.
// It is slapstick: people fall over and get up again.
public class BossWeapons : MonoBehaviour
{
    public enum Kind { None, Bat, Gun }

    [SerializeField] BossController boss;
    [SerializeField] OfficeFloor floor;
    [SerializeField] Transform bat;
    [SerializeField] Transform gun;
    [SerializeField] Light flash;
    [SerializeField] AudioSource sound;
    [SerializeField] AudioClip swing;
    [SerializeField] AudioClip thump;
    [SerializeField] AudioClip shot;
    [SerializeField] AudioClip click;
    [SerializeField] LayerMask people;
    [SerializeField] LayerMask blocks;
    [SerializeField] Material hole;

    const float SwingSeconds = 0.4f;
    const float ShotGap = 1f / 3f;
    const float RangeMetres = 40f;
    const float AimMetres = 6f;
    const float AimSeconds = 0.7f;
    const float ForgetSeconds = 5f;
    const float RaiseSeconds = 0.3f;
    const int HoleCount = 24;

    // The swing: back, across the view, and on. Times are fractions of SwingSeconds.
    static readonly float[] SwingTimes = { 0f, 0.22f, 0.5f, 0.8f, 1f };
    static readonly Vector3[] SwingMoves = { Vector3.zero, new Vector3(0.06f, 0.02f, -0.12f), new Vector3(-0.22f, 0.14f, 0.3f), new Vector3(-0.16f, 0.04f, 0.1f), Vector3.zero };
    static readonly Vector3[] SwingTurns = { Vector3.zero, new Vector3(-25f, 20f, 0f), new Vector3(10f, -70f, 0f), new Vector3(-5f, -95f, 0f), Vector3.zero };

    readonly Collider[] near = new Collider[8];
    InputActionMap keys;
    InputAction hands;
    InputAction batKey;
    InputAction gunKey;
    InputAction fire;
    Transform holeRoot;
    Transform[] holes;
    int nextHole;
    Vector3 batRest;
    Vector3 gunRest;
    Quaternion batTurn;
    Quaternion gunTurn;
    float swingAt = float.NegativeInfinity;
    bool swung;
    float nextShot;
    float kick;
    float batUp;
    float gunUp;
    float walk;
    float stride;
    float nextAim;
    float aimedAt;
    float awayAt = -1f;
    int flashFrame = -10;
    Worker aimed;
    Worker spent;

    public Kind Held { get; private set; }
    public Transform Grip => Held == Kind.Bat ? bat : Held == Kind.Gun ? gun : null;
    public event Action Changed;

    // The middle of the handle, seen from the bat or the gun.
    Vector3 Handle => Held == Kind.Bat ? new Vector3(0f, 0.12f, 0f) : new Vector3(0f, -0.045f, -0.027f);
    public Vector3 HandlePoint => Grip.TransformPoint(Handle);

    // It lies in the palm, wherever the arm really got to.
    public void LieIn(Vector3 palm, Quaternion turn)
    {
        if (Grip != null)
        {
            Grip.SetPositionAndRotation(palm - turn * Handle, turn);
        }
    }

    void Awake()
    {
        keys = new InputActionMap("Weapons");
        hands = keys.AddAction("Hands", InputActionType.Button, "<Keyboard>/1");
        batKey = keys.AddAction("Bat", InputActionType.Button, "<Keyboard>/2");
        gunKey = keys.AddAction("Gun", InputActionType.Button, "<Keyboard>/3");
        fire = keys.AddAction("Fire", InputActionType.Button, "<Mouse>/leftButton");

        batRest = bat.localPosition;
        batTurn = bat.localRotation;
        gunRest = gun.localPosition;
        gunTurn = gun.localRotation;

        holeRoot = new GameObject("Bullet Holes").transform;
        holes = new Transform[HoleCount];
        for (var i = 0; i < HoleCount; i++)
        {
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "Hole";
            quad.transform.SetParent(holeRoot, false);
            quad.transform.localScale = Vector3.one * 0.05f;
            Destroy(quad.GetComponent<Collider>());
            var look = quad.GetComponent<MeshRenderer>();
            look.sharedMaterial = hole;
            look.shadowCastingMode = ShadowCastingMode.Off;
            quad.SetActive(false);
            holes[i] = quad.transform;
        }
    }

    void OnEnable() => keys.Enable();

    void OnDisable() => keys.Disable();

    void OnDestroy()
    {
        keys.Dispose();
        if (holeRoot != null)
        {
            Destroy(holeRoot.gameObject);
        }
    }

    void Update()
    {
        var now = Time.time;
        var dt = Time.deltaTime;
        if (Held != Kind.None && (boss.HandsFull || boss.Seated > 0f))
        {
            Hold(Kind.None);
        }
        if (!boss.Busy && !boss.Choosing && boss.Facing == null && boss.Seated == 0f)
        {
            Read(now);
            if (Held == Kind.Gun && now >= nextAim)
            {
                nextAim = now + 0.05f;
                Aim(now);
            }
        }
        if (!swung && now - swingAt >= SwingSeconds * 0.5f && now < swingAt + SwingSeconds)
        {
            swung = true;
            Hit();
        }
        Show(now, dt);
        flash.enabled = Time.frameCount <= flashFrame + 1;
    }

    void Read(float now)
    {
        if (hands.WasPressedThisFrame())
        {
            Hold(Kind.None);
        }
        if (batKey.WasPressedThisFrame())
        {
            Hold(Kind.Bat);
        }
        if (gunKey.WasPressedThisFrame())
        {
            Hold(Kind.Gun);
        }
        if (fire.WasPressedThisFrame())
        {
            if (Held == Kind.Bat)
            {
                Swing(now);
            }
            else if (Held == Kind.Gun)
            {
                Shoot(now);
            }
        }
    }

    void Hold(Kind kind)
    {
        if (kind == Held)
        {
            return;
        }
        if (kind != Kind.None)
        {
            boss.GiveMug();
        }
        Held = kind;
        aimed = null;
        Changed?.Invoke();
    }

    void Swing(float now)
    {
        if (now < swingAt + SwingSeconds)
        {
            return;
        }
        swingAt = now;
        swung = false;
        Play(swing, 0.8f);
    }

    // The bat meets whoever is in the middle of the swing: first the one it touches, else the one close in front.
    void Hit()
    {
        var from = transform.position;
        var dir = transform.forward;
        if (Physics.SphereCast(from, 0.175f, dir, out var touch, 1.9f, people, QueryTriggerInteraction.Collide))
        {
            var worker = touch.collider.GetComponentInParent<Worker>();
            if (worker != null)
            {
                worker.Struck("bat", touch.point, dir);
                Play(thump, 0.9f);
                return;
            }
        }
        var count = Physics.OverlapSphereNonAlloc(from, 2.4f, near, people, QueryTriggerInteraction.Collide);
        for (var i = 0; i < count; i++)
        {
            var worker = near[i].GetComponentInParent<Worker>();
            if (worker != null && Vector3.Dot(dir, worker.HeadPosition - from) > 0f)
            {
                worker.Struck("swing", worker.HeadPosition, dir);
                return;
            }
        }
    }

    void Shoot(float now)
    {
        if (now < nextShot)
        {
            Play(click, 0.7f);
            return;
        }
        nextShot = now + ShotGap;
        kick = 1f;
        flashFrame = Time.frameCount;
        Play(shot, 0.9f);

        var from = transform.position;
        var dir = transform.forward;
        Worker struck = null;
        var reach = RangeMetres;
        if (Physics.Raycast(from, dir, out var hit, RangeMetres, people.value | blocks.value, QueryTriggerInteraction.Ignore))
        {
            reach = hit.distance;
            struck = hit.collider.GetComponentInParent<Worker>();
            if (struck != null)
            {
                struck.Struck("gun", hit.point, dir);
            }
            else if ((blocks.value & (1 << hit.collider.gameObject.layer)) != 0)
            {
                Mark(hit);
            }
        }

        var count = Physics.OverlapCapsuleNonAlloc(from, from + dir * reach, 1.2f, near, people, QueryTriggerInteraction.Collide);
        for (var i = 0; i < count; i++)
        {
            var worker = near[i].GetComponentInParent<Worker>();
            if (worker == null || worker == struck || Passed(i, worker))
            {
                continue;
            }
            var point = from + dir * Mathf.Max(0f, Vector3.Dot(worker.HeadPosition - from, dir));
            worker.Struck("miss", point, dir);
        }
    }

    // True when an earlier collider in this query already belonged to the same person.
    bool Passed(int index, Worker worker)
    {
        for (var j = 0; j < index; j++)
        {
            if (near[j].GetComponentInParent<Worker>() == worker)
            {
                return true;
            }
        }
        return false;
    }

    void Mark(RaycastHit hit)
    {
        var quad = holes[nextHole];
        nextHole = (nextHole + 1) % holes.Length;
        quad.gameObject.SetActive(true);
        quad.SetPositionAndRotation(hit.point + hit.normal * 0.004f, Quaternion.LookRotation(-hit.normal));
    }

    // Aiming at one person for 0.7 s counts once. The gun must point elsewhere for 5 s before that person counts again.
    void Aim(float now)
    {
        Worker target = null;
        if (Physics.Raycast(transform.position, transform.forward, out var hit, AimMetres, people.value | blocks.value, QueryTriggerInteraction.Ignore))
        {
            target = hit.collider.GetComponentInParent<Worker>();
        }
        if (target != aimed)
        {
            aimed = target;
            aimedAt = now;
        }
        if (aimed != null && aimed != spent && now - aimedAt >= AimSeconds)
        {
            spent = aimed;
            aimed.Struck("aim", aimed.HeadPosition, transform.forward);
        }
        if (spent == null)
        {
            return;
        }
        if (aimed == spent)
        {
            awayAt = -1f;
        }
        else if (awayAt < 0f)
        {
            awayAt = now;
        }
        else if (now - awayAt >= ForgetSeconds)
        {
            spent = null;
            awayAt = -1f;
        }
    }

    void Show(float now, float dt)
    {
        batUp = Mathf.MoveTowards(batUp, Held == Kind.Bat ? 1f : 0f, dt / RaiseSeconds);
        gunUp = Mathf.MoveTowards(gunUp, Held == Kind.Gun ? 1f : 0f, dt / RaiseSeconds);
        walk = Mathf.Lerp(walk, Mathf.Clamp01(boss.Speed / 3.6f), 1f - Mathf.Exp(-6f * dt));
        stride += boss.Speed * dt * 0.9f;
        var step = stride * Mathf.PI;
        var sway = new Vector3(Mathf.Cos(step) * 0.006f, -Mathf.Abs(Mathf.Sin(step)) * 0.008f, 0f) * walk;
        kick *= Mathf.Exp(-14f * dt);

        var move = Vector3.zero;
        var turn = Vector3.zero;
        var t = (now - swingAt) / SwingSeconds;
        if (t < 1f)
        {
            var i = 0;
            while (i < SwingTimes.Length - 2 && t > SwingTimes[i + 1])
            {
                i++;
            }
            var u = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(SwingTimes[i], SwingTimes[i + 1], t));
            move = Vector3.Lerp(SwingMoves[i], SwingMoves[i + 1], u);
            turn = Vector3.Lerp(SwingTurns[i], SwingTurns[i + 1], u);
        }

        bat.localPosition = batRest + sway + Vector3.down * (1f - Mathf.SmoothStep(0f, 1f, batUp)) * 0.4f + move;
        bat.localRotation = batTurn * Quaternion.Euler(turn);
        bat.gameObject.SetActive(Held == Kind.Bat);
        gun.gameObject.SetActive(Held == Kind.Gun);
        gun.localPosition = gunRest + sway + Vector3.down * (1f - Mathf.SmoothStep(0f, 1f, gunUp)) * 0.4f + Vector3.back * (0.02f * kick);
        gun.localRotation = gunTurn * Quaternion.Euler(-8f * kick, 0f, 0f);
    }

    void Play(AudioClip clip, float volume)
    {
        if (clip != null)
        {
            sound.PlayOneShot(clip, volume);
        }
    }
}
