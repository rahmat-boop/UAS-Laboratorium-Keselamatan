using UnityEngine;
namespace LabGuard
{
    public class LabZone : MonoBehaviour
    {
        public string accepts;
        public LabItem item;
        public float radius=.32f, heightTolerance=.16f;
        public bool Fits(LabItem value)
        {
            var d=value.transform.position-transform.position;
            return value.id==accepts && new Vector2(d.x,d.z).magnitude<radius && Mathf.Abs(d.y)<heightTolerance && Vector3.Dot(value.transform.up,Vector3.up)>.94f;
        }
        public bool Complete => item && !item.held && Fits(item) && item.body && !item.body.isKinematic && item.body.linearVelocity.magnitude<.12f;
    }
}
