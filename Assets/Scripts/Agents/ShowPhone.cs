using UnityEngine;

// A coworker holds out a phone: this person bends over to it, laughs, and straightens up again.
// Worker calls Bones after the animation, with its other poses.
public class ShowPhone : MonoBehaviour
{
    public const float Length = 5f;

    const float Leaning = 1f;       // seconds to bend over, and to come back
    const float Bend = 18f;

    Transform holder;
    Transform spine;
    Transform chest;
    BodyLanguage body;
    bool laughed;
    float startedAt = float.NegativeInfinity;

    void Awake()
    {
        var animator = GetComponent<Animator>();
        spine = animator.GetBoneTransform(HumanBodyBones.Spine);
        chest = animator.GetBoneTransform(HumanBodyBones.Chest);
        chest = chest != null ? chest : spine;
        body = GetComponent<BodyLanguage>();
    }

    public void Look(Transform phoneHolder)
    {
        holder = phoneHolder;
        laughed = false;
        startedAt = Time.time;
    }

    public void Bones()
    {
        var time = Time.time - startedAt;
        if (time > Length || holder == null)
        {
            return;
        }
        if (!laughed && time > Length * 0.45f)
        {
            laughed = true;
            body.Play("laugh");
        }
        var amount = Mathf.SmoothStep(0f, 1f, Mathf.Min(time, Length - time) / Leaning);
        var way = Vector3.ProjectOnPlane(holder.position - transform.position, Vector3.up).normalized;
        var axis = Vector3.Cross(Vector3.up, way);
        spine.rotation = Quaternion.AngleAxis(Bend * 0.4f * amount, axis) * spine.rotation;
        chest.rotation = Quaternion.AngleAxis(Bend * 0.6f * amount, axis) * chest.rotation;
    }
}
