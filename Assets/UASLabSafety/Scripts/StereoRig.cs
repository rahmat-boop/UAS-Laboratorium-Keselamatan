using UnityEngine;
namespace LabGuard
{
    public class StereoRig : MonoBehaviour
    {
        public Camera source,left,right;
        public float ipd=.058f,convergence=2;
        public bool toeIn,active;
        public float Offset=>ipd*.5f*source.nearClipPlane/Mathf.Max(.1f,convergence);
        public void SetActive(bool value){active=value;source.enabled=!value;left.enabled=right.enabled=value;if(!value){left.ResetProjectionMatrix();right.ResetProjectionMatrix();}}
        void LateUpdate()
        {
            if(!active)return;
            Apply(left,-1);Apply(right,1);
        }
        public void Apply(Camera eye,int side)
        {
            eye.transform.localPosition=new Vector3(side*ipd*.5f,0,0);
            eye.transform.localRotation=toeIn ? Quaternion.Euler(0,-side*Mathf.Atan2(ipd*.5f,convergence)*Mathf.Rad2Deg,0) : Quaternion.identity;
            eye.nearClipPlane=source.nearClipPlane;eye.farClipPlane=source.farClipPlane;eye.fieldOfView=source.fieldOfView;
            eye.rect=new Rect(side<0?0:.5f,0,.5f,1);eye.aspect=(float)Screen.width/Screen.height*.5f;
            float n=eye.nearClipPlane, top=n*Mathf.Tan(eye.fieldOfView*.5f*Mathf.Deg2Rad), half=top*eye.aspect;
            float shift=toeIn?0:-side*Offset;
            eye.projectionMatrix=Matrix4x4.Frustum(-half+shift,half+shift,-top,top,n,eye.farClipPlane);
        }
        void OnDisable(){if(source && left && right)SetActive(false);}
    }
}
