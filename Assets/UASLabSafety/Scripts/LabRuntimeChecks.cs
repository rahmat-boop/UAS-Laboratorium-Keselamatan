#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEditor;
namespace LabGuard
{
    public class LabRuntimeChecks : MonoBehaviour
    {
        readonly StringBuilder report=new StringBuilder("# Pengujian otomatis Unity Play Mode\n\n");int failures;
        void Check(bool ok,string label){report.AppendLine((ok?"PASS":"FAIL")+" — "+label);if(!ok)failures++;Debug.Log("LAB_TEST "+(ok?"PASS ":"FAIL ")+label);}
        IEnumerator Start()
        {
            yield return null;yield return null;
            var game=GetComponent<LabGame>();game.menu=false;game.tutorial=false;game.modules=false;
            game.MenuAction(0);Check(game.tutorial&&!game.menu,"Menu Mulai membuka tutorial dengan state baru");game.tutorial=false;
            var bottle=game.zones[0].item;var gas=game.zones[1].item;
            Check(!game.player.Pick(bottle),"Botol ditolak sebelum APD");
            game.Use(System.Array.Find(game.items,x=>x.id=="goggles"));
            Check(game.player.Pick(bottle)&&bottle.body.isKinematic,"APD membuka pengambilan; hold kinematic");
            game.player.Release(false);Check(!bottle.body.isKinematic&&bottle.body.useGravity,"Lepas memulihkan rigidbody dinamis dan gravitasi");
            yield return new WaitForFixedUpdate();
            bottle.body.position=game.zones[0].transform.position+Vector3.up*.6f;bottle.body.linearVelocity=Vector3.zero;bottle.body.WakeUp();float initialY=bottle.body.position.y;
            yield return new WaitForSeconds(.25f);Debug.Log("LAB_FALL y0="+initialY+" pose="+bottle.body.position+" velocity="+bottle.body.linearVelocity);Check(bottle.body.position.y<initialY-.05f,"Botol jatuh oleh gravitasi aktual");
            yield return new WaitForSeconds(1.5f);Check(bottle.body.position.y>.85f && bottle.body.linearVelocity.magnitude<.15f,"Botol berhenti pada permukaan meja");
            game.progress.Evaluate();Check(game.zones[0].Complete,"Botol cocok zona berdasarkan keadaan stabil");
            gas.body.position=game.zones[1].transform.position;gas.body.rotation=Quaternion.Euler(0,0,90);Physics.SyncTransforms();Check(!game.zones[1].Fits(gas),"Tabung miring ditolak");
            gas.body.rotation=Quaternion.identity;gas.body.position=game.zones[1].transform.position;gas.body.linearVelocity=Vector3.zero;gas.body.angularVelocity=Vector3.zero;
            yield return new WaitForSeconds(1);Check(game.zones[1].Complete,"Tabung tegak dan stabil diterima");
            gas.held=true;Check(!game.zones[1].Complete,"Benda masih dipegang tidak meluluskan zona");gas.held=false;
            var box=System.Array.Find(game.items,x=>x.id=="box");var target=System.Array.Find(game.items,x=>x.id=="visibility");
            var origin=new Vector3(3.5f,.7f,1.3f);var direction=(target.transform.position-origin).normalized;
            Physics.SyncTransforms();Physics.Raycast(origin,direction,out var hit,2,~(1<<2),QueryTriggerInteraction.Ignore);Check(hit.collider && hit.collider.GetComponentInParent<LabItem>()==box,"Raycast pertama mengenai penghalang");
            box.body.position=new Vector3(5,.55f,0);Physics.SyncTransforms();Physics.Raycast(origin,direction,out hit,2,~(1<<2),QueryTriggerInteraction.Ignore);Check(hit.collider && hit.collider.GetComponentInParent<LabItem>()==target,"Target terlihat setelah penghalang dipindah");
            game.Use(game.progress.extinguisher);game.progress.Evaluate();Check(game.progress.objectives.Contains("APAR"),"Inspeksi APAR memakai line of sight aktual");Check(game.progress.objectives.Contains("Jalur keluar"),"Jalur keluar dibaca dari overlap collider");
            int score=game.progress.Score;for(int i=0;i<10;i++)game.progress.Evaluate();Check(score==game.progress.Score,"Evaluasi berulang tidak menggandakan skor");
            Check(game.progress.objectives.Count==5,"Lima objektif dapat dilengkapi");
            Check(Mathf.Approximately(HapticSim.HitungGaya(50,.05f),2.5f)&&Mathf.Approximately(HapticSim.HitungGaya(100,.05f),5)&&Mathf.Approximately(HapticSim.HitungGaya(200,.05f),10),"Gaya murni 2,5 / 5 / 10 N");
            game.EnterModule(2);yield return null;Check(Mathf.Abs(Vector3.Distance(game.stereo.left.transform.position,game.stereo.right.transform.position)-.058f)<.00001f,"Jarak kamera stereo aktual 58 mm");Check(Mathf.Abs(game.stereo.Offset-.00435f)<.000001f,"Offset near 0,30 m = 0,00435 m");
            Check(game.stereo.left.transform.localRotation==Quaternion.identity,"Off-axis memiliki sumbu paralel");game.stereo.toeIn=true;yield return null;Check(Quaternion.Angle(game.stereo.left.transform.localRotation,Quaternion.identity)>.1f,"Toe-in memutar kamera");game.ExitModule();Check(game.player.view.enabled&&!game.stereo.left.enabled,"Keluar stereo memulihkan kamera tunggal");
            game.EnterModule(3);game.haptics.CompareDepth();Check(Mathf.Abs(game.haptics.penetration-.05f)<.00001f,"Penetrasi haptics berasal dari pose proxy/bantalan");
            game.EnterModule(4);Vector3 pose=game.player.view.transform.localPosition;yield return new WaitForSeconds(.2f);Check(game.player.view.transform.localPosition!=pose,"Viewer tracking memengaruhi kamera");game.ExitModule();Check(Vector3.Distance(game.player.view.transform.localPosition,new Vector3(0,1.6f,0))<.0001f,"Keluar tracking memulihkan pose viewer");
            File.WriteAllText("docs/tracking-actual.csv",TrackerSim.RunComparison(game.config.noise));File.WriteAllText("docs/gestures-actual.csv",GestureLab.RunComparison());
            var q=Quaternion.Euler(0,180,0);Check(GestureLab.Classify(Quaternion.Inverse(q)*(q*Vector3.forward*1.2f),.9f)=="Dorong","Gestur dorong konsisten setelah rotasi 180 derajat");
            game.EnterModule(5);Check(game.gesture.active,"Modul gestur dapat diakses");game.ExitModule();game.EnterModule(1);Check(game.module==1&&game.io,"Modul input-output dapat diakses (mikrofon tidak diaktifkan otomatis)");game.ExitModule();
            game.Restart();Check(!game.progress.goggles&&game.progress.Score==0&&game.progress.mistakes.Count==0&&!game.player.held,"Ulangi mereset APD, skor, kesalahan, pegangan");
            Check(Vector3.Distance(box.transform.position,box.initialPosition)<.001f,"Ulangi mereset posisi benda");
            game.tutorial=false;game.menu=true;
            yield return null;
            yield return null;
            report.AppendLine("\nBatas: input mouse/keyboard manusia, mikrofon, persepsi audio, kenyamanan, headset dan Android belum diverifikasi oleh tes otomatis.");
            File.WriteAllText("docs/playmode-tests.md",report.ToString());
            Debug.Log("LAB_RUNTIME_TEST_COMPLETE failures="+failures);EditorApplication.Exit(failures==0?0:1);
        }
    }
}
#endif
