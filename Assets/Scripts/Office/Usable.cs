using UnityEngine;

// Something the boss can use by looking at it from close by and pressing F.
public abstract class Usable : MonoBehaviour
{
    [SerializeField] protected string title = "";
    [SerializeField] float range = 2.2f;

    public float Range => range;
    public virtual string Title => title;
    public virtual string Detail => "";

    // What F would do now, or "" when there is nothing to do.
    public abstract string Prompt(BossController boss);

    public abstract void Use(BossController boss);
}
