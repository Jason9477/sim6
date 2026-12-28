using System.Collections;
using UnityEngine;

// A drink in the fridge or an apple in the bowl. The boss takes it and finishes it, one press of
// F at a time. Then it is gone, until its place is filled up again while the boss is elsewhere.
public class Snack : Usable
{
    [SerializeField] Fridge fridge;         // has to be open first; none for fruit
    [SerializeField] string taste = "Take a sip";
    [SerializeField] AudioClip sound;
    [SerializeField] Mesh[] stages;         // from whole to finished
    [SerializeField] int tastes = 4;
    [SerializeField] float refillBeyond = 12f;

    [Header("In the hand")]
    [SerializeField] Vector3 held = new Vector3(0.19f, -0.3f, 0.4f);    // from the eyes
    [SerializeField] Vector3 lip = new Vector3(0f, 0.213f, 0f);         // the part that goes to the mouth
    [SerializeField] Vector3 grip = new Vector3(0.05f, 0.08f, -0.05f);  // the wrist
    [SerializeField] float tip = 68f;       // degrees at the first sip; more as it gets empty

    MeshFilter filter;
    Renderer look;
    Collider shape;
    Transform eater;
    Vector3 homeAt;
    Quaternion homeTurn;

    public int Left { get; private set; }
    public string Taste => Left > 0 ? taste : "";
    public AudioClip Sound => sound;
    public Vector3 Held => held;
    public Vector3 Lip => lip;
    public Vector3 Grip => grip;
    public float Tip => tip * Mathf.Lerp(1.35f, 1f, Left / (float)tastes);

    void Awake()
    {
        filter = GetComponent<MeshFilter>();
        look = GetComponent<Renderer>();
        shape = GetComponent<Collider>();
        homeAt = transform.localPosition;
        homeTurn = transform.localRotation;
        Left = tastes;
    }

    public override string Prompt(BossController boss)
    {
        return boss.HandsFull || fridge != null && !fridge.IsOpen ? "" : "Take it";
    }

    public override void Use(BossController boss)
    {
        eater = boss.transform;
        shape.enabled = false;
        boss.HoldSnack(this);
    }

    public void Bite() => Left--;

    // Shows how much is left.
    public void Show() => filter.sharedMesh = stages[(tastes - Left) * (stages.Length - 1) / tastes];

    public void Finish()
    {
        look.enabled = false;
        transform.SetLocalPositionAndRotation(homeAt, homeTurn);
        StartCoroutine(Refill());
    }

    IEnumerator Refill()
    {
        var pause = new WaitForSeconds(5f);
        do
        {
            yield return pause;
        }
        while ((eater.position - transform.position).sqrMagnitude < refillBeyond * refillBeyond);
        Left = tastes;
        Show();
        look.enabled = true;
        shape.enabled = true;
    }
}
