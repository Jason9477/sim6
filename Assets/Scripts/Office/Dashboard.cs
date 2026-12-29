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
    ChartView chart;
    int turn, showing;

    void Start()
    {
        title.font = OfficeFonts.Text;
        list.font = OfficeFonts.Text;
        times.font = OfficeFonts.Text;
        var area = list.rectTransform.sizeDelta;        // the same card, whatever its size
        chart = ChartView.Make(list.transform.parent, new Vector3(0f, 0f, list.transform.localPosition.z), area.x, area.y * 1.17f, area.y);
    }

    void Update()
    {
        if (Time.time < next)
        {
            return;
        }
        next = Time.time + 0.5f;

        // Everybody first, then two charts, and so on.
        var now = (int)(Time.time / PageSeconds);
        if (now != turn)
        {
            turn = now;
            showing += turn % 4 >= 2 ? 1 : 0;
            chart.Show(turn % 4 >= 2 && floor.Connected && OfficeCharts.Current != null ? OfficeCharts.Current.Next(showing) : null);
            title.enabled = list.enabled = times.enabled = !chart.Visible;
        }
        if (chart.Visible)
        {
            return;
        }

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
