using System.Text;
using TMPro;
using UnityEngine;

// The list of things to do with the person in front of the boss, while E has it open.
public class TouchList : MonoBehaviour
{
    [SerializeField] BossTouch touch;
    [SerializeField] BossController boss;
    [SerializeField] CanvasGroup group;
    [SerializeField] TMP_Text words;

    readonly StringBuilder text = new StringBuilder();
    Worker shownFor;
    bool wasOpen;

    void Update()
    {
        var open = touch.Open && boss.LookingAt != null;
        if (open && (!wasOpen || shownFor != boss.LookingAt))
        {
            shownFor = boss.LookingAt;
            text.Clear();
            for (var i = 0; i < BossTouch.Choices.Length; i++)
            {
                text.Append(i > 0 ? "\n" : "").Append("<b>").Append(i + 1).Append("</b><space=0.8em>").Append(touch.Label(i, shownFor));
            }
            words.SetText(text);
        }
        wasOpen = open;
        group.alpha = Mathf.MoveTowards(group.alpha, open ? 1f : 0f, Time.unscaledDeltaTime * 8f);
    }
}
