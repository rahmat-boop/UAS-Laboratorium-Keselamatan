# LabGuard: Misi Laboratorium Aman

Pengembangan desktop **Unity 6000.6.0f1** untuk Adrian Firmansyah (2510511015). Tersedia latihan keselamatan tiga misi dan lima modul praktikum UTS. Lingkungan diadaptasi dari scene laboratorium proyek asal; scene lama tetap tersedia.

## Jalankan

1. Buka proyek ini dengan Unity **6000.6.0f1**, tunggu impor selesai.
2. Buka **`Assets/UASLabSafety/Scenes/Lab_Utama.unity`**, lalu tekan **Play**.
3. Pilih **Mulai Latihan Keselamatan** atau **Praktikum UTS**. Papan dapat dipilih dengan Alt + mouse, titik bidik, klik kiri; tombol pointer juga tersedia.

Scene, prefab dan konfigurasi sudah disertakan; tidak perlu memasang referensi Inspector. `Tools > Lab Safety > Build UAS Scene` membuka dan memvalidasi scene yang sudah ada, atau menghasilkan scene bila belum ada. Tidak menimpa scene yang sudah diedit. `Validate UAS Scene` mengecek wiring dasar. Daftar Build Settings mempertahankan indeks scene legacy; untuk memainkan pengembangan ini buka Lab_Utama secara eksplisit.

Build Windows lokal tersedia di **`Builds/LabGuard/LabGuard.exe`** (folder build tidak diunggah ke Git). Untuk membuatnya ulang, pilih **Tools > Lab Safety > Build Windows Player**; menu ini membangun Lab_Utama sebagai scene awal tanpa mengubah indeks scene legacy. [Catatan validasi](docs/VALIDASI.md) membedakan tes otomatis, build, render, dan bagian yang masih perlu diperiksa langsung.

| Kontrol | Fungsi |
|---|---|
| Alt + mouse | Arah pandang desktop |
| Klik kiri | Pilih menu, kenakan kacamata, periksa APAR |
| F | Ambil/lepas benda dalam 2 m dan tanpa penghalang |
| L | Tukar teleport (bawaan) / smooth |
| T | Teleport ke lantai yang dibidik, maks. 6 m; lepaskan benda dulu |
| WASD | Gerak dalam mode smooth |
| Q / E | Snap turn 45° |
| R | Reset posisi benda tanpa mengulang latihan |
| Esc | Jeda / kembali dari modul |
| Tab | Sembunyikan/tampilkan panel praktikum |
| Panah atas/bawah | Tekan/tarik proxy dalam modul haptics |
| J / K | Simulasikan dorong/angkat pada modul gestur |

Latihan: kenakan APD, tempatkan botol A di zona A, tabung tegak pada dudukan, periksa APAR, kosongkan jalur keluar. Lima objektif ×20 poin, kesalahan -5 dengan cooldown. Hasil menampilkan kelengkapan terpisah dari penalti; tombol Ulangi mereset state. Volume tersedia dalam menu bantuan/jeda. Ini latihan virtual, bukan SOP penanganan bahan kimia atau kebakaran.

Praktikum menyediakan pose/input/mikrofon RMS nyata, off-axis/toe-in, pseudo-haptics tiga kekakuan, viewer/object tracking dengan tiga filter dan pengukuran respons 90%, serta gestur relatif kepala dan locomotion. Mikrofon perlu diaktifkan lewat tombol dan izin sistem. Hasil pembandingan diekspor ke `Application.persistentDataPath/LabGuardResults` (lokasi ditulis di Console).

Lihat [pemetaan implementasi dan lisensi](docs/IMPLEMENTASI.md), [tes Play Mode](docs/playmode-tests.md), [data tracking aktual](docs/tracking-actual.csv) dan [data gestur aktual](docs/gestures-actual.csv). Pengujian otomatis tidak mengklaim mikrofon fisik, input manusia, kenyamanan, headset atau Android sudah diuji. Pemberitahuan paket/komponen legacy dibahas di catatan pengujian.

---

## Dokumentasi proyek asal (historis)

# Laboratory-Simulator
A virtual reality laboratory simulator. The simulation consist of 3 subjects, for physics, biology, and chemistry. Each subject has 3 different types of experiment that you have to complete before going to the next experiment of the selected subject.


# Technical Requirements
Game Engine:
  - Unity 3D Version 2017.4.14f1 LTS
  
3D Modelling Software:
  - Blender 3D
  
Scripting Language:
  - C#
  
Current Platform Availability:
  - Android
  - Google Cardboard
  
  
# Contents

Scene 1:
  - Laboratory Apparatus Scene 
    - This scene introduces some laboratory apparatus to the user. 
    
Scene 2:
  - Subject Selection Scene
    - User selects subject based on what type of experiments they want to conduct.

Scene 3:
  - Experiment scene
    - Each subject contains 3 experiments
    - How to conduct the experiment will be shown in the blackboard inside the scene. 
    - Upon finishing an experiment successfully, A portal to the next experiment will appear in the blackboard shortly.
    
# Game Instruction
  - Navigation
    - Since it is only available for Android Google Cardboard, The user will use its head as the cursor or mouse to navigate all over the place
    
  - Interaction
    - To interact with objects you can either:
      - Stare
      - Press the button of the cardboard located at the upper right. 


 
Note: The game can be navigated without cardboard, to interact you can just tap the screen.

# How to use

If you are new to unity please proceed on this section. 

You can see on the repository, The Asset folder, it contains all the project content that you will see inside your Unity 3D editor or interface. 

## Scripting

This uses C# Mono scripting which can be found in Assets/ Scripts, you can search Scripting on the search bar of the project window to see other Scripts easily.

## Scenes

Unity uses what we called scenes, which contains different contents per each and can be interwined together by using scripts. Scenes can be found in Assets/Scenes/

## 3D Models and other Assets

Can be found on Assets/Game Contents and Assets/ Models folder, unity has the built-in function of prefabricating contents for the developer to be easily replicate things inside the engine or editor, which can be found in Assets/Prefabs



