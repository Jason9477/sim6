using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The real figures of the teams, for every big screen. Asks the server once a minute and keeps the last ones when it is off.
public class OfficeCharts : MonoBehaviour
{
    const int Seconds = 60;

    public static OfficeCharts Current { get; private set; }

    OfficeFloor floor;
    ChartInfo[] charts = Array.Empty<ChartInfo>();

    public void Initialize(OfficeFloor office)
    {
        floor = office;
        Current = this;
        Ask();
    }

    void OnDestroy()
    {
        if (Current == this)
        {
            Current = null;
        }
    }

    async void Ask()
    {
        while (this != null)
        {
            var fresh = await floor.Server.Charts();
            if (this == null)
            {
                return;
            }
            charts = fresh ?? charts;
            await Task.Delay((charts.Length > 0 ? Seconds : 5) * 1000);
        }
    }

    // The chart of whoever is speaking, or null.
    public ChartInfo Of(string name) => Array.Find(charts, c => Array.IndexOf(c.who, name) >= 0);

    // The charts of these teams, in turn. No teams: all of them.
    public ChartInfo Next(int turn, params string[] teams)
    {
        var fitting = new List<ChartInfo>();
        foreach (var chart in charts)
        {
            if (teams.Length == 0 || Array.IndexOf(teams, chart.team) >= 0)
            {
                fitting.Add(chart);
            }
        }
        return fitting.Count == 0 ? null : fitting[turn % fitting.Count];
    }
}
