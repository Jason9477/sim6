using UnityEngine;

// A spot on a table for the boss's mug. On the boss's own desk, employees put coffee here.
public class CupPlace : Usable
{
    [SerializeField] GameObject mug;
    [SerializeField] Transform stand;       // where someone stands to put a mug down

    int sips = -1;      // left in the mug here; -1 = no mug

    public Transform Stand => stand;

    public override string Title => sips > 0 ? "Coffee" : sips == 0 ? "Empty Cup" : title;

    void Awake() => Put(-1);

    public void Fill() => Put(BossController.FullMug);

    void Put(int left)
    {
        sips = left;
        mug.SetActive(sips >= 0);
    }

    public override string Prompt(BossController boss)
    {
        return boss.Snack != null ? "" : boss.HasMug ? sips < 0 ? "Put the cup down" : "" : sips > 0 ? "Pick up the coffee" : sips == 0 ? "Pick up the cup" : "";
    }

    public override void Use(BossController boss)
    {
        if (boss.HasMug)
        {
            Put(boss.GiveMug());
        }
        else
        {
            boss.TakeMug(sips);
            Put(-1);
        }
    }
}
