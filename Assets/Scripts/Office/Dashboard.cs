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
    [SerializeField] int rows = 9;
    [SerializeField] int taskLetters = 20;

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
        title.text = !floor.Connected ? "The Office Now   <color=#F0A83C>Server is off</color>"
            : $"The Office Now   <color=#9FB0BA>{workers.Count} people</color>";
        left.Clear();
        right.Clear();
        for (var i = 0; i < Mathf.Min(rows, workers.Count); i++)
        {
            var info = workers[i].Info;
            left.Append("<color=").Append(StatusText.Hex(info.state)).Append(">\u25CF</color> ")
                .Append(info.name).Append("  <color=#9FB0BA>").Append(StatusText.Short(info.task.Length > 0 ? info.task : info.role, taskLetters)).Append("</color>\n");
            right.Append(StatusText.Words(info)).Append('\n');
        }
        if (workers.Count == 0)
        {
            left.Append("<color=#9FB0BA>").Append(floor.Connected ? "Nobody is at work right now." : "Start agent-office/server.py and people will come in.").Append("</color>");
        }
        else if (workers.Count > rows)
        {
            left.Append("<color=#9FB0BA>and ").Append(workers.Count - rows).Append(" more</color>");
        }
        list.text = left.ToString();
        times.text = right.ToString();
    }
}
