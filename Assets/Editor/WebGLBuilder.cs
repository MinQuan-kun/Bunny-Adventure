using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// Headless/Editor WebGL builder configured for itch.io and Netlify deployment.
/// </summary>
public static class WebGLBuilder
{
    [MenuItem("Build/Bunny Adventure for Web")]
    public static void BuildForWeb()
    {
        string outputDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "Builds", "BunnyAdventure-Web"));
        Directory.CreateDirectory(outputDir);

        // Web optimization settings for universal itch.io & Netlify compatibility
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.stripEngineCode = true;
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.WebGL, ManagedStrippingLevel.Medium);
        PlayerSettings.runInBackground = true;

        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();

        if (scenes.Length == 0)
            throw new Exception("No enabled scenes found in EditorBuildSettings.");

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outputDir,
            target = BuildTarget.WebGL,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
        {
            throw new Exception($"WebGL build failed: {report.summary.result} ({report.summary.totalErrors} errors)");
        }

        Debug.Log($"[WebGLBuilder] Build succeeded in {report.summary.totalTime.TotalSeconds:F1}s -> {outputDir} (totalSize={report.summary.totalSize / (1024f * 1024f):F2} MB)");
    }
}
