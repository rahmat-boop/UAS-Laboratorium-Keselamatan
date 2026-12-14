using UnityEngine;
using System.Text;
namespace LabGuard
{
    public class GestureLab : MonoBehaviour
    {
        public Transform head,marker;
        public float threshold=.9f;
        public bool active;
        public Vector3 velocity;
        public string detected="Belum ada gestur",results="Belum diuji";
        Vector3 previous,local=new Vector3(.3f,-.2f,.5f);float cooldown;
        public static string Classify(Vector3 localVelocity,float threshold)
        {
            if(localVelocity.z>=threshold && localVelocity.z>Mathf.Abs(localVelocity.y))return "Dorong";
            if(localVelocity.y>=threshold && localVelocity.y>Mathf.Abs(localVelocity.z))return "Angkat";
            return "Tidak";
        }
        public void Begin(){active=true;local=new Vector3(.3f,-.2f,.5f);marker.position=head.TransformPoint(local);previous=local;detected="Belum ada gestur";}
        void Update()
        {
            if(!active)return;
            // Desktop marker movement; actual displacement / elapsed frame time in head coordinates.
            Vector3 direction=Input.GetKey(KeyCode.J)?Vector3.forward:Input.GetKey(KeyCode.K)?Vector3.up:Vector3.zero;
            if(direction!=Vector3.zero)local+=direction*1.2f*Time.deltaTime;
            else local=Vector3.MoveTowards(local,new Vector3(.3f,-.2f,.5f),.6f*Time.deltaTime);
            local=Vector3.ClampMagnitude(local,1.5f);
            Vector3 worldDelta=head.TransformVector(local-previous);previous=local;
            velocity=head.InverseTransformDirection(worldDelta/Mathf.Max(.00001f,Time.deltaTime));
            marker.position=head.TransformPoint(local);
            if(Time.time>cooldown){var value=Classify(velocity,threshold);if(value!="Tidak"){detected=value;cooldown=Time.time+.4f;}}
        }
        public static string RunComparison()
        {
            var sb=new StringBuilder("threshold_m_s,samples,false_positive,miss,wrong_direction,turn180_pass\n");
            foreach(float t in new[]{.45f,.9f,1.8f})
            {
                int fp=0,miss=0,wrong=0;bool turn=true;
                // Six intentional gestures (three forward, three upward), three negative samples.
                var vectors=new[]{Vector3.forward*.6f,Vector3.forward*1.2f,Vector3.forward*2f,Vector3.up*.6f,Vector3.up*1.2f,Vector3.up*2f,Vector3.forward*.5f,Vector3.up*.3f,Vector3.right*2f};
                for(int i=0;i<vectors.Length;i++)
                {
                    string expected=i<3?"Dorong":i<6?"Angkat":"Tidak",actual=Classify(vectors[i],t);
                    if(expected=="Tidak" && actual!="Tidak")fp++;
                    if(expected!="Tidak" && actual=="Tidak")miss++;
                    if(expected!="Tidak" && actual!="Tidak" && actual!=expected)wrong++;
                    var q=Quaternion.Euler(0,180,0);turn &= actual==Classify(Quaternion.Inverse(q)*(q*vectors[i]),t);
                }
                sb.AppendLine(string.Format(System.Globalization.CultureInfo.InvariantCulture,"{0:F2},9,{1},{2},{3},{4}",t,fp,miss,wrong,turn));
            }
            return sb.ToString();
        }
        public void Compare(){results=RunComparison();LabEvidence.Save("gestures.csv",results);}
    }
}
