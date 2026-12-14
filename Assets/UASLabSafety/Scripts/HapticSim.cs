using UnityEngine;
namespace LabGuard
{
    public class HapticSim : MonoBehaviour
    {
        public Transform proxy,pad;
        public float stiffness=100,penetration,force,amplitude;
        public bool active;
        float depth;
        public static float HitungGaya(float k,float d)=>Mathf.Max(0,k)*Mathf.Max(0,d);
        public void KirimHaptik(float value)
        {
            force=value;amplitude=Mathf.Clamp01(value/10);
            var r=proxy.GetComponent<Renderer>();var block=new MaterialPropertyBlock();block.SetColor("_Color",Color.Lerp(Color.cyan,Color.red,amplitude));r.SetPropertyBlock(block);
        }
        public void ResetProbe(){depth=-.04f;Measure();}
        public void CompareDepth(){depth=.05f;Measure();}
        void Update()
        {
            if(!active)return;
            float input=(Input.GetKey(KeyCode.UpArrow)?1:0)-(Input.GetKey(KeyCode.DownArrow)?1:0);
            depth=Mathf.Clamp(depth+input*.12f/(1+force*.35f)*Time.deltaTime,-.08f,.1f);
            Measure();
        }
        public void Measure()
        {
            proxy.position=pad.position+Vector3.up*(.15f-depth);
            penetration=Mathf.Max(0,pad.position.y+.15f-proxy.position.y);
            KirimHaptik(HitungGaya(stiffness,penetration));
        }
    }
}
