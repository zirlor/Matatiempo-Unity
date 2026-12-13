using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildAAB
{
    private const string BuildsFolder = "C:/Users/zirow/source/repos/Matatiempo-Unity/Builds";

    [MenuItem("Build/Build Universal APK (ARM64 + x86_64)")]
    public static void BuildUniversal()
    {
        // Incluye ARM64 (real) y x86_64 (emuladores).
        PlayerSettings.Android.targetArchitectures =
            AndroidArchitecture.ARM64 | AndroidArchitecture.X86_64;
        Debug.Log("Arquitecturas: " + PlayerSettings.Android.targetArchitectures);
        BuildAndroid(false);
    }

    [MenuItem("Build/Build AAB")]
    public static void Build()
    {
        BuildAndroid(true);
    }

    [MenuItem("Build/Build APK")]
    public static void BuildAPK()
    {
        BuildAndroid(false);
    }

    private static void BuildAndroid(bool buildAppBundle)
    {
        Debug.Log($"=== Build started: buildAppBundle={buildAppBundle} ===");
        Debug.Log($"keystoreName: {PlayerSettings.Android.keystoreName}");
        Debug.Log($"useCustomKeystore: {PlayerSettings.Android.useCustomKeystore}");

        // Las contraseñas no se versionan: se leen de variables de entorno
        // (MATATIEMPO_KEYSTORE_PASS / MATATIEMPO_KEYALIAS_PASS) o de EditorPrefs.
        string keystorePass = System.Environment.GetEnvironmentVariable("MATATIEMPO_KEYSTORE_PASS");
        if (string.IsNullOrEmpty(keystorePass))
        {
            keystorePass = EditorPrefs.GetString("matatiempo.keystorePass", string.Empty);
        }
        string keyaliasPass = System.Environment.GetEnvironmentVariable("MATATIEMPO_KEYALIAS_PASS");
        if (string.IsNullOrEmpty(keyaliasPass))
        {
            keyaliasPass = EditorPrefs.GetString("matatiempo.keyaliasPass", string.Empty);
        }
        if (string.IsNullOrEmpty(keystorePass) || string.IsNullOrEmpty(keyaliasPass))
        {
            Debug.LogError("Contraseña del keystore no configurada. Define MATATIEMPO_KEYSTORE_PASS y MATATIEMPO_KEYALIAS_PASS.");
            EditorApplication.Exit(1);
            return;
        }

        // Configure keystore settings
        PlayerSettings.Android.keystoreName = "C:/Users/zirow/source/repos/Matatiempo-Unity/keystore/matatiempo-release.keystore";
        PlayerSettings.Android.keystorePass = keystorePass;
        PlayerSettings.Android.keyaliasPass = keyaliasPass;
        PlayerSettings.Android.keyaliasName = "matatiempo";
        PlayerSettings.Android.useCustomKeystore = true;

        // Verify keystore exists and is valid
        string keystorePath = PlayerSettings.Android.keystoreName;
        Debug.Log($"Keystore path: {keystorePath}");
        Debug.Log($"Keystore exists: {System.IO.File.Exists(keystorePath)}");
        if (string.IsNullOrEmpty(keystorePath) || !System.IO.File.Exists(keystorePath))
        {
            Debug.LogError($"Keystore not found: {keystorePath}");
            EditorApplication.Exit(1);
            return;
        }

        // Prepare build settings
        var scenes = EditorBuildSettings.scenes;
        Debug.Log($"Total scenes in settings: {scenes.Length}");
        var scenePaths = new string[scenes.Length];
        for (int i = 0; i < scenes.Length; i++)
        {
            scenePaths[i] = scenes[i].enabled ? scenes[i].path : "";
            Debug.Log($"Scene {i}: enabled={scenes[i].enabled}, path={scenePaths[i]}");
        }

        Debug.Log($"androidBuildSystem: {EditorUserBuildSettings.androidBuildSystem}");
        Debug.Log($"buildAppBundle: {EditorUserBuildSettings.buildAppBundle}");
        Debug.Log($"exportAsGoogleAndroidProject: {EditorUserBuildSettings.exportAsGoogleAndroidProject}");

        EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
        EditorUserBuildSettings.buildAppBundle = buildAppBundle;
        EditorUserBuildSettings.exportAsGoogleAndroidProject = false;

        string fileName = "Matatiempo_v" + PlayerSettings.bundleVersion + (buildAppBundle ? ".aab" : ".apk");
        string outputPath = System.IO.Path.Combine(BuildsFolder, fileName).Replace('\\', '/');
        Debug.Log($"Output path: {outputPath}");
        Debug.Log($"Output directory exists: {System.IO.Directory.Exists(BuildsFolder)}");

        System.IO.Directory.CreateDirectory(BuildsFolder);

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenePaths,
            locationPathName = outputPath,
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = BuildOptions.None
        };

        Debug.Log("Calling BuildPipeline.BuildPlayer...");
        try
        {
            BuildReport report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"Build report: {report}");
            if (report == null)
            {
                Debug.LogError("BuildReport is null");
                EditorApplication.Exit(1);
                return;
            }
            BuildSummary summary = report.summary;
            Debug.Log($"Build summary: {summary}");
            Debug.Log($"Result: {summary.result}");
            Debug.Log($"OutputPath: {summary.outputPath}");
            Debug.Log($"TotalSize: {summary.totalSize}");
            Debug.Log($"TotalTime: {summary.totalTime}");

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"Build succeeded: {outputPath}");
                EditorApplication.Exit(0);
            }
            else
            {
                Debug.LogError($"Build failed: {summary.result}");
                Debug.LogError($"Build summary: {summary}");
                EditorApplication.Exit(1);
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"BuildPipeline.BuildPlayer exception: {ex}");
            Debug.LogError($"StackTrace: {ex.StackTrace}");
            EditorApplication.Exit(1);
        }
    }
}
