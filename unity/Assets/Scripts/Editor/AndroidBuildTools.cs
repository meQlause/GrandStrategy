#if UNITY_EDITOR
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GS.Unity.Editor
{
    public static class AndroidBuildTools
    {
        private const string ScenePath = "Assets/Scenes/Main.unity";
        private const string CaptureOutputVariable = "GS_CAPTURE_OUT";
        private const string CaptureDevVariable = "GS_CAPTURE_DEV";

        [MenuItem("GrandStrategy/Prepare Main Scene")]
        public static void PrepareMainScene()
        {
            Directory.CreateDirectory("Assets/Scenes");
            ConfigureAndroidPlayer();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            ConfigureSceneRendering();
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
        }

        [MenuItem("GrandStrategy/Build Android APK")]
        public static void BuildAndroidApk()
        {
            PrepareMainScene();
            BakeTerrain(BuildTarget.Android);
            string outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "out"));
            Directory.CreateDirectory(outDir);
            string apkPath = Path.Combine(outDir, "GrandStrategy.apk");
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = apkPath,
                target = BuildTarget.Android,
                options = BuildOptions.None,
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"Android APK build result: {report.summary.result} -> {apkPath}");
            if (report.summary.result != BuildResult.Succeeded)
            {
                EditorApplication.Exit(1);
            }
        }

        public static void BuildWindowsCapture()
        {
            PrepareMainScene();
            BakeTerrain(BuildTarget.StandaloneWindows64);
            string outDir = Environment.GetEnvironmentVariable(CaptureOutputVariable);
            if (string.IsNullOrEmpty(outDir))
            {
                outDir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "out", "win_capture"));
            }

            Directory.CreateDirectory(outDir);
            string exePath = Path.Combine(outDir, "GrandStrategy.exe");
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = exePath,
                target = BuildTarget.StandaloneWindows64,
                options =
                    Environment.GetEnvironmentVariable(CaptureDevVariable) == "1"
                        ? BuildOptions.Development
                        : BuildOptions.None,
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"Windows capture build result: {report.summary.result} -> {exePath}");
            if (report.summary.result != BuildResult.Succeeded)
            {
                EditorApplication.Exit(1);
            }

            EditorApplication.Exit(0);
        }

        private static void BakeTerrain(BuildTarget target)
        {
            TerrainKitBuilder.EnsureFor(target);
            HdTileBaker.EnsureFor(target);
            PropDetailBuilder.EnsureFor(target);
        }

        private static void ConfigureSceneRendering()
        {
            Camera camera = Camera.main;
            if (camera != null)
            {
                camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;
            }

            var volumeObject = new GameObject("GlobalPostProcess", typeof(Volume));
            var volume = volumeObject.GetComponent<Volume>();
            volume.isGlobal = true;
            volume.sharedProfile = RenderPipelineSetup.EnsureProfile();
        }

        private static void ConfigureAndroidPlayer()
        {
            RenderPipelineSetup.Apply();
            PlayerSettings.companyName = "GrandStrategy";
            PlayerSettings.productName = "GrandStrategy";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.grandstrategy.world");
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        }
    }
}
#endif
