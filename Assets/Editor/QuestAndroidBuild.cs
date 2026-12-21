using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using Unity.XR.CoreUtils;

namespace GorrilaGore.Editor
{
    public static class QuestAndroidBuild
    {
        private const string StartupScenePath = "Assets/Scenes/Startup.unity";

        public static void Build()
        {
            ConfigureAndroidPlayer();
            EnsureStartupScene();

            var outputPath = Environment.GetEnvironmentVariable("GORRILA_APK_PATH");
            if (string.IsNullOrWhiteSpace(outputPath))
            {
                outputPath = "Artifacts/GorrilaGore-Quest.apk";
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? "Artifacts");
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(StartupScenePath, true)
            };

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { StartupScenePath },
                locationPathName = outputPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            });

            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new BuildFailedException(
                    $"Quest Android build failed: {report.summary.result} " +
                    $"({report.summary.totalErrors} errors). See the Unity build log for details.");
            }

            Debug.Log($"Quest APK created: {Path.GetFullPath(outputPath)}");
        }

        private static void ConfigureAndroidPlayer()
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(
                BuildTargetGroup.Android, BuildTarget.Android);
            PlayerSettings.SetScriptingBackend(
                BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel29;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevelAuto;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.companyName = "Gorrila Gore";
            PlayerSettings.productName = "GORRILA GORE";
            PlayerSettings.applicationIdentifier = "com.gorrilagore.game";
        }

        private static void EnsureStartupScene()
        {
            if (File.Exists(StartupScenePath))
            {
                return;
            }

            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(
                NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var originObject = new GameObject("XR Origin");
            var origin = originObject.AddComponent<XROrigin>();
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(originObject.transform, false);
            cameraObject.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            var camera = cameraObject.AddComponent<Camera>();
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 100f;
            origin.Camera = camera;

            var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Bootstrap Floor";
            floor.transform.position = Vector3.zero;
            floor.transform.localScale = new Vector3(10f, 1f, 10f);

            var lightObject = new GameObject("Directional Light");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            EditorSceneManager.SaveScene(scene, StartupScenePath);
        }
    }
}
