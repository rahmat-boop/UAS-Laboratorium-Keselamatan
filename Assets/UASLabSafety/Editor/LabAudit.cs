using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;
using System.Text;
public static class LabAudit
{
    public static void Run()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/_Laboratory.unity");
        var report = new StringBuilder();
        foreach(var root in scene.GetRootGameObjects())
        {
            report.AppendLine("ROOT " + root.name + " at " + root.transform.position);
            foreach(var r in root.GetComponentsInChildren<Renderer>(true))
                report.AppendLine("  " + r.name + " center=" + r.bounds.center + " size=" + r.bounds.size);
        }
        Directory.CreateDirectory("docs");
        File.WriteAllText("docs/scene-audit.txt", report.ToString());
        Debug.Log("LAB_AUDIT_COMPLETE");
    }
}
