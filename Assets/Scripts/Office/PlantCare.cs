using UnityEngine;

// A plant whose leaves hang a little when nobody has watered it for two office days.
// They stand up again slowly after somebody waters it.
public class PlantCare : MonoBehaviour
{
    const double ThirstyAfter = 2 * 24 * 60;     // office minutes without water

    [SerializeField] Transform leaves;
    [SerializeField] float maxTilt = 6f;         // degrees the leaves hang
    [SerializeField] float maxSquash = 0.03f;    // how much shorter the leaves get when they hang
    [SerializeField] float sinkSpeed = 0.15f;    // per second, how fast they hang
    [SerializeField] float riseSpeed = 0.05f;    // per second, how slowly they stand up

    Quaternion restRotation;
    Vector3 restScale;
    double watered;
    float droop;

    void Awake()
    {
        restRotation = leaves.localRotation;
        restScale = leaves.localScale;
        watered = OfficeTime.Minutes;
    }

    void Update()
    {
        var target = OfficeTime.Minutes - watered >= ThirstyAfter ? 1f : 0f;
        var speed = target > droop ? sinkSpeed : riseSpeed;
        droop = Mathf.MoveTowards(droop, target, speed * Time.deltaTime);
        var eased = Mathf.SmoothStep(0f, 1f, droop);
        leaves.localRotation = restRotation * Quaternion.Euler(eased * maxTilt, 0f, 0f);
        leaves.localScale = new Vector3(restScale.x, restScale.y * (1f - eased * maxSquash), restScale.z);
    }

    public void Water()
    {
        watered = OfficeTime.Minutes;
    }
}
