using System.Collections.Generic;
using UnityEngine;

// Who has talked with whom in the last office hour. The boss sees it on looking at somebody.
public class CompanyKept : MonoBehaviour
{
    const double Hour = 60;

    readonly Dictionary<string, Dictionary<string, double>> talked = new Dictionary<string, Dictionary<string, double>>();

    public void Note(Worker one, Worker other)
    {
        Of(one)[other.Name] = OfficeTime.Minutes;
        Of(other)[one.Name] = OfficeTime.Minutes;
    }

    // Such as "Talked with Jay and Tina", or "" after an hour alone.
    public string With(string id)
    {
        if (!talked.TryGetValue(id, out var others))
        {
            return "";
        }
        var names = new List<string>();
        foreach (var other in others)
        {
            if (OfficeTime.Minutes - other.Value < Hour)
            {
                names.Add(other.Key);
            }
        }
        return names.Count == 0 ? "" : names.Count == 1 ? "Talked with " + names[0]
            : "Talked with " + string.Join(", ", names.GetRange(0, names.Count - 1)) + " and " + names[names.Count - 1];
    }

    Dictionary<string, double> Of(Worker worker)
    {
        if (!talked.TryGetValue(worker.Info.id, out var others))
        {
            talked[worker.Info.id] = others = new Dictionary<string, double>();
        }
        return others;
    }
}
