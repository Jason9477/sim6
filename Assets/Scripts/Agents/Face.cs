using UnityEngine;

// Moves the face: blinking, a smile, and the mouth while talking. Every bone starts from
// where it was modeled, so nothing adds up or stays open.
[DefaultExecutionOrder(50)]
public class Face : MonoBehaviour
{
    const float BlinkLength = 0.16f;

    [SerializeField] Transform jaw;
    [SerializeField] Transform[] corners;       // left, right
    [SerializeField] Transform[] cheeks;
    [SerializeField] Transform[] lips;          // the lower lip, beside the middle
    [SerializeField] Transform[] eyelids;
    [SerializeField] float jawOpen = -3.6f;
    [SerializeField, Range(0f, 1f)] float friendly = 0.35f;     // how much they smile by themselves

    struct Part
    {
        public Transform bone;
        public Vector3 rest;
        public Vector3 moved;       // by a full smile, or by closed eyes
    }

    Part[] smiling;
    Part[] closing;
    Quaternion jawRest;
    float smile;
    float nextBlink;

    public float Talk { get; set; }
    public float Smile { get; set; }

    void Awake()
    {
        smiling = new Part[corners.Length + cheeks.Length + lips.Length];
        var next = 0;
        for (var side = 0; side < 2; side++)
        {
            var outward = transform.right * (side == 0 ? -0.0025f : 0.0025f);
            smiling[next++] = Moved(corners[side], transform.up * 0.0035f + outward - transform.forward * 0.001f);
            smiling[next++] = Moved(cheeks[side], transform.up * 0.002f);
            smiling[next++] = Moved(lips[side], transform.up * 0.001f);
        }
        closing = System.Array.ConvertAll(eyelids, lid => Moved(lid, transform.up * -0.009f));
        jawRest = jaw.localRotation;
        smile = friendly;
        nextBlink = Time.time + Random.Range(1f, 4f);
    }

    static Part Moved(Transform bone, Vector3 by)
    {
        return new Part { bone = bone, rest = bone.localPosition, moved = bone.parent.InverseTransformVector(by) };
    }

    void LateUpdate()
    {
        smile = Mathf.Lerp(smile, Mathf.Clamp01(friendly + Smile), 1f - Mathf.Exp(-4f * Time.deltaTime));
        foreach (var part in smiling)
        {
            part.bone.localPosition = part.rest + part.moved * smile;
        }
        jaw.localRotation = jawRest * Quaternion.Euler(0f, 0f, jawOpen * Talk);

        if (Time.time > nextBlink + BlinkLength)
        {
            nextBlink = Time.time + Random.Range(2f, 5.5f);
        }
        var closed = Time.time > nextBlink ? Mathf.Sin((Time.time - nextBlink) / BlinkLength * Mathf.PI) : 0f;
        foreach (var lid in closing)
        {
            lid.bone.localPosition = lid.rest + lid.moved * closed;
        }
    }
}
