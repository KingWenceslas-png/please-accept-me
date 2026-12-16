using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class ProjectTools
{
    const string ScenePath = "Assets/Interview.unity";

    public static void Setup()
    {
        PlayerSettings.companyName = "KingWenceslas";
        PlayerSettings.productName = "Please Accept Me!";
        PlayerSettings.defaultScreenWidth = 1440;
        PlayerSettings.defaultScreenHeight = 810;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.resizableWindow = true;
        PlayerSettings.runInBackground = false;
        PlayerSettings.bundleVersion = "0.2.0";
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone, "com.kingwenceslas.pleaseacceptme");
        if (!File.Exists(ScenePath))
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            new GameObject("Please Accept Me").AddComponent<Interview>();
            EditorSceneManager.SaveScene(scene, ScenePath);
        }
        EditorBuildSettings.scenes = new[]{new EditorBuildSettingsScene(ScenePath, true)};
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Interview/Build Windows")]
    public static void Build()=>Compile(false);
    public static void Preview()=>Compile(true);
    public static void VerifyAndBuild()
    {
        Preview();
        Build();
    }
    static void Compile(bool preview)
    {
        PracticeChecks.Run();
        if(!File.Exists("Assets/Badge.png")) Badge.Make();
        string folder=preview?"Builds/Preview":"Builds/Windows";
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions{
            scenes=new[]{ScenePath}, locationPathName=folder+"/Please Accept Me.exe",
            target=BuildTarget.StandaloneWindows64,
            extraScriptingDefines=preview?new[]{"INTERVIEW_PREVIEW"}:Array.Empty<string>()});
        if (report.summary.result != BuildResult.Succeeded) throw new Exception("Windows build failed");
        foreach (string face in new[]{"Anton","Lato"})
            File.Copy($"Docs/{face}-OFL.txt", $"{folder}/{face}-OFL.txt", true);
    }
}
