using UnityEngine;
using System.Collections;
namespace LabGuard
{
    public class IOMonitor : MonoBehaviour
    {
        public LabGame game;
        public float rms;
        public string microphoneStatus="Belum diaktifkan. Klik Aktifkan mikrofon.";
        AudioClip clip; string device; float cooldown; readonly float[] samples=new float[256];
        public void RequestMicrophone(){StartCoroutine(StartMicrophone());}
        IEnumerator StartMicrophone()
        {
            StopMicrophone();
            yield return Application.RequestUserAuthorization(UserAuthorization.Microphone);
            if(!Application.HasUserAuthorization(UserAuthorization.Microphone)){microphoneStatus="Izin mikrofon ditolak. Aktifkan izin Windows > Privasi > Mikrofon.";yield break;}
            if(Microphone.devices.Length==0){microphoneStatus="Tidak ada mikrofon. Hubungkan perangkat dan periksa izin Windows.";yield break;}
            device=Microphone.devices[0];
            try { clip=Microphone.Start(device,true,1,44100); microphoneStatus=clip ? "Memulai: "+device : "Mikrofon gagal dimulai; periksa izin Windows."; }
            catch(System.Exception e){microphoneStatus="Mikrofon gagal: "+e.Message;}
        }
        void Update()
        {
            if(game.module!=1)return;
            if(clip)
            {
                int pos=Microphone.GetPosition(device);
                if(pos>=samples.Length && clip.GetData(samples,pos-samples.Length))
                {float sum=0;foreach(float x in samples)sum+=x*x;rms=Mathf.Sqrt(sum/samples.Length);microphoneStatus="Aktif: "+device;}
                else if(!Microphone.IsRecording(device))microphoneStatus="Tidak merekam; periksa izin/perangkat lalu aktifkan ulang.";
            }
            if(Time.unscaledTime>cooldown && (Input.GetKeyDown(KeyCode.Space)||Input.GetMouseButtonDown(0)||rms>.08f))
            {game.Beep(rms>.08f?700:440);cooldown=Time.unscaledTime+.5f;}
        }
        public void StopMicrophone(){if(device!=null)Microphone.End(device);clip=null;rms=0;microphoneStatus="Mikrofon berhenti. Klik Aktifkan mikrofon.";}
        public void EndSession(){StopAllCoroutines();StopMicrophone();}
        void OnDisable(){StopMicrophone();}
        public string Readout()=> $"Posisi viewer (m): {game.player.view.transform.position:F3}\nOrientasi (derajat): {game.player.view.transform.eulerAngles:F1}\nKeyboard Space: {Input.GetKey(KeyCode.Space)} | Pointer klik: {Input.GetMouseButton(0)} | xy (px): {Input.mousePosition}\nMikrofon RMS (0–1): {rms:F4}\n{microphoneStatus}\nKeyboard: diskret, 0 DoF → status + nada\nMouse: xy piksel, 2 DoF → arah/pilihan + nada\nViewer: xyz + rotasi, 6 DoF simulasi → tampilan\nMikrofon: amplitudo RMS, 0 DoF → meter + nada ambang\nTidak ada audio mikrofon yang diteruskan ke speaker.";
    }
}
