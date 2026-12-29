using UnityEngine;

// Two people stand close: this one holds out a phone, the other leans in and laughs, then both go back.
// The phone itself is PocketPhone on the same object. The other person's body is leaned here, after the animation.
public class ShowPhone : MonoBehaviour
{
    const float Leaning = 1f;      // seconds to lean in
    const float Holding = 4f;      // seconds when the lean stays and the laugh plays
    const float Done = 5f;         // seconds until both are back
    const float Bend = 18f;        // degrees the other person bends forward at most

    PocketPhone phone;
    Transform other;
    BodyLanguage otherBody;
    Transform spine;
    Transform chest;
    bool laughed;
    float startedAt = float.NegativeInfinity;

    public bool Showing => Time.time < startedAt + Done;

    public void Begin(Transform other)
    {
        if (Showing || other == null)
        {
            return;
        }
        var animator = other.GetComponent<Animator>();
        if (animator == null)
        {
            return;
        }
        this.other = other;
        otherBody = other.GetComponent<BodyLanguage>();
        spine = animator.GetBoneTransform(HumanBodyBones.Spine);
        chest = animator.GetBoneTransform(HumanBodyBones.Chest) ?? spine;
        phone = GetComponent<PocketPhone>();
        if (phone != null)
        {
            phone.Look();
        }
        laughed = false;
        startedAt = Time.time;
    }

    void LateUpdate()
    {
        if (!Showing || spine == null)
        {
            return;
        }
        var t = Time.time - startedAt;
        if (!laughed && t >= Leaning)
        {
            laughed = true;
            if (otherBody != null)
            {
                otherBody.Play("laugh");
            }
        }
        var amount = Amount(t);
        spine.rotation = Quaternion.AngleAxis(Bend * 0.4f * amount, other.right) * spine.rotation;
        chest.rotation = Quaternion.AngleAxis(Bend * 0.6f * amount, other.right) * chest.rotation;
    }

    // 0 at rest, 1 while leaning in, easing in and out.
    static float Amount(float t)
    {
        if (t < Leaning)
        {
            return Mathf.SmoothStep(0f, 1f, t / Leaning);
        }
        if (t < Holding)
        {
            return 1f;
        }
        return Mathf.SmoothStep(1f, 0f, Mathf.Clamp01((t - Holding) / (Done - Holding)));
    }
}
