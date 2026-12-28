using UnityEngine;

// Somewhere to spend a break: the coffee machine, a plant, or a window.
// Whoever goes there faces +Z.
public class Spot : MonoBehaviour
{
    [SerializeField] string activity = "coffee";
    [SerializeField] string pose = "Stand";

    public string Activity => activity;
    public string Pose => pose;
    public Worker Occupant { get; set; }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.2f);
        Gizmos.DrawRay(transform.position + Vector3.up, transform.forward * 0.4f);
    }
}
