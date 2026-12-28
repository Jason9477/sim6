using System.Collections;
using TMPro;
using UnityEngine;

// The phone on the boss's desk. F calls the secretary, wherever she is: it rings twice, she
// answers, and the normal conversation opens on the loudspeaker.
public class DeskPhone : Usable
{
    [SerializeField] OfficeFloor floor;
    [SerializeField] AudioSource ring;      // two rings, as the caller hears them
    [SerializeField] AudioSource click;     // the line opens or closes
    [SerializeField] GameObject signal;     // the small green light
    [SerializeField] TMP_Text display;
    [SerializeField] float near = 4.5f;     // nobody calls a person this close
    [SerializeField] float away = 3.5f;     // walking this far off while it rings ends the call

    BossController caller;      // from the first ring until they hang up

    bool IsHere => Within(floor.Secretary.transform, near);

    public override string Detail => caller != null ? "Calling Vicky" : IsHere ? "Vicky is right here" : "";

    void Awake()
    {
        display.font = OfficeFonts.Text;
        Show("Vicky", false);
    }

    void OnDisable()
    {
        if (caller != null)
        {
            caller.ConversationChanged -= OnConversation;
        }
        caller = null;
    }

    public override string Prompt(BossController boss) => caller != null ? "Hang up" : IsHere ? "" : "Call Vicky";

    public override void Use(BossController boss)
    {
        if (caller != null)
        {
            HangUp();
        }
        else if (!IsHere)
        {
            caller = boss;
            StartCoroutine(Call());
        }
    }

    IEnumerator Call()
    {
        Show("Calling Vicky", true);
        ring.Play();
        for (var time = 0f; time < ring.clip.length; time += Time.deltaTime)
        {
            yield return null;
            if (caller.Busy || !Within(caller.transform, away))
            {
                HangUp();
                yield break;
            }
        }
        Show("On the line", true);
        click.Play();
        caller.ConversationChanged += OnConversation;
        caller.StartTalking(floor.Secretary, true);
    }

    void OnConversation(Worker partner)
    {
        if (partner == null)
        {
            HangUp();
        }
    }

    void HangUp()
    {
        StopAllCoroutines();
        caller.ConversationChanged -= OnConversation;
        caller = null;
        ring.Stop();
        click.Play();
        Show("Vicky", false);
    }

    void Show(string words, bool open)
    {
        display.text = words;
        signal.SetActive(open);
    }

    bool Within(Transform person, float distance) => (person.position - transform.position).sqrMagnitude < distance * distance;
}
