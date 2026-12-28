using System;
using System.Collections.Generic;
using UnityEngine;

// Counts paper balls that come to rest in a bin. Scored says how many in a row; a miss starts again at 0.
public class BinShot : MonoBehaviour
{
    const float Within = 0.25f;

    public event Action<int> Scored;

    Transform[] bins;
    int streak;

    void Start()
    {
        var found = new List<Transform>();
        foreach (var t in FindObjectsByType<Transform>(FindObjectsSortMode.None))
        {
            if (t.name == "Bin")
            {
                found.Add(t);
            }
        }
        bins = found.ToArray();
    }

    // Call once for each ball thrown, so that its landing is counted.
    public void Watch(PaperBall paper)
    {
        paper.Landed += () => Check(paper.transform.position);
    }

    void Check(Vector3 at)
    {
        var inside = false;
        for (var i = 0; i < bins.Length; i++)
        {
            if (Vector3.Distance(at, bins[i].position) <= Within)
            {
                inside = true;
                break;
            }
        }
        streak = inside ? streak + 1 : 0;
        Scored?.Invoke(streak);
    }
}
