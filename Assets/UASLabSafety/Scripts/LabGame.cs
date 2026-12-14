using UnityEngine;
using System.Linq;
namespace LabGuard
{
    public class LabGame : MonoBehaviour
    {
        public LabConfig config;
        public LabPlayer player;
        public LabProgress progress;
        public LabItem[] items;
        public LabZone[] zones;
        public GameObject menuBoard,technicalObjects;
        public IOMonitor io;
        public StereoRig stereo;
        public HapticSim haptics;
        public TrackerSim viewerTracker,objectTracker;
        public GestureLab gesture;
        public AudioSource speaker;
        public int module;
        [HideInInspector] public int presentationVersion;
        public bool menu=true,paused,tutorial,results,modules,help,credits;
        public bool Overlay=>menu||paused||tutorial||results||modules||help||credits;
        public float volume=.3f;
        float elapsed;
        string message="Selamat datang di laboratorium keselamatan.";
        float messageUntil;
        bool technicalPanel=true;
        Vector3 savedPosition;float savedYaw,savedPitch;bool savedPose;
        GUIStyle text,title,small;
        Vector2 overlayScroll;
        LabWorldLabel[] worldLabels;
        public void SetWorldLabelsVisible(bool visible)
        {
            if(worldLabels==null)worldLabels=GetComponentsInChildren<LabWorldLabel>(true);
            foreach(var label in worldLabels)if(!label.transform.IsChildOf(menuBoard.transform))label.GetComponent<Renderer>().enabled=visible;
        }
        public bool PointerOverUI()
        {
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/800f);
            var point=new Vector2(Input.mousePosition.x/scale,(Screen.height-Input.mousePosition.y)/scale);
            float w=Screen.width/scale,h=Screen.height/scale;
            return menu ? new Rect(20,h-205,340,190).Contains(point) : new Rect(w-180,20,160,40).Contains(point);
        }
        public const string Controls="Alt + mouse: arah pandang | Klik kiri: pilih/kenakan/periksa | F: ambil/lepas\nL: teleport/smooth | T: teleport ke lantai (maks. 6 m) | WASD: smooth\nQ/E: snap 45° | R: reset benda | Tab: panel teknis | Esc: jeda/kembali";
        void Start(){foreach(var i in items)i.Remember();stereo.ipd=config.ipd;stereo.convergence=config.convergence;haptics.stiffness=config.stiffness;viewerTracker.noise=objectTracker.noise=config.noise;gesture.threshold=config.gestureThreshold;technicalObjects.SetActive(false);menuBoard.SetActive(true);}
        void Update()
        {
            if(Input.GetKeyDown(KeyCode.Tab))technicalPanel=!technicalPanel;
            if(!Overlay && module==0){elapsed+=Time.deltaTime;progress.Evaluate();}
            menuBoard.SetActive(menu);
            SetWorldLabelsVisible(!menu);
            foreach(var i in items)if(i.transform.position.y < -5 && !i.held)i.ResetItem();
        }
        public void MenuAction(int action)
        {
            menu=false;
            if(action==0)Restart();
            if(action==1)modules=true;
            if(action==2)help=true;
            if(action==3)credits=true;
            Beep(600);
        }
        public void Use(LabItem item)
        {
            if(item.id=="goggles"){progress.goggles=true;Notify("Kacamata dikenakan. Botol latihan kini dapat diambil.",true);}
            else if(item.id=="extinguisher"){progress.inspected=true;progress.Evaluate();Notify(progress.objectives.Contains("APAR")?"APAR terjangkau dan telah diperiksa.":"Akses APAR belum bebas.",true);}
            else Notify(item.label+(item.portable?" — tekan F untuk ambil.":""),false);
        }
        public void Error(string msg){progress.Error(msg);Notify(msg,false);Beep(180);}
        public void Notify(string msg,bool success){message=msg;messageUntil=Time.unscaledTime+5;if(success)Beep(850);}
        AudioClip tone;
        public void Beep(float frequency)
        {
            if(tone)Destroy(tone);tone=AudioClip.Create("LabGuard feedback",4410,1,44100,false);var data=new float[4410];
            for(int i=0;i<data.Length;i++)data[i]=Mathf.Sin(2*Mathf.PI*frequency*i/44100)*.18f*(1-(float)i/data.Length);
            tone.SetData(data,0);speaker.PlayOneShot(tone,volume);
        }
        public void ResetObjects(){player.Release(false);player.ClearTarget();foreach(var i in items)i.ResetItem();progress.inspected=false;Notify("Posisi benda dipulihkan.",false);}
        public void Restart(){ExitModule();ResetObjects();progress.ResetProgress();elapsed=0;player.ResetPlayer();results=paused=menu=modules=false;tutorial=true;message="";}
        public void TogglePause(){if(menu)return;if(module!=0){ExitModule();modules=true;return;}if(help||credits||modules){help=credits=modules=false;menu=true;return;}paused=!paused;Cursor.visible=true;}
        public void ExitModule()
        {
            stereo.SetActive(false);viewerTracker.End();objectTracker.End();io.EndSession();haptics.active=false;gesture.active=false;
            technicalObjects.SetActive(false);module=0;
            if(savedPose){player.motor.enabled=false;player.transform.position=savedPosition;player.motor.enabled=true;player.yaw=savedYaw;player.pitch=savedPitch;player.view.transform.localRotation=Quaternion.Euler(savedPitch,savedYaw,0);savedPose=false;}
        }
        public void EnterModule(int value)
        {
            ExitModule();player.Release(false);player.ClearTarget();module=value;modules=false;technicalPanel=true;
            savedPosition=player.transform.position;savedYaw=player.yaw;savedPitch=player.pitch;savedPose=true;
            if(value>=2){player.motor.enabled=false;player.transform.position=new Vector3(-1.6f,0,-1.5f);player.motor.enabled=true;player.yaw=0;player.pitch=10;player.view.transform.localRotation=Quaternion.Euler(10,0,0);}
            technicalObjects.SetActive(value>=2);haptics.active=value==3;gesture.active=value==5;
            if(value==2)stereo.SetActive(true);
            if(value==3)haptics.ResetProbe();
            if(value==4)viewerTracker.Begin();
            if(value==5)gesture.Begin();
        }
        void Styles()
        {
            if(text!=null)return;
            text=new GUIStyle(GUI.skin.label){fontSize=18,wordWrap=true,normal={textColor=Color.white}};
            title=new GUIStyle(text){fontSize=28,fontStyle=FontStyle.Bold};small=new GUIStyle(text){fontSize=14};
        }
        bool Button(string caption){return GUILayout.Button(caption,GUILayout.Height(35));}
        void OnGUI()
        {
            Styles();GUI.skin.button.fontSize=18;float scale=Mathf.Min(Screen.width/1280f,Screen.height/800f);GUI.matrix=Matrix4x4.TRS(Vector3.zero,Quaternion.identity,Vector3.one*scale);
            float w=Screen.width/scale,h=Screen.height/scale;
            GUI.color=Color.white;GUI.Label(new Rect(w/2-8,h/2-14,24,28),"•",title);
            GUI.backgroundColor=config.primary;
            if(menu)
            {
                GUI.Box(new Rect(20,20,550,80),"");GUI.Label(new Rect(35,30,530,65),"LABGUARD · Misi Laboratorium Aman\nAlt + mouse, bidik papan menu lalu klik. Atau gunakan tombol di bawah.",text);
                GUILayout.BeginArea(new Rect(20,h-205,340,190),GUI.skin.box);
                if(Button("Mulai Latihan Keselamatan"))MenuAction(0);if(Button("Praktikum UTS"))MenuAction(1);if(Button("Cara Bermain"))MenuAction(2);if(Button("Kredit"))MenuAction(3);GUILayout.EndArea();return;
            }
            if(Overlay)
            {
                GUILayout.BeginArea(new Rect(w/2-360,40,720,h-80),GUI.skin.box);
                overlayScroll=GUILayout.BeginScrollView(overlayScroll);
                GUILayout.Label("LabGuard: Misi Laboratorium Aman",title);
                if(tutorial){GUILayout.Label("Tutorial singkat",title);GUILayout.Label("1. Bidik kacamata lalu klik Kenakan.\n2. Tekan F untuk membawa botol A dan tabung ke zona masing-masing, lalu F untuk melepas.\n3. Periksa APAR dengan klik dan pindahkan kotak dari jalur keluar.\n4. Buka hasil untuk melihat kondisi nyata kelima objektif.\n\nLabel A adalah latihan, bukan aturan kompatibilitas kimia. Kacamata virtual bukan perlindungan fisik.",text);GUILayout.Label(Controls,text);if(Button("Saya mengerti — mulai latihan"))tutorial=false;}
                if(modules){GUILayout.Label("Praktikum UTS · lima modul",title);string[] names={"Fondasi input-output","Stereo: off-axis / toe-in","Gaya dan pseudo-haptics","Tracking dan filter","Gestur dan locomotion"};for(int i=0;i<5;i++)if(Button((i+1)+". "+names[i]))EnterModule(i+1);}
                if(help){GUILayout.Label(Controls,text);GUILayout.Label("Teleport menjadi bawaan untuk mengurangi aliran visual. Tekan L untuk WASD. Target harus berada dalam 2 m dan terlihat tanpa penghalang.\nPraktikum: panel memakai pointer biasa; Alt + mouse tetap untuk melihat.\nHaptics: panah atas/bawah. Gestur desktop: J dorong, K angkat.",text);}
                if(credits){GUILayout.Label(config.student+" · "+config.nim+"\nDasar: chamx2/Laboratory-Simulator (BSD-3-Clause). GoogleVR: Apache-2.0. Lisensi aset pihak ketiga tetap berlaku.\nPengembangan desktop Unity 6; belum diuji pada headset/Android. Lima modul mengikuti arah pengembangan pengguna.",text);}
                if(results){GUILayout.Label($"Hasil latihan: {progress.Score}/100 · {elapsed:F1} detik",title);GUILayout.Label("Objektif lengkap: "+progress.objectives.Count+"/5\n"+string.Join("\n",new[]{"Kacamata","Botol A","Tabung tegak","APAR","Jalur keluar"}.Select(x=>(progress.objectives.Contains(x)?"✓ ":"○ ")+x)),text);GUILayout.Label("Kesalahan (-5/kejadian):\n"+(progress.mistakes.Count==0?"Tidak ada":string.Join("\n",progress.mistakes)),text);GUILayout.Label("Kelengkapan objektif terpisah dari penalti. Durasi tidak menambah skor.",small);if(Button("Lanjutkan memperbaiki"))results=false;if(Button("Ulangi latihan"))Restart();}
                if(paused){GUILayout.Label("Latihan dijeda · timer berhenti",title);if(Button("Lanjut"))paused=false;if(Button("Reset seluruh latihan"))Restart();}
                GUILayout.Label("Volume",small);volume=GUILayout.HorizontalSlider(volume,0,1);
                if(Button("Kembali ke menu")){ExitModule();paused=tutorial=results=modules=help=credits=false;menu=true;}
                GUILayout.EndScrollView();GUILayout.EndArea();return;
            }
            if(module==0)
            {
                GUI.Box(new Rect(15,15,600,135),"");GUI.Label(new Rect(30,25,570,120),$"{(!progress.goggles?"MISI 1 · Persiapan APD":!progress.bottleZone.Complete||!progress.gasZone.Complete?"MISI 2 · Penataan benda":"MISI 3 · Inspeksi akhir")}\nKacamata: {(progress.goggles?"dikenakan":"belum")} | Objektif {progress.objectives.Count}/5 | Skor {progress.Score}\n{(player.held?"F: lepas "+player.held.label:player.target?player.target.label+" — "+(player.target.portable?"F: ambil":"Klik: kenakan/periksa"):"Bidik objek dalam jarak 2 m")}",text);
                GUI.Label(new Rect(20,h-100,w-40,95),Controls+"\nMode: "+(player.smooth?"Smooth / WASD":"Teleport / T ke lantai"),small);
                if(GUI.Button(new Rect(w-180,20,160,40),"Periksa hasil")){progress.Evaluate();results=true;}
                if(Time.unscaledTime<messageUntil)GUI.Label(new Rect(30,165,750,70),message,text);
                return;
            }
            if(!technicalPanel){GUI.Label(new Rect(20,20,500,35),"Tab: tampilkan panel | Esc: keluar praktikum",text);return;}
            GUILayout.BeginArea(new Rect(15,15,580,h-30),GUI.skin.box);
            GUILayout.Label("Praktikum UTS · Modul "+module,title);GUILayout.Label("Tab: sembunyikan panel · Esc: kembali",small);
            if(module==1){GUILayout.Label(io.Readout(),text);if(Button("Aktifkan mikrofon"))io.RequestMicrophone();}
            if(module==2)
            {
                GUILayout.Label($"{(stereo.toeIn?"Toe-in":"Off-axis paralel")}\nIPD {stereo.ipd*1000:F1} mm | konvergensi {stereo.convergence:F2} m\nnear {stereo.source.nearClipPlane:F2} m · s = {stereo.Offset:F5} m",text);
                stereo.ipd=GUILayout.HorizontalSlider(stereo.ipd,0,.08f);stereo.convergence=GUILayout.HorizontalSlider(stereo.convergence,.5f,5);
                if(Button("Tukar off-axis / toe-in"))stereo.toeIn=!stereo.toeIn;
                if(Button("IPD nol"))stereo.ipd=0;if(Button("Pulihkan 58 mm / 2 m")){stereo.ipd=config.ipd;stereo.convergence=config.convergence;}
                GUILayout.Label("Tab untuk melihat kedua gambar tanpa panel. Bandingkan tepi papan dan target. IPD nol menghilangkan disparitas binokular; perspektif/ukuran tetap memberi petunjuk monokular.",text);
            }
            if(module==3)
            {
                GUILayout.Label($"Panah ↑/↓: tekan/tarik alat virtual\nk = {haptics.stiffness:F0} N/m\nd = {haptics.penetration:F4} m\nF = {haptics.force:F2} N | amplitudo {haptics.amplitude:F2}\nKecepatan alat = 0,12/(1 + F × 0,35) m/s",text);
                foreach(float k in new[]{50f,100f,200f})if(Button(k+" N/m")){haptics.stiffness=k;haptics.Measure();}
                if(Button("Bandingkan penetrasi terukur 0,05 m"))haptics.CompareDepth();if(Button("Reset alat"))haptics.ResetProbe();
                GUILayout.Label("Pseudo-haptics: gerak melambat + warna. Tidak ada aktuator atau gaya fisik. Bantalan ini bukan tabung atau bahan kimia.",text);
            }
            if(module==4)
            {
                var tracker=viewerTracker.active?viewerTracker:objectTracker;
                GUILayout.Label("Target: "+(viewerTracker.active?"Viewer (seluruh pandangan)":"Objek")+" · noise ±6 mm per sumbu\nSampling 10 ms; langkah 0,20 m pada t=1 s.",text);
                if(Button("Tukar viewer / objek")){bool viewer=viewerTracker.active;viewerTracker.End();objectTracker.End();if(viewer)objectTracker.Begin();else viewerTracker.Begin();}
                if(Button("Filter: "+tracker.filter+" (0 tanpa, 1 sedang, 2 berat)"))tracker.filter=(tracker.filter+1)%3;
                if(Button("Jalankan perbandingan 3 filter & simpan CSV")){viewerTracker.Compare();objectTracker.results=viewerTracker.results;}
                GUILayout.Label(viewerTracker.results,small);GUILayout.Label("400 sampel/filter, seed sama. Galat rata-rata: jarak dari acuan; jitter RMS: variasi galat saat stabil. Waktu respons 90% adalah timestamp simulasi, bukan latensi headset. Filter meredam noise acak; bias perlu kalibrasi.",text);
            }
            if(module==5)
            {
                GUILayout.Label($"Simulasi marker: J dorong / K angkat\nKecepatan relatif kepala: {gesture.velocity:F2} m/s\nAmbang: {gesture.threshold:F2} m/s | {gesture.detected}\nMode: {(player.smooth?"Smooth WASD":"Teleport T")}; L tukar, Q/E snap 45°",text);
                foreach(float t in new[]{.45f,.9f,1.8f})if(Button("Ambang "+t.ToString("F2")+" m/s"))gesture.threshold=t;
                if(Button("Berbalik 180° lalu ulangi J"))player.yaw+=180;
                if(Button("Uji 9 sampel tetap × 3 ambang & simpan CSV"))gesture.Compare();GUILayout.Label(gesture.results,small);
                GUILayout.Label("6 gestur sengaja (0,6/1,2/2 m/s per arah), 3 negatif (dorong 0,5; angkat 0,3; lateral 2). FP: negatif terdeteksi; gagal: gestur sengaja tidak terdeteksi. Bukan studi pengguna atau tracking tangan fisik.",small);
            }
            GUILayout.EndArea();
        }
    }
}
