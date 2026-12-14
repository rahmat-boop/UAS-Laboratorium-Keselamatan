using UnityEngine;
using System.Text;
using System.Globalization;
namespace LabGuard
{
    public class TrackerSim : MonoBehaviour
    {
        public Transform target;
        public float noise=.006f;
        public int filter;
        public bool active;
        public string results="Jalankan perbandingan untuk memperoleh hasil aktual.";
        Vector3 origin,filtered;Quaternion rotation;float clock;int index;System.Random random;
        public const float Interval=.01f;
        public void Begin(){origin=target.localPosition;rotation=target.localRotation;filtered=origin;clock=0;index=0;random=new System.Random(251051101);active=true;}
        public void End(){if(active){target.localPosition=origin;target.localRotation=rotation;}active=false;}
        public static Vector3 Noise(System.Random rng,float amplitude)=>new Vector3((float)(rng.NextDouble()*2-1),(float)(rng.NextDouble()*2-1),(float)(rng.NextDouble()*2-1))*amplitude;
        public static float Alpha(int f)=>f==0?1:f==1?.25f:.06f;
        void LateUpdate()
        {
            if(!active)return;
            clock+=Time.deltaTime;
            while(clock>=Interval){clock-=Interval;index++;Vector3 reference=origin+Vector3.right*(index%400>=100?.2f:0);filtered=Vector3.Lerp(filtered,reference+Noise(random,noise),Alpha(filter));}
            target.localPosition=filtered;
        }
        public static string RunComparison(float noise)
        {
            var sb=new StringBuilder("filter,noise_m,interval_ms,samples,mean_error_mm,jitter_rms_mm,response90_ms\n");
            for(int f=0;f<3;f++)
            {
                var rng=new System.Random(251051101);Vector3 output=Vector3.zero;double errors=0;Vector3 sum=Vector3.zero;double squares=0;int count=0;float response=-1;
                for(int i=0;i<400;i++)
                {
                    var reference=Vector3.right*(i>=100?.2f:0);
                    output=Vector3.Lerp(output,reference+Noise(rng,noise),Alpha(f));
                    var error=output-reference;errors+=error.magnitude;
                    if(i>=100 && response<0 && output.x>=.18f)response=(i*Interval-100*Interval)*1000;
                    if(i<100 || i>=250){sum+=error;squares+=error.sqrMagnitude;count++;}
                }
                double jitter=System.Math.Sqrt(System.Math.Max(0,squares/count-(sum/count).sqrMagnitude))*1000;
                sb.AppendLine(string.Format(CultureInfo.InvariantCulture,"{0},{1:F3},10,400,{2:F3},{3:F3},{4:F1}",f==0?"Tanpa":f==1?"Sedang":"Berat",noise,errors/400*1000,jitter,response));
            }
            return sb.ToString();
        }
        public void Compare(){results=RunComparison(noise);LabEvidence.Save("tracking.csv",results);}
        void OnDisable(){End();}
    }
}
