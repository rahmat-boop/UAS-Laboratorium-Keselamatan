using UnityEngine;
namespace LabGuard
{
    public class LabItem : MonoBehaviour
    {
        public string id, label;
        public bool portable = true;
        public Rigidbody body;
        public Vector3 initialPosition;
        public Quaternion initialRotation;
        public bool held;
        MaterialPropertyBlock tint;
        public void Remember() { initialPosition=transform.position; initialRotation=transform.rotation; }
        public void ResetItem()
        {
            held=false;
            if(body) { body.isKinematic=false; body.useGravity=true; body.linearVelocity=Vector3.zero; body.angularVelocity=Vector3.zero; body.position=initialPosition; body.rotation=initialRotation; }
            transform.SetPositionAndRotation(initialPosition,initialRotation);
            if(body)body.WakeUp();
            Highlight(false);
        }
        public void Highlight(bool active)
        {
            if(tint==null) tint=new MaterialPropertyBlock();
            foreach(var r in GetComponentsInChildren<Renderer>())
            {
                tint.Clear();
                if(active && r.sharedMaterial && r.sharedMaterial.HasProperty("_Color")) tint.SetColor("_Color",Color.Lerp(r.sharedMaterial.color,Color.yellow,.5f));
                r.SetPropertyBlock(tint);
            }
        }
    }
}
