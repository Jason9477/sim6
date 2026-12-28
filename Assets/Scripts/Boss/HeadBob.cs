using UnityEngine;

// A small step rhythm while the boss walks, and a short dip when landing. Goes on the camera.
// Only a local offset: BossController sets the head position in Update, so this adds in LateUpdate.
public class HeadBob : MonoBehaviour
{
    public bool On;

    [SerializeField] float stepHeight = 0.008f;     // metres, at most 1 cm
    [SerializeField] float stepSide = 0.004f;
    [SerializeField] float stride = 0.9f;           // metres walked per step cycle
    [SerializeField] float fullSpeed = 1.9f;        // walking speed at full bob
    [SerializeField] float landDip = 0.03f;

    BossController boss;
    CharacterController body;
    Vector3 applied;
    float phase;
    float weight;
    float dip;
    float airborne;

    void Awake()
    {
        boss = GetComponentInParent<BossController>();
        body = GetComponentInParent<CharacterController>();
    }

    void LateUpdate()
    {
        transform.localPosition -= applied;
        if (boss == null || body == null)
        {
            applied = Vector3.zero;
            return;
        }
        var dt = Time.deltaTime;
        var grounded = body.isGrounded;
        if (grounded && airborne > 0.25f)
        {
            dip = landDip;
        }
        airborne = grounded ? 0f : airborne + dt;
        dip = Mathf.Lerp(dip, 0f, 1f - Mathf.Exp(-6f * dt));

        var calm = On && boss.Seated == 0f && boss.Partner == null;
        var pace = calm ? Mathf.Clamp01(boss.Speed / fullSpeed) : 0f;
        weight = Mathf.Lerp(weight, pace, 1f - Mathf.Exp(-6f * dt));
        phase = Mathf.Repeat(phase + boss.Speed * dt / stride, 2f);
        var step = phase * Mathf.PI;

        applied = new Vector3(Mathf.Cos(step) * stepSide * weight, -Mathf.Abs(Mathf.Sin(step)) * stepHeight * weight - dip, 0f);
        transform.localPosition += applied;
    }
}
