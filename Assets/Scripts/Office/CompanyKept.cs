using System.Collections.Generic;
using UnityEngine;

// Who stood and talked with whom, as the employees' agents report it every two seconds.
public class CompanyKept : MonoBehaviour
{
    OfficeFloor floor;
    float nextAsk;
    readonly Dictionary<string, HashSet<string>> talked = new Dictionary<string, HashSet<string>>();

    public void Initialize(OfficeFloor office) => floor = office;

    // "With Jay and Tina", or "" when alone.
    public string With(string id)
    {
        if (floor == null || !talked.TryGetValue(id, out var others)) return "";
        var names = new List<string>();
        foreach (var other in others)
        {
            var worker = floor.Find(other);
            if (worker != null) names.Add(worker.Name);
        }
        var n = names.Count;
        if (n == 0) return "";
        if (n == 1) return "With " + names[0];
        return "With " + string.Join(", ", names.GetRange(0, n - 1)) + " and " + names[n - 1];
    }

    void Update()
    {
        if (floor == null || !floor.Connected || Time.time < nextAsk) return;
        nextAsk = Time.time + 2f;
        foreach (var w in floor.Everyone)
        {
            if (w == null || w.Info == null || w.Info.activity != "talk" || w.Info.partner.Length == 0) continue;
            Note(w.Info.id, w.Info.partner);
            Note(w.Info.partner, w.Info.id);
        }
    }

    void Note(string a, string b)
    {
        if (!talked.TryGetValue(a, out var set)) talked[a] = set = new HashSet<string>();
        set.Add(b);
    }
}
