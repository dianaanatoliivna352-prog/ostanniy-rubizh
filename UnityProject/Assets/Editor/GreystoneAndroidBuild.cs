#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class GreystoneAndroidBuild
{
    const string ScenePath = "Assets/Scenes/GreystoneDemo.unity";

    public static void BuildAndroidDemo()
    {
        try
        {
            GreystoneDemoSceneBuilder.BuildScene();
            if (!System.IO.File.Exists(ScenePath))
                throw new Exception("Greystone scene was not created.");

            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };

            PlayerSettings.productName = "Останній рубіж";
            PlayerSettings.companyName = "Ostanniy Rubizh";
            PlayerSettings.applicationIdentifier = "com.ostanniyrubizh.greystone";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.development = true;

            System.IO.Directory.CreateDirectory("Build");

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = "Build/Ostanniy-Rubizh-Greystone-Demo.apk",
                target = BuildTarget.Android,
                options = BuildOptions.Development | BuildOptions.AllowDebugging
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception("Android build failed: " + report.summary.result +
                    ", errors: " + report.summary.totalErrors);

            Debug.Log("ANDROID_DEMO_BUILD_SUCCESS: " + options.locationPathName);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            EditorApplication.Exit(1);
        }
    }
}
#endif
