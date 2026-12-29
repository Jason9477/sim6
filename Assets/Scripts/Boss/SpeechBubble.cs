using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One rounded tag with a name and a line of speech.
public class SpeechBubble : MonoBehaviour
{
    [SerializeField] CanvasGroup group;
    [SerializeField] Image back;
    [SerializeField] TMP_Text words;
    [SerializeField] Color normal = new Color(0.05f, 0.07f, 0.09f, 0.82f);
    [SerializeField] Color urgent = new Color(0.5f, 0.28f, 0.03f, 0.92f);
    [SerializeField] Color inner = new Color(0.93f, 0.95f, 0.98f, 0.9f);
    [SerializeField] GameObject trail;      // the small circles that lead to a thought

    [SerializeField] Color talking = new Color(0f, 0.4f, 0.84f, 0.96f);

    string shown = "";

    public RectTransform Rect => (RectTransform)transform;

    void Awake()
    {
        words.font = OfficeFonts.Text;
        group.alpha = 0f;
    }

    public void Think(string line)
    {
        back.color = inner;
        trail.SetActive(true);
        Fit($"<i><color=#39424C>{line}</color></i>");
    }

    public void Write(string person, string line, bool isUrgent)
    {
        back.color = isUrgent ? urgent : normal;
        trail.SetActive(false);
        var next = $"<size=78%><color=#B9C6CE>{person}</color></size>\n<color=#FFFFFF>{line}</color>";
        Fit(next);
    }

    // Over whoever has the floor in a meeting. The words are in the subtitle.
    public void Talking(string person)
    {
        back.color = talking;
        trail.SetActive(false);
        Fit($"<b><color=#FFFFFF>{person}</color></b>");
    }

    void Fit(string next)
    {
        if (next == shown)
        {
            return;
        }
        shown = next;
        words.text = next;
        var size = words.GetPreferredValues(next, 380f, 0f);
        Rect.sizeDelta = new Vector2(Mathf.Min(size.x, 380f) + 36f, size.y + 22f);
    }

    public void Fade(bool visible)
    {
        group.alpha = Mathf.MoveTowards(group.alpha, visible ? 1f : 0f, Time.unscaledDeltaTime * 6f);
    }
}
