using UnityEngine;

// The boss's right hand while there is a snack in it: takes it from its place, lifts it to the
// mouth, and lowers what is left out of view. BossBody has the hand the rest of the time.
[RequireComponent(typeof(Animator))]
public class SnackHand : MonoBehaviour
{
    [SerializeField] BossController boss;
    [SerializeField] Transform view;
    [SerializeField] Transform[] fingers;
    [SerializeField] AudioSource sound;

    [Header("Seconds")]
    [SerializeField] float reachSeconds = 0.3f;
    [SerializeField] float carrySeconds = 0.5f;
    [SerializeField] float riseSeconds = 0.5f;
    [SerializeField] float tasteSeconds = 1.6f;
    [SerializeField] float awaySeconds = 0.5f;

    [Header("From the eyes")]
    [SerializeField] Vector3 lips = new Vector3(0.005f, -0.07f, 0.1f);
    [SerializeField] Vector3 gripTurn = new Vector3(0f, -25f, -80f);
    [SerializeField] float gripCurl = 42f;

    Animator animator;
    Snack snack;
    Vector3 fromAt;
    Quaternion fromTurn;
    float takenAt;
    float tasteAt;
    float weight;
    bool rising;        // on the way to the mouth

    void Awake() => animator = GetComponent<Animator>();

    void OnEnable() => boss.Sipped += OnSipped;

    void OnDisable() => boss.Sipped -= OnSipped;

    // One at a time: F does nothing until the last sip is down.
    void OnSipped()
    {
        if (snack == null || snack.Left == 0 || Time.time < takenAt + reachSeconds + carrySeconds || Time.time < tasteAt + tasteSeconds)
        {
            return;
        }
        tasteAt = Time.time;
        rising = true;
        snack.Bite();
    }

    void Update()
    {
        if (boss.Snack == null)
        {
            return;
        }
        if (snack == null)
        {
            snack = boss.Snack;
            fromAt = snack.transform.position;
            fromTurn = snack.transform.rotation;
            takenAt = Time.time;
            tasteAt = float.NegativeInfinity;
            rising = false;
        }
        if (rising && Time.time > tasteAt + riseSeconds)
        {
            rising = false;
            snack.Show();
            if (snack.Sound != null)
            {
                sound.PlayOneShot(snack.Sound);
            }
        }
        if (snack.Left == 0 && Time.time > tasteAt + tasteSeconds + awaySeconds)
        {
            snack.Finish();
            boss.HoldSnack(null);
            snack = null;
            weight = 0f;
        }
    }

    void OnAnimatorIK(int layer)
    {
        if (snack == null)
        {
            return;
        }
        // The same frame as for the mug: it follows the view sideways, but only a little up and down.
        var ahead = Vector3.ProjectOnPlane(view.forward, Vector3.up);
        var facing = Quaternion.LookRotation(ahead.sqrMagnitude > 0.001f ? ahead : transform.forward);
        var pitch = Mathf.DeltaAngle(0f, view.eulerAngles.x);
        var frame = facing * Quaternion.Euler(Mathf.Clamp(pitch, -20f, 35f) * 0.6f, 0f, 0f);

        var held = Time.time - takenAt;
        var sip = Time.time - tasteAt;
        var lift = Mathf.SmoothStep(0f, 1f, (held - reachSeconds) / carrySeconds);
        var up = Mathf.SmoothStep(0f, 1f, Mathf.Min(sip, tasteSeconds - sip) / riseSeconds);
        var away = snack.Left == 0 ? Mathf.SmoothStep(0f, 1f, (sip - tasteSeconds) / awaySeconds) : 0f;
        weight = Mathf.SmoothStep(0f, 1f, held / reachSeconds) * (1f - away);

        var tilt = facing * Quaternion.Euler(-snack.Tip * up, 0f, 0f);
        var low = view.position + frame * (snack.Held + Vector3.down * (0.45f * away));
        var high = view.position + frame * lips - tilt * snack.Lip;
        // Up a little on the way, so that it clears the shelf and the rim of the bowl.
        var at = Vector3.Lerp(fromAt, Vector3.Lerp(low, high, up), lift) + Vector3.up * (0.06f * Mathf.Sin(lift * Mathf.PI));
        snack.transform.SetPositionAndRotation(at, Quaternion.Slerp(fromTurn, tilt, lift));

        animator.SetIKPositionWeight(AvatarIKGoal.RightHand, weight);
        animator.SetIKRotationWeight(AvatarIKGoal.RightHand, weight);
        animator.SetIKPosition(AvatarIKGoal.RightHand, at + tilt * snack.Grip);
        animator.SetIKRotation(AvatarIKGoal.RightHand, tilt * Quaternion.Euler(gripTurn));
    }

    void LateUpdate()
    {
        if (snack == null)
        {
            return;
        }
        foreach (var finger in fingers)
        {
            finger.localRotation *= Quaternion.Euler(0f, 0f, -gripCurl * weight);
        }
    }
}
