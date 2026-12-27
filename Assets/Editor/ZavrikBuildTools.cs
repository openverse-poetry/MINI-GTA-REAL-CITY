using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace MiniGTA.EditorTools {
 [InitializeOnLoad]
 public static class ZavrikBuildTools {
  public const string StartupScenePath="Assets/Scenes/MainMenu.unity";
  public const string BuildDirectory="Build/Windows";
  public const string ExecutablePath=BuildDirectory+"/ZAVRIK_CITY.exe";
  static ZavrikBuildTools(){EditorApplication.delayCall+=PrepareOnEditorOpen;}
  static void PrepareOnEditorOpen(){
   if(EditorApplication.isCompiling||EditorApplication.isPlayingOrWillChangePlaymode)return;
   if(!File.Exists(StartupScenePath)){EnsureStartupScene();Debug.Log("[ZAVRIK CITY] Created the first startup scene.");}
   EnsureBuildSceneList();ApplyPlayerSettings();
  }
  [MenuItem("ZAVRIK CITY/1. Prepare Project")]
  public static void PrepareProject(){EnsureStartupScene();EnsureBuildSceneList();ApplyPlayerSettings();AssetDatabase.Refresh();EditorUtility.DisplayDialog("ZAVRIK CITY","Project is ready. Open MainMenu.unity and press Play, or choose Build Windows x64.","OK");}
  [MenuItem("ZAVRIK CITY/2. Build Windows x64")]
  public static void BuildWindows64(){
   BuildReport report=BuildWindows64Internal(false);
   if(report==null)return;
   if(report.summary.result==BuildResult.Succeeded){EditorUtility.RevealInFinder(Path.GetFullPath(ExecutablePath));EditorUtility.DisplayDialog("ZAVRIK CITY","Build completed successfully:\n"+Path.GetFullPath(ExecutablePath),"OK");}
   else EditorUtility.DisplayDialog("ZAVRIK CITY","Build failed. Check the Console and Build log for details.","OK");
  }
  [MenuItem("ZAVRIK CITY/3. Build Windows x64 (Development)")]
  public static void BuildWindows64Development(){BuildWindows64Internal(true);}
  public static void BuildWindows64FromCommandLine(){
   try{BuildReport report=BuildWindows64Internal(false);EditorApplication.Exit(report!=null&&report.summary.result==BuildResult.Succeeded?0:1);}
   catch(Exception exception){Debug.LogException(exception);EditorApplication.Exit(1);}
  }
  static BuildReport BuildWindows64Internal(bool development){
   EnsureStartupScene();EnsureBuildSceneList();ApplyPlayerSettings();AssetDatabase.SaveAssets();AssetDatabase.Refresh();
   if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone,BuildTarget.StandaloneWindows64)){Debug.LogError("[ZAVRIK CITY] Windows Build Support (Mono or IL2CPP) is not installed for this Unity Editor. Add it in Unity Hub > Installs > Add modules.");return null;}
   if(!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone,BuildTarget.StandaloneWindows64)){Debug.LogError("[ZAVRIK CITY] Could not switch the active build target to Windows x64.");return null;}
   Directory.CreateDirectory(BuildDirectory);
   List<string> scenes=new List<string>();
   foreach(EditorBuildSettingsScene scene in EditorBuildSettings.scenes)if(scene.enabled&&File.Exists(scene.path))scenes.Add(scene.path);
   if(scenes.Count==0){Debug.LogError("[ZAVRIK CITY] No enabled scenes were found in Build Settings.");return null;}
   BuildPlayerOptions options=new BuildPlayerOptions{scenes=scenes.ToArray(),locationPathName=ExecutablePath,target=BuildTarget.StandaloneWindows64,options=development?BuildOptions.Development:BuildOptions.None};
   Debug.Log("[ZAVRIK CITY] Building Windows x64: "+Path.GetFullPath(ExecutablePath));
   BuildReport report=BuildPipeline.BuildPlayer(options);
   Debug.Log("[ZAVRIK CITY] Build result: "+report.summary.result+", errors: "+report.summary.totalErrors+", warnings: "+report.summary.totalWarnings);
   return report;
  }
  static void EnsureStartupScene(){
   string directory=Path.GetDirectoryName(StartupScenePath);if(!Directory.Exists(directory))Directory.CreateDirectory(directory);
   if(!File.Exists(StartupScenePath)){
    Scene scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);scene.name="ZAVRIK CITY Main Menu";
    RenderSettings.ambientLight=new Color(.22f,.25f,.3f);RenderSettings.fog=false;EditorSceneManager.SaveScene(scene,StartupScenePath);
   }
  }
  static void EnsureBuildSceneList(){
   List<EditorBuildSettingsScene> scenes=new List<EditorBuildSettingsScene>();bool found=false;
   foreach(EditorBuildSettingsScene scene in EditorBuildSettings.scenes){
    if(scene.path==StartupScenePath){scenes.Add(new EditorBuildSettingsScene(StartupScenePath,true));found=true;}
    else if(scene.enabled)scenes.Add(scene);
   }
   if(!found)scenes.Insert(0,new EditorBuildSettingsScene(StartupScenePath,true));
   EditorBuildSettings.scenes=scenes.ToArray();
  }
  static void ApplyPlayerSettings(){
   PlayerSettings.companyName="ZAVRIK CITY Studio";PlayerSettings.productName="ZAVRIK CITY";PlayerSettings.bundleVersion="1.0.0";
   PlayerSettings.defaultScreenWidth=1600;PlayerSettings.defaultScreenHeight=900;PlayerSettings.defaultIsNativeResolution=false;
   PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.runInBackground=true;PlayerSettings.resizableWindow=true;
  }
  [MenuItem("ZAVRIK CITY/4. Open Windows Build Folder")]
  public static void OpenBuildFolder(){Directory.CreateDirectory(BuildDirectory);EditorUtility.RevealInFinder(Path.GetFullPath(BuildDirectory));}
 }
}