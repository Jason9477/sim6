using UnityEngine;

// A box of biscuits on the island in the snack room. Somebody who comes for a coffee may take one.
// The box is full again each morning.
public class SnackRound : MonoBehaviour
{
    const float Morning = 7f;

    [SerializeField] Transform[] biscuits;      // in the order in which they go
    [SerializeField] Transform stand;           // where somebody stands to take one, facing the box

    int day;
    Worker taker;

    public int Left { get; private set; }
    public Transform Stand => stand;
    public Vector3 Next => biscuits[Mathf.Max(0, Left - 1)].position;

    void Awake()
    {
        day = Today;
        Fill();
    }

    void Update()
    {
        if (day != Today && OfficeTime.Hour >= Morning)
        {
            day = Today;
            Fill();
        }
    }

    static int Today => (int)(OfficeTime.Minutes / (24 * 60.0));

    // One person at a time.
    public bool Reserve(Worker worker)
    {
        if (Left == 0 || taker != null && taker != worker)
        {
            return false;
        }
        taker = worker;
        return true;
    }

    public void Release(Worker worker)
    {
        if (taker == worker)
        {
            taker = null;
        }
    }

    // The biscuit for the hand. The one in the box is gone.
    public Transform Take()
    {
        var biscuit = biscuits[--Left];
        biscuit.gameObject.SetActive(false);
        var taken = Instantiate(biscuit.gameObject, biscuit.position, biscuit.rotation).transform;
        taken.gameObject.SetActive(true);
        return taken;
    }

    void Fill()
    {
        Left = biscuits.Length;
        foreach (var biscuit in biscuits)
        {
            biscuit.gameObject.SetActive(true);
        }
    }
}
