using UnityEngine;

// Small things a seated person does now and then: roll the shoulders, rub an eye,
// glance out of the window, tap a finger. Runs after the other bone scripts and adds on top.
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(BodyLanguage))]
[DefaultExecutionOrder(100)]
public class Fidgets : MonoBehaviour
{
    [SerializeField] float minWait = 20f;
    [SerializeField] float maxWait = 60f;
    [SerializeField] float length = 2.5f;

    Animator animator;
    BodyLanguage body;
    Transform spine;
    Transform head;
    Transform leftShoulder;
    Transform rightShoulder;
    Transform rightUpper;
    Transform rightLower;
    bool talking;
    int kind = -1;
    float startedAt;
    float endsAt;
    float nextAt;
    float side = 1f;

    void Awake()
    {
        animator = GetComponent<Animator>();
        body = GetComponent<BodyLanguage>();
        nextAt = Time.time + Random.Range(minWait, maxWait);
    }

    void Start()
    {
        spine = animator.GetBoneTransform(HumanBodyBones.Spine);
        head = animator.GetBoneTransform(HumanBodyBones.Head);
        leftShoulder = animator.GetBoneTransform(HumanBodyBones.LeftShoulder);
        rightShoulder = animator.GetBoneTransform(HumanBodyBones.RightShoulder);
        rightUpper = animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
        rightLower = animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
    }

    // Called when this person starts or stops speaking. Speaking ends any fidget at once.
    public void Talk(bool on)
    {
        talking = on;
        if (on)
        {
            endsAt = 0f;
        }
    }

    void LateUpdate()
    {
        var now = Time.time;
        if (kind >= 0 && (now >= endsAt || talking || body.Playing))
        {
            kind = -1;
            nextAt = now + Random.Range(minWait, maxWait);
        }
        if (kind < 0)
        {
            if (now < nextAt || talking || body.Playing)
            {
                return;
            }
            kind = Random.Range(0, 4);
            startedAt = now;
            endsAt = now + length;
            side = Random.value < 0.5f ? -1f : 1f;
        }
        var t = now - startedAt;
        var phase = t / length;
        var amount = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(Mathf.Min(phase, 1f - phase) / 0.25f));
        switch (kind)
        {
            case 0:
                var roll = Mathf.Sin(phase * Mathf.PI * 2f);
                Turn(leftShoulder, transform.forward, 6f * amount * roll);
                Turn(rightShoulder, transform.forward, -6f * amount * roll);
                break;
            case 1:
                Turn(rightUpper, transform.right, -35f * amount);
                Turn(rightLower, transform.right, -60f * amount);
                Turn(head, transform.right, 8f * amount);
                break;
            case 2:
                Turn(head, transform.up, 20f * amount * side);
                Turn(spine, transform.up, 3f * amount * side);
                break;
            case 3:
                Turn(rightLower, transform.right, 6f * amount * Mathf.Sin(t * 14f));
                break;
        }
    }

    static void Turn(Transform bone, Vector3 axis, float degrees)
    {
        if (bone != null)
        {
            bone.rotation = Quaternion.AngleAxis(degrees, axis) * bone.rotation;
        }
    }
}
