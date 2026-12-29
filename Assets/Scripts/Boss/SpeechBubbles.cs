using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Draws what employees say above their heads. Anyone waiting for the boss's
// approval gets an amber tag that can be seen from anywhere in the office.
public class SpeechBubbles : MonoBehaviour
{
    [SerializeField] OfficeFloor floor;
    [SerializeField] BossController boss;
    [SerializeField] SpeechBubble template;
    [SerializeField] LayerMask walls;
    [SerializeField] float hearing = 7.5f;

    readonly Dictionary<ISpeaker, SpeechBubble> bubbles = new Dictionary<ISpeaker, SpeechBubble>();
    readonly List<ISpeaker> gone = new List<ISpeaker>();
    RectTransform area;

    CanvasGroup seen;

    void Awake()
    {
        seen = GetComponent<CanvasGroup>();
        area = (RectTransform)transform;
        template.gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        seen.alpha = Mathf.MoveTowards(seen.alpha, boss.Page != null ? 0f : 1f, Time.deltaTime * 4f);     // nothing over what the boss reads
        var view = Camera.main;
        if (view == null)
        {
            return;
        }
        gone.Clear();
        foreach (var speaker in bubbles.Keys)
        {
            // They went home: Unity objects compare equal to null once destroyed.
            if (speaker as Object == null)
            {
                gone.Add(speaker);
            }
        }
        foreach (var speaker in gone)
        {
            Destroy(bubbles[speaker].gameObject);
            bubbles.Remove(speaker);
        }
        foreach (var worker in floor.Everyone)
        {
            Draw(view, worker);
        }
    }

    void Draw(Camera view, ISpeaker speaker)
    {
        if (!bubbles.TryGetValue(speaker, out var bubble))
        {
            bubble = Instantiate(template, transform);
            bubble.gameObject.SetActive(true);
            bubbles[speaker] = bubble;
        }
        var head = speaker.HeadPosition + Vector3.up * 0.3f;
        var at = view.WorldToViewportPoint(head);
        var distance = Vector3.Distance(view.transform.position, head);
        var waiting = speaker.Urgent;
        var hasFloor = floor.Meeting && speaker.Line.Length > 0 && ReferenceEquals(speaker, floor.Speaker);
        var heard = !hasFloor && speaker.Line.Length > 0 && distance < hearing && !Physics.Linecast(view.transform.position, head, walls, QueryTriggerInteraction.Ignore);
        // The boss can tell what somebody is thinking by looking at them.
        var thinks = !heard && !hasFloor && !waiting && speaker.Thought.Length > 0 && distance < hearing && ReferenceEquals(speaker, boss.LookingAt);
        var visible = at.z > 0.2f && (!boss.Busy || hasFloor && boss.MeetingTyping) && (hasFloor || waiting || heard || thinks);

        if (visible)
        {
            if (hasFloor)
            {
                bubble.Talking(speaker.Name);
            }
            else if (thinks)
            {
                bubble.Think(speaker.Thought);
            }
            else
            {
                bubble.Write(speaker.Name, heard ? speaker.Line : "Needs your approval", waiting);
            }
            var size = area.rect.size;
            bubble.Rect.anchoredPosition = new Vector2((at.x - 0.5f) * size.x, (at.y - 0.5f) * size.y);
            bubble.Rect.localScale = Vector3.one * (hasFloor ? 1.25f : 1f) * Mathf.Lerp(1f, 0.72f, Mathf.InverseLerp(2f, hearing, distance));
        }
        bubble.Fade(visible);
    }
}
