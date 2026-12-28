using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;

// The live list of employees on the wall screens and the boss's monitor.
public class Dashboard : MonoBehaviour
{
    [SerializeField] OfficeFloor floor;
    [SerializeField] TMP_Text title;
    [SerializeField] TMP_Text list;
    [SerializeField] TMP_Text times;
    const int Rows = 6;             // six people at a time, in large letters, then the next six
    const float PageSeconds = 8f;

    readonly StringBuilder left = new StringBuilder();
    readonly StringBuilder right = new StringBuilder();
    float next;

    void Start()
    {
        title.font = OfficeFonts.Text;
        list.font = OfficeFonts.Text;
        times.font = OfficeFonts.Text;
    }

    void Update()
    {
        if (Time.time < next)
        {
            return;
        }
        next = Time.time + 0.5f;

        IReadOnlyList<Worker> workers = floor.Workers;
        var pages = Mathf.Max(1, Mathf.CeilToInt(workers.Count / (float)Rows));
        var page = (int)(Time.time / PageSeconds) % pages;
        title.text = !floor.Connected ? "<b>Server is off</b>" : $"<b>{workers.Count} in the office</b>";
        left.Clear();
        right.Clear();
        for (var i = page * Rows; i < Mathf.Min((page + 1) * Rows, workers.Count); i++)
        {
            var info = workers[i].Info;
            left.Append("<color=").Append(StatusText.Hex(info.state)).Append(">\u25CF</color> ").Append(info.name).Append('\n');
            right.Append(StatusText.Short(StatusText.Words(info), 26)).Append('\n');
        }
        if (workers.Count == 0)
        {
            left.Append(floor.Connected ? "Nobody is in right now" : "Start agent-office/server.py");
        }
        list.text = left.ToString();
        times.text = right.ToString();
    }
}
