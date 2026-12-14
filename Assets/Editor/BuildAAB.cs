using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildAAB
{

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

        string storePass = Environment.GetEnvironmentVariable("MATATIEMPO_KEYSTORE_PASS");
        string aliasPass = Environment.GetEnvironmentVariable("MATATIEMPO_KEYALIAS_PASS");
        if (string.IsNullOrEmpty(storePass))
            throw new Exception("Falta la variable de entorno MATATIEMPO_KEYSTORE_PASS");
        if (string.IsNullOrEmpty(aliasPass))
            throw new Exception("Falta la variable de entorno MATATIEMPO_KEYALIAS_PASS");
        PlayerSettings.Android.keystoreName = System.IO.Path.GetFullPath(System.IO.Path.Combine(Application.dataPath, "..", "keystore", "matatiempo-upload-2026.keystore"));
        PlayerSettings.Android.keyaliasName = "matatiempo-upload";
        PlayerSettings.Android.keystorePass = storePass;
        PlayerSettings.Android.keyaliasPass = aliasPass;
        PlayerSettings.Android.useCustomKeystore = true;
        var scenes = EditorBuildSettings.scenes;
        var scenePaths = new string[scenes.Length];
        for (int i = 0; i < scenes.Length; i++)
        {
            if (scenes[i].enabled)
                scenePaths[i] = scenes[i].path;
        }

        EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;
        EditorUserBuildSettings.buildAppBundle = buildAppBundle;
        EditorUserBuildSettings.exportAsGoogleAndroidProject = false;

        string fileName = "Matatiempo-0.1.1-code5" + (buildAppBundle ? ".aab" : ".apk");
        string outputPath = System.IO.Path.Combine(Application.dataPath, "..", "Releases", fileName).Replace('\\', '/');

        System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(outputPath));

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenePaths,
            locationPathName = outputPath,
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;
        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"Build succeeded: {outputPath}");
            EditorApplication.Exit(0);
        }
        else
        {
            Debug.LogError($"Build failed: {summary.result}");
            EditorApplication.Exit(1);
        }
    }
}
