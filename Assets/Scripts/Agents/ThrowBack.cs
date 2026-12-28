using System.Collections;
using UnityEngine;

// Somebody hit by a paper ball sometimes throws one back at the boss, from the right hand.
[RequireComponent(typeof(Worker), typeof(Animator))]
public class ThrowBack : MonoBehaviour
{
    [SerializeField] float chance = 0.4f;
    [SerializeField] float minWait = 1f;
    [SerializeField] float maxWait = 2f;

    const float Reach = 9f;         // metres per second, as the boss's throws
    const float Beside = 0.2f;      // metres to the boss's right, beside the head

    Worker worker;
    Animator animator;

    void Awake()
    {
        worker = GetComponent<Worker>();
        animator = GetComponent<Animator>();
    }

    public void Hit(Transform boss, PaperBall ball)
    {
        if (Random.value < chance)
        {
            StartCoroutine(ThrowLater(boss, ball));
        }
    }

    IEnumerator ThrowLater(Transform boss, PaperBall ball)
    {
        yield return new WaitForSeconds(Random.Range(minWait, maxWait));
        if (worker.IsDown || worker.InMeeting || worker.Line.Length > 0)
        {
            yield break;
        }
        var hand = animator.GetBoneTransform(HumanBodyBones.RightHand);
        if (hand == null || boss == null)
        {
            yield break;
        }
        var from = hand.position;
        var to = boss.position + boss.right * Beside;
        var copy = Instantiate(ball, from, Random.rotation);
        copy.gameObject.SetActive(true);
        copy.Throw(to, Mathf.Max(0.35f, Vector3.Distance(from, to) / Reach));
    }
}
