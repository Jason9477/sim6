using UnityEngine;

// Somewhere the boss can sit down. It stands on the floor and faces the way the boss will.
public class SitPlace : Usable
{
    [SerializeField] float seatHeight = 0.46f;
    [SerializeField] float eyeAbove = 0.75f;
    [SerializeField] Seat shared;       // the same place, when employees sit there too

    public float SeatHeight => seatHeight;
    public Vector3 Eye => new Vector3(0f, seatHeight + eyeAbove, 0.08f);

    public override string Prompt(BossController boss) => boss.Sitting == null && (shared == null || shared.Occupant == null) ? "Sit down" : "";

    public override void Use(BossController boss) => boss.Sit(this);

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawRay(transform.position + Vector3.up * seatHeight, transform.forward * 0.4f);
    }
}
