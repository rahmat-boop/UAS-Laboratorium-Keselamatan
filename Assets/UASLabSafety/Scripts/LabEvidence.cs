using System.IO;
using UnityEngine;
namespace LabGuard
{
    public static class LabEvidence
    {
        public static void Save(string name,string contents)
        {
            var directory=Path.Combine(Application.persistentDataPath,"LabGuardResults");Directory.CreateDirectory(directory);
            File.WriteAllText(Path.Combine(directory,name),contents);
            Debug.Log("LABGUARD_EVIDENCE "+Path.Combine(directory,name));
        }
    }
}
