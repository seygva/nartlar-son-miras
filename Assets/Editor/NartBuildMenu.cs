using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class NartBuildMenu
{
    private const string AndroidOutput = "Builds/Android/Nartlar.apk";
    private const string WindowsOutput = "Builds/Windows/Nartlar.exe";

    [MenuItem("Nartlar/Build/Android APK")]
    public static void BuildAndroid()
    {
        if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
            throw new Exception("Android platformına geçilemedi. Unity Hub'da Android Build Support, SDK & NDK ve OpenJDK modüllerinin kurulu olduğunu kontrol edin.");

        PlayerSettings.productName = "Nartlar - Son Miras";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.nartlar.sonmiras");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        EditorUserBuildSettings.buildAppBundle = false;

        Build(AndroidOutput, BuildTarget.Android);
    }

    [MenuItem("Nartlar/Build/Windows")]
    public static void BuildWindows()
    {
        if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64))
            throw new Exception("Windows platformına geçilemedi.");

        PlayerSettings.productName = "Nartlar - Son Miras";
        Build(WindowsOutput, BuildTarget.StandaloneWindows64);
    }

    private static void Build(string outputPath, BuildTarget target)
    {
        string directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

        string[] scenes = EditorBuildSettings.scenes
            .Where(scene => scene.enabled)
            .Select(scene => scene.path)
            .ToArray();

        if (scenes.Length == 0)
            throw new Exception("Build Settings içinde etkin sahne bulunamadı.");

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = outputPath,
            target = target,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception("Derleme başarısız: " + report.summary.result + ". Ayrıntılar için Console penceresini kontrol edin.");

        Debug.Log("Nartlar derlemesi tamamlandı: " + Path.GetFullPath(outputPath));
    }
}
