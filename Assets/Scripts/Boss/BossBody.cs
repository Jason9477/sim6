using UnityEngine;

// The boss's own body, seen when looking down: legs that walk, a hand that reaches for
// what F is used on, and the mug.
[RequireComponent(typeof(Animator))]
public class BossBody : MonoBehaviour
{
    [SerializeField] BossController boss;
    [SerializeField] Transform view;
    [SerializeField] Transform mug;
    [SerializeField] Transform[] rightFingers;
    [SerializeField] Vector3 standing = new Vector3(0f, 0f, -0.17f);
    [SerializeField] Vector3 sitting = new Vector3(0f, -0.1f, -0.04f);
    [SerializeField] float sitClipHeight = 0.46f;
    [SerializeField] Transform skull;       // the head bone
    [SerializeField] Vector3 skullFromEyes = new Vector3(0f, -0.13f, -0.2f);

    [Header("Holding the mug, from the eyes")]
    [SerializeField] Vector3 mugAt = new Vector3(0.19f, -0.24f, 0.4f);
    [SerializeField] Vector3 mugAtMouth = new Vector3(0.03f, -0.13f, 0.17f);
    [SerializeField] Vector3 gripAt = new Vector3(0.055f, 0.045f, -0.05f);
    [SerializeField] Vector3 gripTurn = new Vector3(0f, -25f, -80f);
    [SerializeField] float gripCurl = 42f;

    [Header("With somebody, or with something in the hand")]
    [SerializeField] BossTouch touch;
    [SerializeField] BossWeapons weapons;

    static readonly int Speed = Animator.StringToHash("Speed");

    Animator animator;
    Vector3 reachPoint;
    float reachUntil;
    float reach;
    float carry;
    float sipSince = float.NegativeInfinity;
    bool sitPose;
    float armed;
    Vector3 shift;      // keeps the neck behind and below the eyes, whatever the pose

    void Awake() => animator = GetComponent<Animator>();

    void OnEnable()
    {
        boss.Reached += OnReached;
        boss.Sipped += OnSipped;
    }

    void OnDisable()
    {
        boss.Reached -= OnReached;
        boss.Sipped -= OnSipped;
    }

    void OnReached(Vector3 point)
    {
        reachPoint = point;
        reachUntil = Time.time + 0.35f;
    }

    void OnSipped() => sipSince = boss.HasMug ? Time.time : sipSince;

    void Update()
    {
        animator.SetFloat(Speed, boss.Speed, 0.1f, Time.deltaTime);
        var lift = boss.Sitting != null ? boss.Sitting.SeatHeight - sitClipHeight : 0f;
        transform.localPosition = Vector3.Lerp(standing, sitting + Vector3.up * lift, boss.Seated) + shift;
        var sit = boss.Sitting != null;
        if (sit != sitPose)
        {
            sitPose = sit;
            animator.CrossFadeInFixedTime(sit ? "Rest" : "Move", 0.6f);
        }
        reach = Mathf.MoveTowards(reach, Time.time < reachUntil && !boss.HandsFull ? 1f : 0f, Time.deltaTime * 4.5f);
        carry = Mathf.MoveTowards(carry, boss.HasMug ? 1f : 0f, Time.deltaTime * 4f);
        mug.gameObject.SetActive(boss.HasMug);
    }

    void OnAnimatorIK(int layer)
    {
        if (touch.PoseBoss(animator))
        {
            return;
        }
        if (weapons.Grip != null)
        {
            armed = Mathf.MoveTowards(armed, 1f, Time.deltaTime * 5f);
            animator.SetIKPositionWeight(AvatarIKGoal.RightHand, armed);
            animator.SetIKRotationWeight(AvatarIKGoal.RightHand, armed);
            animator.SetIKPosition(AvatarIKGoal.RightHand, weapons.Grip.position);
            animator.SetIKRotation(AvatarIKGoal.RightHand, weapons.Grip.rotation);
            return;
        }
        armed = 0f;
        if (boss.Snack != null)
        {
            return;     // SnackHand has the hand
        }
        // The hand follows the view sideways, but only a little up and down.
        var ahead = Vector3.ProjectOnPlane(view.forward, Vector3.up);
        var facing = Quaternion.LookRotation(ahead.sqrMagnitude > 0.001f ? ahead : transform.forward);
        var pitch = Mathf.DeltaAngle(0f, view.eulerAngles.x);
        var frame = facing * Quaternion.Euler(Mathf.Clamp(pitch, -20f, 35f) * 0.6f, 0f, 0f);

        var sip = Mathf.Sin(Mathf.Clamp01((Time.time - sipSince) / 1.6f) * Mathf.PI);
        var held = view.position + frame * Vector3.Lerp(mugAt, mugAtMouth, sip);
        var tilt = facing * Quaternion.Euler(-38f * sip, 0f, 0f);
        mug.SetPositionAndRotation(held, tilt * Quaternion.Euler(0f, 90f, 0f));

        var weight = Mathf.Max(carry, Mathf.SmoothStep(0f, 1f, reach));
        var hand = boss.HasMug ? held + tilt * gripAt : reachPoint - ahead.normalized * 0.12f;
        var turn = boss.HasMug ? tilt * Quaternion.Euler(gripTurn) : facing * Quaternion.Euler(-35f, 0f, 0f);
        animator.SetIKPositionWeight(AvatarIKGoal.RightHand, weight);
        animator.SetIKRotationWeight(AvatarIKGoal.RightHand, weight);
        animator.SetIKPosition(AvatarIKGoal.RightHand, hand);
        animator.SetIKRotation(AvatarIKGoal.RightHand, turn);
    }

    void LateUpdate()
    {
        // The view must never end up inside the clothes. On their feet only the horizontal
        // distance is corrected, so the shoes stay on the floor.
        var parent = transform.parent.rotation;
        var miss = Quaternion.Inverse(parent) * (view.position + parent * skullFromEyes - skull.position);
        miss.y = boss.Seated > 0f ? miss.y * boss.Seated : -shift.y;
        shift = Vector3.ClampMagnitude(shift + miss * (1f - Mathf.Exp(-14f * Time.deltaTime)), 0.7f);

        foreach (var finger in rightFingers)
        {
            finger.localRotation *= Quaternion.Euler(0f, 0f, -gripCurl * Mathf.Max(carry, armed * 1.25f, touch.Curl(finger)));
        }
    }
}
