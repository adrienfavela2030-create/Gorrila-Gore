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
            EnsureMapScenes();

            var outputPath = Environment.GetEnvironmentVariable("GORRILA_APK_PATH");
            if (string.IsNullOrWhiteSpace(outputPath))
            {
                outputPath = "Artifacts/GorrilaGore-Quest.apk";
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath) ?? "Artifacts");
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(StartupScenePath, true),
                new EditorBuildSettingsScene("Assets/Scenes/Lobby.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Forest.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Caves.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/City.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Backrooms.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/TrainingArea.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/MonsterArea.unity", true)
            };

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[]
                {
                    StartupScenePath,
                    "Assets/Scenes/Lobby.unity",
                    "Assets/Scenes/Forest.unity",
                    "Assets/Scenes/Caves.unity",
                    "Assets/Scenes/City.unity",
                    "Assets/Scenes/Backrooms.unity",
                    "Assets/Scenes/TrainingArea.unity",
                    "Assets/Scenes/MonsterArea.unity"
                },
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

        private static void EnsureMapScenes()
        {
            var maps = new[]
            {
                ("Lobby", new Color(0.22f, 0.42f, 0.52f)),
                ("Forest", new Color(0.12f, 0.36f, 0.16f)),
                ("Caves", new Color(0.18f, 0.15f, 0.22f)),
                ("City", new Color(0.34f, 0.38f, 0.44f)),
                ("Backrooms", new Color(0.72f, 0.69f, 0.48f)),
                ("TrainingArea", new Color(0.22f, 0.28f, 0.38f)),
                ("MonsterArea", new Color(0.32f, 0.10f, 0.12f))
            };

            Directory.CreateDirectory("Assets/Scenes");
            foreach (var map in maps)
            {
                string path = $"Assets/Scenes/{map.Item1}.unity";
                if (File.Exists(path))
                {
                    continue;
                }

                var scene = EditorSceneManager.NewScene(
                    NewSceneSetup.EmptyScene, NewSceneMode.Single);

                var origin = new GameObject("XR Origin");
                origin.transform.position = Vector3.zero;

                var cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                cameraObject.transform.SetParent(origin.transform, false);
                cameraObject.transform.localPosition = new Vector3(0f, 1.6f, 0f);
                var camera = cameraObject.AddComponent<Camera>();
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = map.Item2;
                camera.nearClipPlane = 0.05f;
                camera.farClipPlane = 100f;

                var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
                floor.name = "Main Floor";
                floor.transform.position = new Vector3(0f, -0.25f, 0f);
                floor.transform.localScale = new Vector3(24f, 0.5f, 24f);
                floor.GetComponent<Renderer>().sharedMaterial =
                    CreateOptimizedMapMaterial(map.Item1, map.Item2);

                var lightObject = new GameObject("Environment Light");
                var light = lightObject.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1f;
                lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

                var spawn = new GameObject("Spawn Point");
                spawn.transform.position = new Vector3(0f, 0f, -6f);

                CreateMapPlatforms(map.Item1);
                EditorSceneManager.SaveScene(scene, path);
            }
        }

        private static Material CreateOptimizedMapMaterial(string mapName, Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit")
                ?? Shader.Find("Standard");
            var material = new Material(shader);
            material.name = $"{mapName} Optimized Surface";
            material.color = color;
            return material;
        }

        private static void CreateMapPlatforms(string mapName)
        {
            int platformCount = mapName == "Lobby" ? 2 : 5;
            for (int i = 0; i < platformCount; i++)
            {
                var platform = GameObject.CreatePrimitive(PrimitiveType.Cube);
                platform.name = $"{mapName} Platform {i + 1}";
                platform.transform.position = new Vector3(
                    (i - platformCount / 2) * 3.5f,
                    1f + i * 0.45f,
                    2f + i * 1.5f);
                platform.transform.localScale = new Vector3(2.5f, 0.25f, 2.5f);
            }
        }
    }
}
