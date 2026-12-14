using System.Collections.Generic;
using UnityEngine;
namespace LabGuard
{
    public class LabProgress : MonoBehaviour
    {
        public bool goggles;
        public LabZone bottleZone, gasZone;
        public LabItem extinguisher;
        public Transform exitArea, inspectionPoint;
        public LayerMask portableMask;
        public readonly HashSet<string> objectives=new HashSet<string>();
        public readonly List<string> mistakes=new List<string>();
        float lastError=-10;
        public bool inspected;
        public int Score => Mathf.Clamp(objectives.Count*20-mistakes.Count*5,0,100);
        public void Evaluate()
        {
            Set("Kacamata",goggles); Set("Botol A",bottleZone.Complete); Set("Tabung tegak",gasZone.Complete);
            bool accessible=extinguisher && Vector3.Distance(extinguisher.transform.position,extinguisher.initialPosition)<.2f;
            if(accessible && inspectionPoint)
            {
                var d=extinguisher.transform.position-inspectionPoint.position;
                accessible=Physics.Raycast(inspectionPoint.position,d.normalized,out var h,d.magnitude+.2f,~0,QueryTriggerInteraction.Ignore) && h.collider.GetComponentInParent<LabItem>()==extinguisher;
            }
            Set("APAR",inspected && accessible);
            Set("Jalur keluar",Physics.OverlapBox(exitArea.position,new Vector3(.55f,.65f,.65f),exitArea.rotation,portableMask,QueryTriggerInteraction.Ignore).Length==0);
        }
        void Set(string id,bool valid) { if(valid) objectives.Add(id); else objectives.Remove(id); }
        public bool Error(string message)
        {
            if(Time.unscaledTime-lastError<1) return false;
            lastError=Time.unscaledTime; mistakes.Add(message); return true;
        }
        public void ResetProgress() { goggles=false; inspected=false; objectives.Clear(); mistakes.Clear(); lastError=-10; }
    }
}
