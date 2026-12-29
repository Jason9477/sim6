using TMPro;
using UnityEngine;

// A folded card on somebody's desk, signed by the coworkers who like them. The boss can read it.
public class GreetingCard : Usable
{
    static readonly Vector2 Size = new Vector2(0.105f, 0.148f);

    static Material paper;

    string text = "";

    public static GreetingCard Create(Transform desk, Vector3 at)
    {
        var card = new GameObject("Card").AddComponent<GreetingCard>();
        card.transform.SetParent(desk, false);
        card.transform.SetLocalPositionAndRotation(at, Quaternion.Euler(0f, 18f, 0f));
        if (paper == null)
        {
            paper = OfficeMaterials.Lit();
            paper.color = new Color(0.97f, 0.96f, 0.93f);
        }
        card.Leaf(14f);
        card.Leaf(-14f);
        var words = new GameObject("Front").AddComponent<TextMeshPro>();
        words.transform.SetParent(card.transform, false);
        words.transform.SetLocalPositionAndRotation(new Vector3(0f, Size.y * 0.5f, -Size.y * 0.5f * Mathf.Sin(14f * Mathf.Deg2Rad) - 0.0015f), Quaternion.Euler(14f, 0f, 0f));
        words.rectTransform.sizeDelta = Size * 0.86f;
        words.font = OfficeFonts.Hand;
        words.fontSize = 0.2f;
        words.color = ScreenLook.Ink;
        words.alignment = TextAlignmentOptions.Center;
        words.text = "Get well\nsoon!";
        var box = card.gameObject.AddComponent<BoxCollider>();
        box.center = new Vector3(0f, Size.y / 2f, 0f);
        box.size = new Vector3(Size.x, Size.y, 0.08f);
        return card;
    }

    void Leaf(float tilt)
    {
        var leaf = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
        Destroy(leaf.GetComponent<Collider>());
        leaf.SetParent(transform, false);
        leaf.localScale = new Vector3(Size.x, Size.y, 0.0012f);
        leaf.SetLocalPositionAndRotation(new Vector3(0f, Size.y * 0.5f * Mathf.Cos(tilt * Mathf.Deg2Rad), -Size.y * 0.5f * Mathf.Sin(tilt * Mathf.Deg2Rad)), Quaternion.Euler(tilt, 0f, 0f));
        leaf.GetComponent<Renderer>().sharedMaterial = paper;
    }

    public void Write(string recipient, string[] lines)
    {
        title = "A card for " + recipient;
        text = "<noparse>" + string.Join("\n\n", lines) + "</noparse>";
    }

    public override string Prompt(BossController boss) => boss.HandsFull ? "" : "Read it";

    public override void Use(BossController boss)
    {
        var page = OfficePage.Create(title, text);
        boss.TakePage(page, transform.position + Vector3.up * 0.1f);
    }
}
