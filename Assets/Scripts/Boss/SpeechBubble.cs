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

    string shown = "";

    public RectTransform Rect => (RectTransform)transform;

    void Awake()
    {
        words.font = OfficeFonts.Text;
        group.alpha = 0f;
    }

    public void Write(string person, string line, bool isUrgent)
    {
        back.color = isUrgent ? urgent : normal;
        var next = $"<size=78%><color=#B9C6CE>{person}</color></size>\n{line}";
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
