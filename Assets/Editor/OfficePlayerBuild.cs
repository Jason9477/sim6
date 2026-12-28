using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class OfficePlayerBuild
{
    public static bool Building { get; private set; }
    [MenuItem("Office/Build macOS Player")]
    public static void Build()
    {
        var output = Environment.GetEnvironmentVariable("OFFICE_BUILD_PATH");
        if (string.IsNullOrEmpty(output))
            output = Path.GetFullPath(Path.Combine(Directory.GetParent(UnityEngine.Application.dataPath).FullName, "../Builds/AgentOffice.app"));
        Directory.CreateDirectory(Path.GetDirectoryName(output));
        Building = true;
        BuildReport report;
        try
        {
            report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { OfficeBuild.ScenePath },
                locationPathName = output,
                target = BuildTarget.StandaloneOSX,
                options = BuildOptions.None
            });
        }
        finally { Building = false; }
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception("Office player build failed: " + report.summary.result);
        UnityEngine.Debug.Log("Office player built at " + output);
    }
}
