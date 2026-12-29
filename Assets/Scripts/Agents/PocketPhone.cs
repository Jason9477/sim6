using UnityEngine;

// Somebody's own phone: out of the pocket when the boss writes to them, and now and then
// while they stand around with nobody to talk to. Worker calls Pose with its other poses.
public class PocketPhone : MonoBehaviour
{
    const float Length = 5.5f;

    static readonly Vector3 Size = new Vector3(0.072f, 0.148f, 0.009f);

    Transform phone;
    Material glass;
    float since = float.NegativeInfinity;
    float nextIdle;
    float weight;

    void Awake() => nextIdle = Time.time + Random.Range(20f, 90f);

    void OnDestroy() => Destroy(glass);

    public void Look() => since = Time.time;

    // free: the right hand has nothing else to do. alone: standing around.
    public void Pose(Animator animator, HandReach hands, Transform head, bool free, bool alone)
    {
        if (alone && free && Time.time > nextIdle)
        {
            nextIdle = Time.time + Random.Range(35f, 120f);
            Look();
        }
        weight = Mathf.MoveTowards(weight, free && Time.time < since + Length ? 1f : 0f, Time.deltaTime * 2.2f);
        if (phone != null)
        {
            phone.gameObject.SetActive(weight > 0.35f);
        }
        if (weight <= 0f)
        {
            return;
        }
        if (phone == null)
        {
            Make();
        }
        var eased = Mathf.SmoothStep(0f, 1f, weight);
        var at = head.position + transform.rotation * new Vector3(0.08f, -0.3f, 0.3f);
        var face = Quaternion.LookRotation(at - head.position - Vector3.up * 0.05f, Vector3.up);     // the screen towards the eyes
        phone.SetPositionAndRotation(at, face);
        hands.Reach(true, at + face * new Vector3(0f, -0.035f, 0.012f), face * Quaternion.LookRotation(new Vector3(-0.35f, 1f, 0.25f), new Vector3(-1f, -0.35f, 0f)), eased);
        animator.SetLookAtWeight(eased, 0.05f, 0.8f, 0.8f, 0.6f);
        animator.SetLookAtPosition(at);
    }

    void Make()
    {
        phone = new GameObject("Pocket Phone").transform;
        phone.SetParent(transform, false);
        glass = OfficeMaterials.Lit();
        glass.color = new Color(0.03f, 0.03f, 0.035f);
        glass.SetFloat("_Smoothness", 0.8f);
        var back = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(back.GetComponent<Collider>());
        back.transform.SetParent(phone, false);
        back.transform.localScale = Size;
        back.GetComponent<Renderer>().sharedMaterial = glass;
    }
}
