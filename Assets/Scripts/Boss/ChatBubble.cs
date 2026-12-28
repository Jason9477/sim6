using TMPro;
using UnityEngine;
using UnityEngine.UI;

// One message in a ChatLog.
public class ChatBubble : MonoBehaviour
{
    [SerializeField] HorizontalLayoutGroup row;
    [SerializeField] Image back;
    [SerializeField] TMP_Text sender;
    [SerializeField] TMP_Text words;
    [SerializeField] LayoutElement width;
    [SerializeField] Color own = new Color(0f, 0.4f, 0.84f);
    [SerializeField] Color other = new Color(0.905f, 0.915f, 0.93f);
    [SerializeField] Color ownInk = Color.white;
    [SerializeField] Color otherInk = new Color(0.11f, 0.12f, 0.13f);

    public bool Mine { get; private set; }
    public string Words => words.text;

    void Awake()
    {
        sender.font = OfficeFonts.Text;
        words.font = OfficeFonts.Text;
        words.richText = false;     // it is what somebody typed, not markup
    }

    // from: written above the bubble, or empty.
    public void Show(bool mine, string from, string text, float widest)
    {
        gameObject.SetActive(true);
        Mine = mine;
        row.childAlignment = mine ? TextAnchor.UpperRight : TextAnchor.UpperLeft;
        back.color = mine ? own : other;
        words.color = mine ? ownInk : otherInk;
        sender.color = mine ? new Color(1f, 1f, 1f, 0.75f) : new Color(0.38f, 0.41f, 0.45f);
        sender.text = from;
        sender.gameObject.SetActive(from.Length > 0);
        words.text = text;
        var room = Mathf.Max(words.GetPreferredValues(text, widest, 0f).x, from.Length > 0 ? sender.GetPreferredValues(from).x : 0f);
        width.preferredWidth = Mathf.Min(widest, Mathf.Ceil(room) + 5f);
    }
}
