using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace VACExperiment.EditorTools
{
    internal static class VACDemoDayBuild
    {
        private const string ScenePath = "Assets/Scenes/VACDemoDay.unity";

        [MenuItem("VAC/Build Demo Day APK")]
        private static void Build()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                EditorUtility.DisplayDialog(
                    "VAC Demo Day", "Switch the active build profile to Android first.", "OK");
                return;
            }

            string apkPath = Path.GetFullPath("Builds/VAC-Demo-Day.apk");
            Directory.CreateDirectory(Path.GetDirectoryName(apkPath));
            var target = NamedBuildTarget.Android;
            string previousIdentifier = PlayerSettings.GetApplicationIdentifier(target);
            string previousProduct = PlayerSettings.productName;
            bool previousBundle = EditorUserBuildSettings.buildAppBundle;

            try
            {
                EditorUserBuildSettings.buildAppBundle = false;
                PlayerSettings.productName = "VAC Demo Day";
                PlayerSettings.SetApplicationIdentifier(target, "com.vacexperiment.demoday");
                var result = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { ScenePath },
                    locationPathName = apkPath,
                    target = BuildTarget.Android
                });

                if (result.summary.result != BuildResult.Succeeded)
                    throw new InvalidOperationException("VAC Demo Day APK build failed. See the Unity Console.");

                EditorUtility.RevealInFinder(apkPath);
            }
            finally
            {
                PlayerSettings.productName = previousProduct;
                PlayerSettings.SetApplicationIdentifier(target, previousIdentifier);
                EditorUserBuildSettings.buildAppBundle = previousBundle;
            }
        }
    }
}
