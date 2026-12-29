using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// You, the boss. Walk, run, look around, sit down, and use F on whatever is in front of
// you: people, doors, chairs, the coffee machine, your computer.
[RequireComponent(typeof(CharacterController))]
public class BossController : MonoBehaviour
{
    public const int FullMug = 5;       // sips
    const string LookKey = "LookSpeed";

    [SerializeField] Transform head;
    [SerializeField] LayerMask people;
    [SerializeField] LayerMask blocks;      // what hides people: walls and furniture, not glass
    [SerializeField] LayerMask things;      // what F can land on: all of that, and glass
    [SerializeField] AudioSource steps;
    [SerializeField] AudioClip[] stepSounds;
    [SerializeField] AudioClip sipSound;

    [Header("Moving")]
    [SerializeField] float walkSpeed = 1.9f;
    [SerializeField] float runSpeed = 3.6f;
    [SerializeField] float lookSpeed = 0.09f;
    [SerializeField] float eyeHeight = 1.66f;
    [SerializeField] float sway = 0.018f;
    [SerializeField] float sitSeconds = 0.8f;
    [SerializeField] float jumpSpeed = 3.3f;
    [SerializeField] AudioClip jumpSound;
    [SerializeField] AudioClip landSound;

    [Header("View")]
    [SerializeField] float viewAngle = 60f;
    [SerializeField] float runAngle = 66f;
    [SerializeField] float talkAngle = 50f;
    [SerializeField] float talkAside = -5f;     // degrees the other person stands left of the middle: between the two panels
    [SerializeField] float zoomAngle = 30f;

    [Header("Reach")]
    [SerializeField] float seesPeople = 7f;
    [SerializeField] float talksWithin = 3.2f;
    [SerializeField] float besideWithin = 2.1f;
    [SerializeField] float besideAngle = 48f;

    CharacterController body;
    Camera view;
    InputAction move;
    InputAction look;
    InputAction run;
    InputAction jump;
    InputAction interact;
    InputAction zoom;
    InputAction menu;
    Vector3 velocity;
    Vector3 start;
    Vector3 stoodAt;
    Vector3 target;     // where F would land
    float fall;
    float dip;          // the knees give a little on landing
    float airborne;
    float stride;
    float pitch;
    float turned;       // while seated, how far the head is turned from straight ahead
    float leaving;      // how long a walking key has been held while seated
    bool moving;        // sitting down or standing up
    int mug = -1;       // sips left; -1 = empty hands

    public Worker LookingAt { get; private set; }
    public bool CanTalk { get; private set; }
    public bool CanCall { get; private set; }       // they wait on the sofa: F has them come and sit in front of you
    public Usable Thing { get; private set; }
    public SitPlace Sitting { get; private set; }
    public float Seated { get; private set; }       // 0 = standing, 1 = sitting
    public float Speed { get; private set; }
    public float LookScale { get; private set; } = 1f;
    public bool Paused { get; private set; }
    public bool AtComputer { get; private set; }
    readonly Collider[] around = new Collider[8];

    public bool HasMug => mug >= 0;
    public Snack Snack { get; private set; }     // never together with the mug
    public Transform Page { get; private set; }  // a printed page, held up to read
    public bool HandsFull => HasMug || Snack != null || Page != null;
    public Vector3 TakenAt { get; private set; }     // where the mug changed hands
    public float TakenSince { get; private set; } = float.NegativeInfinity;
    public int Sips => mug;

    // Whoever the boss is in a conversation with. Walking and looking stop meanwhile.
    public Worker Partner { get; private set; }
    public bool OnPhone { get; private set; }      // and they are somewhere else

    // A conversation, the computer or the menu has the mouse and keyboard.
    public bool MeetingTyping { get; private set; }
    public bool PhoneOut { get; private set; }      // their own phone, which works anywhere
    public bool Busy => Paused || AtComputer || PhoneOut || Partner != null || MeetingTyping;

    // The list of things to do with somebody is open, so the number keys belong to it.
    public bool Choosing { get; set; }

    // A handshake or a hug: the boss keeps facing that person, and steps up to them.
    public Worker Facing { get; set; }
    public float FacingDistance { get; set; }

    public void SetMeetingTyping(bool typing)
    {
        MeetingTyping = typing;
        ShowCursor();
    }

    public event Action<Worker> ConversationChanged;
    public event Action<Worker> Called;
    public event Action<bool> PauseChanged;
    public event Action<bool> ComputerChanged;
    public event Action<bool> PhoneChanged;
    public event Action<Vector3> Reached;
    public event Action Sipped;

    void Awake()
    {
        body = GetComponent<CharacterController>();
        view = head.GetComponent<Camera>();
        start = transform.position;
        LookScale = PlayerPrefs.GetFloat(LookKey, 1f);
        var actions = InputSystem.actions;
        move = actions.FindAction("Player/Move", true);
        look = actions.FindAction("Player/Look", true);
        run = actions.FindAction("Player/Sprint", true);
        jump = actions.FindAction("Player/Jump", true);
        interact = actions.FindAction("Player/Interact", true);
        zoom = actions.FindAction("UI/RightClick", true);
        menu = actions.FindAction("UI/Cancel", true);
    }

    void OnEnable()
    {
        InputSystem.actions.Enable();
        interact.started += OnInteract;
        menu.performed += OnMenu;
        SetPaused(false);
    }

    void OnDisable()
    {
        interact.started -= OnInteract;
        menu.performed -= OnMenu;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void SetPaused(bool pause)
    {
        Paused = pause;
        ShowCursor();
        PauseChanged?.Invoke(pause);
    }

    public void StartTalking(Worker worker, bool byPhone = false)
    {
        Partner = worker;
        worker.Listen(!byPhone);
        OnPhone = byPhone;
        ShowCursor();
        ConversationChanged?.Invoke(worker);
    }

    public void StopTalking()
    {
        if (Partner != null)
        {
            Partner.Listen(false);
        }
        Partner = null;
        OnPhone = false;
        ShowCursor();
        ConversationChanged?.Invoke(null);
    }

    public void OpenComputer(bool open)
    {
        AtComputer = open;
        ShowCursor();
        ComputerChanged?.Invoke(open);
    }

    public void TakeOutPhone(bool open)
    {
        PhoneOut = open;
        ShowCursor();
        PhoneChanged?.Invoke(open);
    }

    void ShowCursor()
    {
        Cursor.lockState = Busy ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = Busy;
    }

    public void SetLookScale(float scale)
    {
        LookScale = scale;
        PlayerPrefs.SetFloat(LookKey, scale);
    }

    public void TakeMug(int sips) => mug = sips;

    // Out of somebody's hand, at that point.
    public void TakeMug(int sips, Vector3 at)
    {
        mug = sips;
        TakenAt = at;
        TakenSince = Time.time;
    }

    public void TakePage(Transform page, Vector3 at)
    {
        Page = page;
        page.position = at;
        page.SetParent(head, true);
    }

    // The hand goes there, as long as this is called.
    public void ReachFor(Vector3 point) => Reached?.Invoke(point);

    public void HoldSnack(Snack snack) => Snack = snack;

    public int GiveMug()
    {
        var left = mug;
        mug = -1;
        return left;
    }

    // What F does: talk to the person in front of you, use the thing in front of you,
    // or else take a sip, or get up from the chair.
    public void Interact()
    {
        if (Busy || moving)
        {
            return;
        }
        if (Page != null)
        {
            Destroy(Page.gameObject);
            Page = null;
        }
        else if (CanTalk)
        {
            StartTalking(LookingAt);
        }
        else if (CanCall)
        {
            Called?.Invoke(LookingAt);
        }
        else if (Thing != null && (Snack == null || Thing.Prompt(this).Length > 0))
        {
            Reached?.Invoke(target);
            Thing.Use(this);
        }
        else if (mug > 0)
        {
            mug--;
            steps.pitch = 1f;
            steps.PlayOneShot(sipSound, 0.6f);
            Sipped?.Invoke();
        }
        else if (Snack != null)
        {
            Sipped?.Invoke();
        }
        else if (Sitting != null)
        {
            StandUp();
        }
    }

    void OnInteract(InputAction.CallbackContext context) => Interact();

    void OnMenu(InputAction.CallbackContext context)
    {
        if (MeetingTyping) return;
        if (Partner != null)
        {
            StopTalking();
        }
        else if (AtComputer)
        {
            OpenComputer(false);
        }
        else if (PhoneOut)
        {
            TakeOutPhone(false);
        }
        else
        {
            SetPaused(!Paused);
        }
    }

    public void Sit(SitPlace place)
    {
        stoodAt = transform.position;
        Sitting = place;
        body.enabled = false;
        velocity = Vector3.zero;
        turned = 0f;
        StartCoroutine(Move(place.transform.position, place.transform.rotation, place.Eye, 1f));
    }

    public void StandUp()
    {
        var facing = transform.rotation * Quaternion.Euler(0f, turned, 0f);
        Sitting = null;
        leaving = 0f;
        StartCoroutine(Move(stoodAt, facing, new Vector3(0f, eyeHeight, 0f), 0f));
    }

    // Sitting down or getting up: body, eyes and view go over together.
    IEnumerator Move(Vector3 position, Quaternion facing, Vector3 eye, float sit)
    {
        moving = true;
        var from = transform.position;
        var turn = transform.rotation;
        var eyeFrom = head.localPosition;
        var lookFrom = head.rotation;
        for (var time = 0f; time < sitSeconds; time += Time.deltaTime)
        {
            var t = Mathf.SmoothStep(0f, 1f, time / sitSeconds);
            Seated = sit > 0f ? t : 1f - t;
            transform.SetPositionAndRotation(Vector3.Lerp(from, position, t), Quaternion.Slerp(turn, facing, t));
            head.localPosition = Vector3.Lerp(eyeFrom, eye, t);
            head.rotation = Quaternion.Slerp(lookFrom, facing * Quaternion.Euler(sit > 0f ? 8f : pitch, 0f, 0f), t);
            yield return null;
        }
        Seated = sit;
        transform.SetPositionAndRotation(position, facing);
        head.localPosition = eye;
        pitch = sit > 0f ? 8f : pitch;
        turned = 0f;
        body.enabled = sit == 0f;
        moving = false;
    }

    void Update()
    {
        if (moving)
        {
            Speed = 0f;
            LookingAt = null;
            CanTalk = false;
            CanCall = false;
            Thing = null;
            return;
        }
        if (Page != null)
        {
            // Up in front of the eyes to read.
            var ease = 1f - Mathf.Exp(-7f * Time.deltaTime);
            Page.localPosition = Vector3.Lerp(Page.localPosition, new Vector3(0.02f, -0.03f, 0.34f), ease);
            Page.localRotation = Quaternion.Slerp(Page.localRotation, Quaternion.Euler(6f, 0f, 0f), ease);
        }
        var free = !Busy;
        var steer = free ? move.ReadValue<Vector2>() : Vector2.zero;
        if (Facing != null)
        {
            steer = Vector2.zero;
            LookToward(Facing.HeadPosition + Vector3.down * 0.16f);
        }
        else if (free)
        {
            Turn(look.ReadValue<Vector2>());
        }
        if (Sitting == null)
        {
            Walk(steer, free && run.IsPressed());
        }
        else
        {
            Speed = 0f;
            leaving = steer.sqrMagnitude > 0.2f ? leaving + Time.deltaTime : 0f;
            if (leaving > 0.25f)
            {
                StandUp();
                return;
            }
        }
        if (Partner != null && !OnPhone)
        {
            // Past their shoulder, so the face is beside the conversation panel and not behind it.
            Partner.Greet();
            var to = Partner.HeadPosition - head.position;
            var aside = Vector3.Cross(Vector3.up, to) * Mathf.Tan(talkAside * Mathf.Deg2Rad);
            LookToward(Partner.HeadPosition + aside + Vector3.down * 0.12f);
        }
        else if (free)
        {
            FindTarget();
        }
        var angle = Partner != null && !OnPhone ? talkAngle : free && zoom.IsPressed() ? zoomAngle : Speed > walkSpeed * 1.2f ? runAngle : viewAngle;
        view.fieldOfView = Mathf.Lerp(view.fieldOfView, angle, 1f - Mathf.Exp(-8f * Time.deltaTime));
    }

    void LookToward(Vector3 point)
    {
        var to = point - head.position;
        var ease = 1f - Mathf.Exp(-6f * Time.deltaTime);
        var yaw = Vector3.SignedAngle(transform.forward, new Vector3(to.x, 0f, to.z), Vector3.up);
        pitch = Mathf.Lerp(pitch, -Mathf.Atan2(to.y, new Vector2(to.x, to.z).magnitude) * Mathf.Rad2Deg, ease);
        if (Sitting != null)
        {
            turned = Mathf.Lerp(turned, Mathf.Clamp(yaw, -120f, 120f), ease);
        }
        else
        {
            transform.rotation *= Quaternion.Euler(0f, yaw * ease, 0f);
        }
        head.localRotation = Quaternion.Euler(pitch, turned, 0f);
    }

    void Turn(Vector2 input)
    {
        // Mouse movement is per frame already; a stick is not, so scale it by time.
        var isStick = look.activeControl != null && look.activeControl.device is Gamepad;
        var turn = input * (isStick ? 130f * Time.deltaTime : lookSpeed) * LookScale * (view.fieldOfView / viewAngle);
        pitch = Mathf.Clamp(pitch - turn.y, -80f, 80f);
        if (Sitting != null)
        {
            turned = Mathf.Clamp(turned + turn.x, -120f, 120f);
        }
        else
        {
            transform.rotation *= Quaternion.Euler(0f, turn.x, 0f);
        }
        head.localRotation = Quaternion.Euler(pitch, turned, 0f);
    }

    void Walk(Vector2 input, bool running)
    {
        var wish = Vector3.ClampMagnitude(transform.right * input.x + transform.forward * input.y, 1f) * (running ? runSpeed : walkSpeed);
        if (Facing != null)
        {
            var to = Facing.transform.position - transform.position;
            to.y = 0f;
            wish = to.magnitude > FacingDistance ? to.normalized * 1.2f : Vector3.zero;
        }
        velocity = Vector3.Lerp(velocity, wish, 1f - Mathf.Exp(-9f * Time.deltaTime));
        var grounded = body.isGrounded;
        if (grounded && airborne > 0.25f)
        {
            dip = Mathf.Min(0.16f, airborne * 0.2f);
            steps.pitch = 1f;
            steps.PlayOneShot(landSound, 0.7f);
        }
        airborne = grounded ? 0f : airborne + Time.deltaTime;
        dip = Mathf.Lerp(dip, 0f, 1f - Mathf.Exp(-7f * Time.deltaTime));
        fall = grounded ? -1f : fall - 9.8f * Time.deltaTime;
        if (grounded && !Busy && Facing == null && jump.WasPressedThisFrame())
        {
            fall = jumpSpeed;
            steps.pitch = 1f;
            steps.PlayOneShot(jumpSound, 0.5f);
        }
        body.Move((velocity + Vector3.up * fall) * Time.deltaTime);
        if (transform.position.y < -3f)
        {
            BackToStart();
        }

        Speed = new Vector2(body.velocity.x, body.velocity.z).magnitude;
        var before = stride;
        stride += Speed * Time.deltaTime / Mathf.Lerp(0.78f, 1.05f, Mathf.InverseLerp(walkSpeed, runSpeed, Speed));
        if (Mathf.Floor(stride) > Mathf.Floor(before) && Speed > 0.5f && airborne < 0.1f && stepSounds.Length > 0)
        {
            steps.pitch = UnityEngine.Random.Range(0.92f, 1.08f);
            steps.PlayOneShot(stepSounds[UnityEngine.Random.Range(0, stepSounds.Length)], running ? 0.8f : 0.5f);
        }
        var amount = Mathf.Clamp(Speed / walkSpeed, 0f, 1.5f) * sway;
        var breath = Mathf.Sin(Time.time * 1.5f) * 0.003f;
        var bob = new Vector3(Mathf.Cos(stride * Mathf.PI) * amount * 0.6f, eyeHeight + breath - Mathf.Abs(Mathf.Sin(stride * Mathf.PI)) * amount - dip, 0f);
        head.localPosition = Vector3.Lerp(head.localPosition, bob, 1f - Mathf.Exp(-14f * Time.deltaTime));
    }

    // Nobody should ever fall out of the building. If it happens, start again in the boss's office.
    void BackToStart()
    {
        body.enabled = false;
        transform.position = start;
        body.enabled = true;
        velocity = Vector3.zero;
        fall = 0f;
    }

    void FindTarget()
    {
        LookingAt = null;
        CanTalk = false;
        CanCall = false;
        Thing = null;
        var ray = new Ray(head.position, head.forward);
        var far = seesPeople;
        if (Physics.Raycast(ray, out var wall, seesPeople, blocks, QueryTriggerInteraction.Ignore))
        {
            far = wall.distance + 0.6f;
        }
        if (Physics.SphereCast(ray, 0.16f, out var person, far, people, QueryTriggerInteraction.Collide))
        {
            LookingAt = person.collider.GetComponentInParent<Worker>();
        }
        var near = person.collider != null ? person.distance : float.MaxValue;
        FindThing(ray, near);
        if (LookingAt == null && Thing == null)
        {
            LookingAt = Beside();
            near = LookingAt != null ? 0f : near;
        }
        if (LookingAt != null && Thing == null)
        {
            // Not through a glass wall: go in and talk.
            var open = !Physics.Linecast(head.position, LookingAt.HeadPosition, things, QueryTriggerInteraction.Ignore);
            CanTalk = near < talksWithin && open;
            CanCall = !CanTalk && open && LookingAt.Info.where == "office" && LookingAt.IsSeated;
        }
    }

    // Standing next to somebody is enough to talk with them, without aiming at them.
    Worker Beside()
    {
        Worker closest = null;
        var best = besideAngle;
        for (var i = Physics.OverlapSphereNonAlloc(transform.position + Vector3.up, besideWithin, around, people, QueryTriggerInteraction.Collide) - 1; i >= 0; i--)
        {
            var worker = around[i].GetComponentInParent<Worker>();
            var angle = worker != null ? Vector3.Angle(head.forward, worker.HeadPosition - head.position) : 180f;
            if (angle < best)
            {
                best = angle;
                closest = worker;
            }
        }
        return closest;
    }

    // Exactly what the boss looks at, or else something small right beside it.
    void FindThing(Ray ray, float near)
    {
        const float farthest = 2.6f;
        var straight = Physics.Raycast(ray, out var hit, farthest, things, QueryTriggerInteraction.Collide);
        if (straight && hit.distance < near && Pick(hit))
        {
            return;
        }
        if (near > farthest && Physics.SphereCast(ray, 0.12f, out var close, straight ? hit.distance : farthest, things, QueryTriggerInteraction.Collide))
        {
            Pick(close);
        }
    }

    bool Pick(RaycastHit hit)
    {
        var thing = hit.collider.GetComponentInParent<Usable>();
        if (thing == null)
        {
            // Furniture can have several: the seats of a sofa, the taps above the sinks.
            foreach (var part in hit.collider.GetComponentsInChildren<Usable>())
            {
                if (thing == null || (part.transform.position - hit.point).sqrMagnitude < (thing.transform.position - hit.point).sqrMagnitude)
                {
                    thing = part;
                }
            }
        }
        if (thing == null || hit.distance > thing.Range || thing.Prompt(this).Length == 0 && thing.Detail.Length == 0)
        {
            return false;
        }
        Thing = thing;
        target = hit.point;
        return true;
    }
}
