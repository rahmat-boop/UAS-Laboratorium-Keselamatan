using UnityEngine;
namespace LabGuard
{
    [CreateAssetMenu(menuName="LabGuard/Konfigurasi")]
    public class LabConfig : ScriptableObject
    {
        public string student = "Adrian Firmansyah", nim = "2510511015";
        public Color primary = new Color32(81,16,21,255);
        public float ipd = .058f, convergence = 2f, stiffness = 100f, noise = .006f, gestureThreshold = .9f;
        public float interactionDistance = 2f;
    }
}
