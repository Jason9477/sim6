using UnityEngine;

// A box of biscuits on the snack-room island. Someone who comes for a coffee may take one.
// The box is full again each morning.
public class SnackRound : MonoBehaviour
{
    [SerializeField] int count = 12;
    [SerializeField] GameObject[] biscuits;     // one per biscuit in the box, in order
    [SerializeField] float reach = 2.5f;        // how close a hand must be to take one
    [SerializeField] float morningHour = 7f;
    [SerializeField] float checkEvery = 2f;

    float nextCheck;
    int lastDay;

    public int Left { get; private set; }

    void Awake()
    {
        Left = count;
        lastDay = DayNumber();
        Show();
    }

    void Update()
    {
        if (Time.time < nextCheck)
        {
            return;
        }
        nextCheck = Time.time + checkEvery;
        var day = DayNumber();
        if (day != lastDay && OfficeTime.Hour >= morningHour)
        {
            lastDay = day;
            Left = count;
            Show();
        }
    }

    // False when the box is empty or the hand is too far away.
    public bool Take(Transform hand)
    {
        if (Left <= 0 || hand == null || (hand.position - transform.position).sqrMagnitude > reach * reach)
        {
            return false;
        }
        Left--;
        Show();
        return true;
    }

    static int DayNumber() => (int)(OfficeTime.Minutes / (24 * 60.0));

    void Show()
    {
        for (var i = 0; i < biscuits.Length; i++)
        {
            biscuits[i].SetActive(i < Left);
        }
    }
}
