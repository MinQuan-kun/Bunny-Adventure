using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class WindowsBuilder
{
    [MenuItem("Build/Bunny Adventure for Windows")]
    public static void Build()
    {
        var options = new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
            locationPathName = Path.GetFullPath("Builds/BunnyAdventure/BunnyAdventure.exe"),
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };
        var report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception($"Windows build failed with {report.summary.totalErrors} errors");
        Debug.Log($"Built {report.summary.outputPath} in {report.summary.totalTime}");
    }
}
