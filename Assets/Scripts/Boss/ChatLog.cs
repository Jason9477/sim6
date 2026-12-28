using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// A conversation as message bubbles: the boss on the right, everybody else on the left.
public class ChatLog : MonoBehaviour
{
    [SerializeField] ScrollRect scroll;
    [SerializeField] ChatBubble template;
    [SerializeField] float widest = 420f;

    readonly List<ChatBubble> bubbles = new List<ChatBubble>();
    ChatBubble waiting;
    int count;
    float nextDot;
    int dots;

    void Awake() => template.gameObject.SetActive(false);

    public void Clear()
    {
        count = 0;
        foreach (var bubble in bubbles)
        {
            bubble.gameObject.SetActive(false);
        }
        Wait(false);
    }

    public void Add(bool mine, string from, string words)
    {
        if (count == bubbles.Count)
        {
            bubbles.Add(Instantiate(template, template.transform.parent));
        }
        bubbles[count].transform.SetSiblingIndex(count + 1);    // the template is the first
        bubbles[count++].Show(mine, from, words.Trim(), widest);
        ToEnd();
    }

    // Puts words in the first bubble of that side that was still waiting for its translation.
    public void Fill(bool mine, string words)
    {
        for (var i = 0; i < count; i++)
        {
            if (bubbles[i].Mine == mine && bubbles[i].Words == "\u2026")
            {
                bubbles[i].Show(mine, "", words.Trim(), widest);
                ToEnd();
                return;
            }
        }
    }

    // Three dots while the other side is thinking of an answer.
    public void Wait(bool on)
    {
        if (on && waiting == null)
        {
            waiting = Instantiate(template, template.transform.parent);
        }
        if (waiting == null)
        {
            return;
        }
        waiting.gameObject.SetActive(on);
        if (on)
        {
            waiting.transform.SetAsLastSibling();
            nextDot = 0f;
            Update();
            ToEnd();
        }
    }

    public void ToEnd()
    {
        LayoutRebuilder.ForceRebuildLayoutImmediate(scroll.content);
        Canvas.ForceUpdateCanvases();
        scroll.verticalNormalizedPosition = 0f;
    }

    void Update()
    {
        if (waiting != null && waiting.gameObject.activeSelf && Time.unscaledTime >= nextDot)
        {
            nextDot = Time.unscaledTime + 0.4f;
            dots = dots % 3 + 1;
            waiting.Show(false, "", new string('\u2022', dots) + new string('\u2002', 3 - dots), widest);
        }
    }
}
