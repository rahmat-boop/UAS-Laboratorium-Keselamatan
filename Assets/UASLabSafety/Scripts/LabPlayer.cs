using UnityEngine;
namespace LabGuard
{
    public class LabPlayer : MonoBehaviour
    {
        public Camera view;
        public CharacterController motor;
        public LabGame game;
        public bool smooth;
        public float yaw,pitch;
        public LabItem target,held;
        Collider[] heldColliders;
        Vector3 spawn;
        void Start(){ spawn=transform.position; Cursor.visible=true; }
        public void ResetPlayer(){ Release(false); motor.enabled=false; transform.position=spawn; motor.enabled=true; yaw=pitch=0; view.transform.localRotation=Quaternion.identity; }
        void Update()
        {
            if(!game) return;
            if(Input.GetKeyDown(KeyCode.Escape)){game.TogglePause(); return;}
            if(game.menu)
            {
                if(Input.GetKey(KeyCode.LeftAlt)||Input.GetKey(KeyCode.RightAlt)){yaw+=Input.GetAxis("Mouse X")*2;pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*2,-75,75);view.transform.localRotation=Quaternion.Euler(pitch,yaw,0);}
                if(Input.GetMouseButtonDown(0) && !game.PointerOverUI() && Physics.Raycast(view.transform.position,view.transform.forward,out var menuHit,5,~(1<<2),QueryTriggerInteraction.Ignore))
                {var button=menuHit.collider.GetComponent<LabMenuButton>();if(button)game.MenuAction(button.action);}
                ClearTarget();return;
            }
            if(game.Overlay) { ClearTarget(); return; }
            bool tracking=game.module==4;
            if(!tracking && (Input.GetKey(KeyCode.LeftAlt)||Input.GetKey(KeyCode.RightAlt)))
            { yaw+=Input.GetAxis("Mouse X")*2; pitch=Mathf.Clamp(pitch-Input.GetAxis("Mouse Y")*2,-75,75); }
            if(!tracking)
            {
                if(Input.GetKeyDown(KeyCode.Q)) yaw-=45;
                if(Input.GetKeyDown(KeyCode.E)) yaw+=45;
                view.transform.localRotation=Quaternion.Euler(pitch,yaw,0);
            }
            if(Input.GetKeyDown(KeyCode.L)) smooth=!smooth;
            if(game.module==0 || game.module==1 || game.module==5)
            {
                var forward=Vector3.ProjectOnPlane(view.transform.forward,Vector3.up).normalized;
                var right=Vector3.Cross(Vector3.up,forward);
                var motion=smooth ? Vector3.ClampMagnitude(forward*Input.GetAxisRaw("Vertical")+right*Input.GetAxisRaw("Horizontal"),1)*2 : Vector3.zero;
                motor.SimpleMove(motion);
                if(!smooth && Input.GetKeyDown(KeyCode.T)) Teleport();
            }
            if(game.module!=0){ClearTarget();return;}
            ClearTarget();
            if(Physics.Raycast(view.transform.position,view.transform.forward,out var hit,game.config.interactionDistance,~(1<<2),QueryTriggerInteraction.Ignore))
            { target=hit.collider.GetComponentInParent<LabItem>(); if(target && target!=held) target.Highlight(true); }
            if(Input.GetKeyDown(KeyCode.F)) { if(held) Release(true); else if(target && target.portable) Pick(target); }
            if(Input.GetMouseButtonDown(0) && !game.PointerOverUI() && target) game.Use(target);
            if(Input.GetKeyDown(KeyCode.R)) game.ResetObjects();
        }
        public void ClearTarget(){if(target)target.Highlight(false);target=null;}
        public bool Pick(LabItem item)
        {
            if(item.id=="bottle" && !game.progress.goggles){game.Error("Kenakan kacamata sebelum mengambil botol.");return false;}
            held=item; item.held=true; item.body.isKinematic=true;
            heldColliders=item.GetComponentsInChildren<Collider>();
            foreach(var c in heldColliders) Physics.IgnoreCollision(c,motor,true);
            SetLayer(item.gameObject,2);
            return true;
        }
        static void SetLayer(GameObject root,int layer){root.layer=layer;foreach(Transform child in root.transform)SetLayer(child.gameObject,layer);}
        void FixedUpdate()
        {
            if(!held)return;
            Vector3 destination=view.transform.position+view.transform.forward*.9f-Vector3.up*.2f;
            if(Physics.SphereCast(view.transform.position,.25f,(destination-view.transform.position).normalized,out var hit,Vector3.Distance(view.transform.position,destination),~(1<<2),QueryTriggerInteraction.Ignore))
                destination=view.transform.position+(destination-view.transform.position).normalized*Mathf.Max(.3f,hit.distance-.05f);
            held.body.MovePosition(destination); held.body.MoveRotation(Quaternion.Euler(0,yaw,0));
        }
        public void Release(bool snap)
        {
            if(!held)return;
            var item=held;
            if(snap)foreach(var zone in game.zones)if(zone.Fits(item)){item.body.position=zone.transform.position;item.body.rotation=Quaternion.identity;game.Notify("Bantuan penempatan: benda disejajarkan di zona.",true);break;}
            item.body.isKinematic=false; item.body.useGravity=true;item.body.linearVelocity=Vector3.zero;item.body.angularVelocity=Vector3.zero;item.held=false;
            item.body.WakeUp();
            SetLayer(item.gameObject,8);
            foreach(var c in heldColliders)Physics.IgnoreCollision(c,motor,false);
            held=null;heldColliders=null;
        }
        void Teleport()
        {
            if(held){game.Notify("Lepaskan benda sebelum teleport.",false);return;}
            if(!Physics.Raycast(view.transform.position,view.transform.forward,out var hit,6,~(1<<2),QueryTriggerInteraction.Ignore) || hit.normal.y<.95f)return;
            Vector3 feet=hit.point+Vector3.up*.05f;
            if(Physics.CheckCapsule(feet+Vector3.up*.3f,feet+Vector3.up*1.5f,.28f,~(1<<2),QueryTriggerInteraction.Ignore))return;
            motor.enabled=false;transform.position=feet;motor.enabled=true;
        }
    }
}
