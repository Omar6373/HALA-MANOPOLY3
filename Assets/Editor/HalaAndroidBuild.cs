using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace HalaManopoly.EditorBuild
{
    /// <summary>Deterministic Android ARM64 APK entry point for cloud CI.</summary>
    public static class HalaAndroidBuild
    {
        public static void Build()
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            EditorUserBuildSettings.buildAppBundle = false;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;

            string[] scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();

            if (scenes.Length == 0)
                throw new InvalidOperationException("No enabled scenes are registered in Build Settings.");

            const string output = "Builds/Android/HALA-MANOPOLY.apk";
            System.IO.Directory.CreateDirectory("Builds/Android");

            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = output,
                target = BuildTarget.Android,
                options = BuildOptions.None
            });

            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException(
                    "Android build failed: " + report.summary.result +
                    " — errors: " + report.summary.totalErrors);

            Debug.Log("[HALA BUILD] Android ARM64 APK created: " + output +
                " — size: " + report.summary.totalSize + " bytes");
        }
    }
}
