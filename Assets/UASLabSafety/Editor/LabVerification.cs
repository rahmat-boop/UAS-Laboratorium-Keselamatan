using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using LabGuard;
using System.IO;
public static class LabVerification
{
    public static void FinalVerify(){BuildWindows();BuildAndTest();}
    [MenuItem("Tools/Lab Safety/Build Windows Player")]
    public static void BuildWindows()
    {
        if(!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        EditorSceneManager.OpenScene(LabSceneBuilder.ScenePath);LabSceneBuilder.ConfigurePresentation();EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        Directory.CreateDirectory("Builds/LabGuard");
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{LabSceneBuilder.ScenePath},locationPathName="Builds/LabGuard/LabGuard.exe",target=BuildTarget.StandaloneWindows64,options=BuildOptions.Development});
        if(report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded)throw new System.Exception("Build Windows gagal: "+report.summary.result);
        File.WriteAllText("docs/windows-build.txt","Unity "+Application.unityVersion+"\nTarget: Windows x64 Development\nScene: "+LabSceneBuilder.ScenePath+"\nResult: "+report.summary.result+"\nErrors: "+report.summary.totalErrors+"\nWarnings: "+report.summary.totalWarnings+"\n");
        Preview();
        Debug.Log("LAB_WINDOWS_BUILD_COMPLETE");
    }
    public static void BuildAndTest()
    {
        LabSceneBuilder.Build();
        if(Object.FindAnyObjectByType<LabGame>().presentationVersion<2)RepairGeneratedScene();
        LabSceneBuilder.ConfigurePresentation();EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        var game=Object.FindFirstObjectByType<LabGame>();game.gameObject.AddComponent<LabRuntimeChecks>();
        EditorApplication.isPlaying=true;
    }
    public static void RepairGeneratedScene()
    {
        // Migration of our generated scene only; source scenes and user FadeOut remain untouched.
        foreach(var root in EditorSceneManager.GetActiveScene().GetRootGameObjects())
        {
            if(root.GetComponent<LabGame>())continue;
            foreach(var script in root.GetComponentsInChildren<MonoBehaviour>(true))if(script)Object.DestroyImmediate(script);
            foreach(var t in root.GetComponentsInChildren<Transform>(true))GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
        }
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        AssetDatabase.ForceReserializeAssets(new[]{"Assets/GoogleVR/Plugins/Google.ProtocolBuffers.dll","Assets/GUI Animator/GUI Animator FREE/Plugins/GUIAnimatorFREE.dll","Assets/GUI Animator/Common/Plugins/GETween.dll"},ForceReserializeAssetsOptions.ReserializeMetadata);
    }
    public static void Preview()
    {
        EditorSceneManager.OpenScene(LabSceneBuilder.ScenePath);var game=Object.FindFirstObjectByType<LabGame>();
        Capture(game.player.view,"docs/scene-preview.png");
        game.menuBoard.SetActive(false);game.SetWorldLabelsVisible(true);game.player.view.transform.localRotation=Quaternion.Euler(20,0,0);
        Capture(game.player.view,"docs/mission-preview.png");
        game.technicalObjects.SetActive(true);game.player.transform.position=new Vector3(-1.6f,0,-1.5f);game.player.view.transform.localRotation=Quaternion.Euler(10,0,0);
        Capture(game.player.view,"docs/practicum-preview.png");
        Debug.Log("LAB_PREVIEW_COMPLETE");
    }
    static void Capture(Camera cam,string path)
    {
        LabWorldLabel.Prepare(Object.FindAnyObjectByType<LabGame>());
        var rt=new RenderTexture(1280,800,24);cam.targetTexture=rt;cam.Render();RenderTexture.active=rt;
        var texture=new Texture2D(1280,800,TextureFormat.RGB24,false);texture.ReadPixels(new Rect(0,0,1280,800),0,0);texture.Apply();
        File.WriteAllBytes(path,texture.EncodeToPNG());cam.targetTexture=null;RenderTexture.active=null;Object.DestroyImmediate(rt);Object.DestroyImmediate(texture);
    }
}
