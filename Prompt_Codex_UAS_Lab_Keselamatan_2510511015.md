# Prompt Codex: Pengembangan Game Laboratorium Keselamatan Kerja

**Revisi arah pengguna, 14 Desember 2026:** lima modul teknis UTS menjadi dasar yang harus tersedia dan berfungsi. Pengembangannya menggunakan tampilan, lingkungan, dan interaksi dari proyek simulator di repo Rahmat, dengan tema laboratorium keselamatan serta parameter NIM Adrian. Misi baru melengkapi modul UTS, bukan menggantikannya. Ketentuan mempertahankan lima modul ini adalah pilihan pengembangan pengguna; jangan mengklaimnya sebagai persyaratan baru dosen UAS yang belum diberikan.

## Cara memakai

1. Simpan file ini di folder paling luar proyek Unity yang sudah berhasil dijalankan di laptop Rahmat, sejajar dengan `Assets`, `Packages`, dan `ProjectSettings`.
2. Buka folder proyek tersebut di VS Code atau aplikasi Codex, bukan folder induknya dan bukan ZIP.
3. Hentikan Play Mode dan simpan scene. Tutup Unity ketika Codex perlu menjalankan Editor dalam batch mode; jika Editor tetap terbuka, gunakan menu Editor yang disediakan implementasi.
4. Berikan instruksi singkat ini kepada Codex:

> Baca Prompt_Codex_UAS_Lab_Keselamatan_2510511015.md di root proyek ini. Jalankan pengembangannya secara bertahap sampai tersedia scene game yang bisa dimainkan. Periksa kondisi lokal dahulu, pertahankan perbaikan yang sudah ada, dan kerjakan di branch pengembangan. Jangan berhenti pada penulisan rencana atau script tanpa pemasangan ke scene. Uji dengan Unity yang terpasang jika memungkinkan. Laporkan hasil yang benar-benar sudah diperiksa dan langkah manual yang masih diperlukan. Jangan push sebelum saya meminta.

Dokumen ini merupakan instruksi implementasi, bukan laporan bahwa fitur UAS sudah selesai.

## 1. Tujuan pekerjaan

Kembangkan proyek Unity yang ada menjadi game latihan **Laboratorium Keselamatan Kerja**, dengan **lima modul UTS yang tetap berfungsi**. Gunakan kembali lingkungan, aset, tata ruang, papan instruksi, titik bidik, dan alur menu dari repo Rahmat sejauh cocok. Pertahankan pengalaman yang sudah berhasil digunakan: melihat dengan emulator arah kepala, mengarahkan titik bidik, dan memilih objek atau tombol. Tambahkan misi, interaksi benda dengan fisika, pemeriksaan pandangan yang terhalang, serta hasil latihan.

Jangan mengganti pengalaman tersebut dengan scene primitive generik atau game lain yang hanya memiliki tema sama. Buat salinan scene sumber yang paling sesuai lalu sesuaikan identitas, alat, dan materi. Hasilnya harus tetap terasa sebagai pengembangan simulator yang sudah dicoba pengguna.

Tema mengikuti tugas UTS Adrian: meja kerja, botol bahan kimia, kacamata pelindung, APAR, rambu bahaya, dan tabung gas. Tabung gas dipakai sebagai tambahan objek pada pengembangan ini; keberadaannya pada repo sekarang belum dipastikan.

Arahan dosen yang diberikan pengguna: aplikasi VR/AR boleh dikembangkan dari UTS; dapat ditambahkan rigid body, implementasi fisika, dan visibilitas. Tidak harus menambahkan seluruh contoh dosen, tetapi perkembangan dari UTS harus terlihat. Jangan mengarang persyaratan UAS lain yang belum diberikan.

Target awal adalah game yang berjalan di Unity Editor pada Windows, memakai simulasi pandangan desktop. Jangan menyebutnya sudah diuji pada headset atau Android. Tidak perlu menambahkan AI, API berbayar, multiplayer, atau backend.

## 2. Kondisi repo yang sudah diperiksa

- Repository: https://github.com/rahmat-boop/UAS-Laboratorium-Keselamatan
- Branch yang diperiksa: `main`.
- Commit acuan saat dokumen dibuat: `81ea4cb3d669ae74118f6f564ef30c669cbc7658`.
- Tanggal pemeriksaan: 14 Desember 2026. Jika repo/lokal sudah berkembang, kondisi terbaru menjadi acuan; jangan mengembalikan proyek ke commit ini secara paksa.
- `ProjectSettings/ProjectVersion.txt` mencatat Unity **6000.6.0f1**.
- Folder `Assets`, `Packages`, dan `ProjectSettings` sudah ada.
- Scene tersedia di `Assets/Scenes`, termasuk `StartGame.unity`, `Selection.unity`, `LaboratoryApparatusScene.unity`, dan `_Laboratory.unity`.
- `ProjectSettings/EditorBuildSettings.asset` masih menyimpan path `Assets/_Scenes/...`, sedangkan folder `_Scenes` tidak tercantum dalam daftar root `Assets` yang diperiksa. Audit serta perbaiki daftar scene melalui Unity dengan path dan GUID yang benar.
- `Assets/Scripts/sceneLoad.cs` memuat scene berdasarkan build index. `SceneSwticher.cs` juga memakai `sceneIndex`. Mengubah urutan build bisa mengubah tujuannya: periksa semua pemanggilan dan event tombol yang relevan.
- `Assets/Scripts/PlayerMovement.cs` bergerak ketika mouse kiri ditahan dan menggunakan `CharacterController.SimpleMove`. Audit konflik input dengan tombol UI dan pengambilan benda. `SimpleMove` menerima kecepatan; jangan mengalikan kecepatan dengan `Time.deltaTime` dua kali secara tidak tepat.
- `Assets/Scripts/MoveObjects.cs` sudah memiliki logika pengambilan/pelepasan dasar. Jangan mengasumsikan sudah terpasang dan bekerja pada objek UAS baru.
- `Assets/GoogleVR/Scripts/GvrSettings.cs` sudah diperbaiki: Unity 6 mengembalikan `IntPtr.Zero` untuk akses native GoogleVR lama. Ini langkah kompatibilitas desktop, bukan pemulihan dukungan headset Cardboard.
- `Packages/manifest.json` berisi antara lain UGUI, Test Framework, legacy input helpers, dan Purchasing 4.15.0. README asal masih menyebut Unity 2017 dan Cardboard; dokumentasi ini perlu dilengkapi untuk versi pengembangan.
- Kandidat aset ada di `Assets/Game Contents`, `Assets/Prefabs`, `Assets/Materials`, dan folder terkait. Folder `Assets/Models` yang diperiksa hanya memuat `FlippedSphere.fbx`; jangan mengasumsikan semua model berada di sana.
- Pada pengujian pengguna sebelumnya, `StartGame` menampilkan petunjuk. **Alt + gerakan mouse** mengubah arah pandang; titik bidik diarahkan ke tombol lalu klik kiri untuk memilih. Pertahankan alur yang telah berhasil tersebut.
- Screenshot sebelumnya memperlihatkan error include shader demo GoogleVR. Statusnya pada kondisi lokal terbaru belum diuji; periksa Console, referensi material, dan scene yang benar-benar dipakai sebelum mengubah apa pun.
- Pemeriksaan pembuat dokumen ini adalah pemeriksaan sumber GitHub, bukan menjalankan Unity di laptop teman pengguna.

## 3. Identitas dan warna

| Parameter | Nilai |
| --- | --- |
| Nama pengguna acuan | Adrian Firmansyah |
| NIM acuan | `2510511015` |
| Tema | Laboratorium Keselamatan Kerja |
| Warna utama | **`#511015`** |
| Nama pengalaman | **LabGuard: Misi Laboratorium Aman** |

Warna tersebut berasal dari enam digit terakhir NIM, bukan hanya angka `15`. Jadikan parameter ini konfigurasi terpusat yang mudah diubah dari Inspector atau ScriptableObject.

Gunakan `#511015` untuk identitas panel, aksen meja/lemari, papan judul, dan satu material objek utama yang ditetapkan dengan jelas. Pakai teks terang dengan kontras yang memadai. Jangan mengecat semua benda dengan satu warna: APAR, rambu, dan jalur keluar perlu tetap mudah dikenali melalui warna serta bentuk yang sesuai fungsi visualnya.

Parameter UTS yang wajib diterapkan pada modulnya: IPD 58 mm, konvergensi 2 m, kekakuan acuan 100 N/m, noise 6 mm, dan ambang gestur 0,9 m/s. Angka ini bukan sekadar teks profil. Setiap nilai harus terhubung ke implementasi modul yang bersangkutan. Khusus noise tracking, aktifkan pada mode pengujian tracking yang dipilih; kamera permainan normal tidak terus diberi gangguan.

## 3A. Lima modul UTS yang harus tetap tersedia

Sediakan dua jalur dari menu yang sama: **Mulai Latihan Keselamatan** untuk permainan bermisi dan **Praktikum UTS** untuk mengakses lima modul teknis. Fitur yang cocok boleh dipakai langsung dalam misi. Stereo perbandingan dan tracking ber-noise dapat menjadi stasiun uji di dalam lingkungan yang sama agar HUD dan gangguan pengujian tidak mengacaukan permainan utama. Semua modul tetap dapat didemonstrasikan saat Play berjalan.

Audit apakah script UTS asli sudah ada. Jika diberikan di workspace, pakai kembali dan adaptasikan implementasinya. Jika tidak ada, implementasikan berdasarkan spesifikasi di bawah; jangan mengaku sudah memindahkan script/aset UTS yang belum tersedia. Pertahankan nama `IOMonitor.cs`, `StereoRig.cs`, `HapticSim.cs`, `TrackerSim.cs`, dan `GestureLab.cs`, atau sediakan adaptor dengan nama itu bila desain internal dipisah. Jangan membuat kelas duplikat dengan nama sama.

### Modul 1 — Fondasi scene dan input-output

- Sediakan scene `Lab_Utama` sebagai lingkungan keselamatan utama. Salin/adaptasikan scene lab yang sesuai dari repo, bukan membuat proyek baru. Letakkan scene di area pengembangan baru agar file asli tetap tersedia.
- Isi lantai, pembatas ruangan, dan minimal lima objek relevan: meja, botol, kacamata/APD, APAR, rambu. Tambahkan tabung gas sesuai arah pengguna.
- `IOMonitor` membaca posisi viewer dalam meter, orientasi dalam derajat, serta status keyboard, mouse/pointer, dan amplitudo RMS mikrofon secara nyata.
- Masukan yang diuji memicu visual/status serta audio yang relevan. Hindari bunyi setiap frame: gunakan perubahan status, ambang, dan cooldown. Jangan meneruskan suara mikrofon langsung ke speaker sehingga menimbulkan feedback.
- Jika mikrofon tidak tersedia atau izin ditolak, tampilkan status sebenarnya dan petunjuk mengaktifkannya. Jangan menggantinya dengan angka acak atau mengklaim tiga perangkat telah diuji.
- Panel teknis dapat ditampilkan/disembunyikan agar permainan tetap terbaca. Siapkan tabel perangkat, jenis data, satuan, DoF, dan output yang benar-benar diterapkan.

### Modul 2 — Stereo

- `StereoRig` memakai dua kamera berjarak total 0,058 m: posisi relatif kiri/kanan sekitar -0,029/+0,029 m. Bidang parallax nol 2 m.
- Sediakan tampilan berdampingan, mode off-axis dengan sumbu kamera paralel dan frustum bergeser, serta toe-in dengan kamera diputar. Keduanya dapat ditukar saat Play.
- Hitung offset `s = (IPD/2) * nearClip / convergence` memakai near clip kamera yang sebenarnya. Untuk near clip 0,30 m, s = 0,00435 m. Nilai ini harus diperbarui bila parameter berubah.
- Sediakan target/tepi objek yang memudahkan membandingkan korespondensi vertikal. Penanda/pembesaran boleh membantu bukti; jangan menggeser gambar atau mengarang disparitas secara artifisial.
- IPD dan konvergensi dapat diubah untuk demonstrasi. Pada IPD nol, jelaskan hilangnya disparitas binokular; petunjuk kedalaman monokular tetap ada.
- Saat kembali ke permainan normal, pulihkan kamera dan inputnya. Hindari AudioListener ganda atau dua kamera yang memproses input secara terpisah.

### Modul 3 — Simulasi gaya dan pseudo-haptics

- `HapticSim` memisahkan fungsi `HitungGaya()` yang murni menghitung `F = k * d` dari `KirimHaptik()` yang menerima hasil untuk keluaran. Perhitungan tidak memanggil audio, visual, getaran, atau perubahan gerak.
- Tiga bahan menggunakan k = 50, 100, dan 200 N/m. Pada penetrasi terukur 0,05 m, hasil perhitungannya 2,5; 5; dan 10 N.
- Gunakan alat/proxy tangan dan bantalan uji virtual di meja. Penetrasi dihitung dari keadaan simulasi, bukan angka GUI yang ditulis tetap. Jangan menyamakan massa Rigidbody dengan kekakuan pegas.
- Besar gaya memengaruhi perlambatan gerak alat virtual dan indikator visual. Tampilkan d, k, F, dan amplitudo aktual. Sediakan reset serta perbandingan pada penetrasi yang sama.
- Jelaskan bahwa ini pseudo-haptics tanpa aktuator fisik. Latihan material virtual ini bukan tindakan menekan tabung gas atau melakukan prosedur kimia nyata.

### Modul 4 — Viewer/object tracking dan filter

- Pasang `TrackerSim` dua kali: satu untuk viewer/kamera, satu untuk satu objek terhadap acuan. Kedua parameter noise sama, 0,006 m atau 6 mm.
- Pilihan viewer menunjukkan dampak pada seluruh pandangan; pilihan object menunjukkan dampak pada objek yang diuji. Cegah emulator kamera menimpa hasil tracker; pulihkan pose saat keluar dari pengujian.
- Bandingkan tanpa filter, filter sedang, dan filter berat dengan durasi, jumlah sampel/interval, serta profil input/noise yang setara. Gunakan data acuan yang diketahui dari simulator untuk menghitung galat posisi nyata.
- Pisahkan galat rata-rata (mm), variasi/jitter posisi, dan waktu respons (ms). Selisih posisi mentah-terfilter tetap bersatuan mm dan tidak boleh diberi arti keterlambatan waktu.
- Tambahkan uji langkah posisi acuan yang terkontrol, misalnya 0,20 m. Catat waktu perubahan acuan dan waktu keluaran pertama mencapai 90% langkah tersebut, lalu hitung selisih timestamp dalam ms untuk tiap filter. Catat interval sampling dan noise; ukuran ini bernama **waktu respons 90% pada simulasi**, bukan latensi headset atau sensor fisik.
- Hasil filter diperoleh dengan menjalankan uji, bukan menyalin nilai lama 4,473/1,641/0,860 mm sebagai hasil baru. Buat tabel hasil aktual atau sarana merekamnya bila belum dapat dieksekusi.
- Terangkan beda akurasi dan presisi. Smoothing dapat mengurangi komponen noise acak; bias sistematis perlu kalibrasi dan tidak otomatis hilang karena filter.

### Modul 5 — Gestur dan locomotion

- `GestureLab` menyediakan minimal dorong dan angkat tangan. Gunakan kecepatan marker tangan yang dihitung dari perubahan posisi serta waktu nyata, lalu ubah vektornya ke kerangka kepala.
- Boleh memakai tombol untuk mensimulasikan gerak tangan karena pengujian desktop. Labeli sebagai simulasi; jangan mengklaim pelacakan tangan fisik.
- Ambang acuan 0,9 m/s dapat diubah melalui Inspector saat Play. Bandingkan 0,45; 0,90; dan 1,80 m/s dengan sampel serta definisi salah/gagal deteksi yang jelas.
- Sediakan uji berbalik arah 180 derajat lalu mengulangi dorong. Hitungan harus mengikuti kepala/tubuh, bukan sumbu dunia. Atur koordinasi dengan emulator agar orientasi tidak segera ditimpa.
- Sediakan teleport dan smooth locomotion yang dapat ditukar saat Play, serta snap turn 45 derajat. Teleport menjadi bawaan dengan alasan mengurangi aliran visual selama perpindahan; jangan mengklaim kenyamanan sudah diuji pada partisipan.
- Uji sampel simulasi tetap boleh digunakan untuk perbandingan ambang. Jelaskan jumlah dan isi sampelnya, simpan hasil dari eksekusi, dan jangan menyebutnya studi pengguna nyata.

### Koordinasi kelima modul

Kelima modul harus memiliki akses nyata dari menu/stasiun, bukan hanya file script yang tidak dipasang. Aktifkan hanya controller/panel yang diperlukan dalam konteksnya. Keluar dari pengujian mengembalikan input, kamera, audio, keadaan benda, dan HUD ke keadaan permainan normal.

Sediakan pemetaan kontrol pada satu tempat. Contoh: klik kiri untuk pilihan UI/titik bidik, F untuk ambil/lepas, Q/E untuk snap turn, dan tombol modul lain hanya aktif dalam stasiun terkait. Ubah contoh tersebut bila bertabrakan dengan kontrol yang ditemukan; jangan menyuruh pengguna menebak tombol.

Tabel hasil dan bukti UTS lama menjadi referensi pembanding, bukan pengganti pengujian implementasi baru.

## 4. Hasil yang harus tersedia

Buat scene `Assets/UASLabSafety/Scenes/Lab_Utama.unity` yang diturunkan dari salinan scene lab yang sesuai di repo. Scene/menu asli tetap tersedia untuk pembanding. Jika sudah ada `Lab_Utama`, audit dan integrasikan dengan aman agar tidak menimbulkan tujuan scene ambigu.

Alur permainan baru:

**Menu → tutorial singkat → persiapan APD → penataan benda → inspeksi keselamatan → hasil → ulangi/kembali.**

Menu baru harus memiliki tombol “Mulai Latihan”, “Praktikum UTS”, “Cara Bermain”, dan “Kredit”. Pertahankan karakter visual menu/papan petunjuk yang sudah dicoba pengguna, dengan teks Indonesia dan aksen `#511015`. Lakukan integrasi pada salinan scene/menu agar versi yang sudah berhasil tetap bisa dibuka. Hasil akhir mencakup jalur permainan bermisi dan semua modul pada bagian 3A.

Pengguna tidak boleh perlu memasang script dan puluhan referensi Inspector secara manual. Buat scene/prefab dan wiring melalui Editor script yang dapat dijalankan, kemudian hasilkan aset serialisasinya. Jangan hanya menyerahkan kumpulan kelas C#.

## 5. Tiga misi inti

### Misi 1 — Persiapan APD

- Tampilkan kacamata pelindung sebagai benda yang terlihat dan dapat dipilih.
- Pemain memilih “Kenakan” melalui titik bidik/interaksi. Sistem menyimpan status APD dan memberi konfirmasi visual serta audio.
- Pengambilan botol latihan baru diizinkan setelah kacamata dikenakan. Melihat, membaca label, dan membuka menu tetap diizinkan.
- Status ini adalah mekanik latihan, bukan bukti perlindungan fisik pada pengguna.
- Jika mencoba mengambil botol terlalu awal, tampilkan alasan singkat dan jelas; permainan tetap dapat dilanjutkan setelah syarat dipenuhi.

### Misi 2 — Penataan benda

- Sediakan botol berlabel dan zona penempatan dengan label yang cocok. Gunakan label latihan sederhana, misalnya A/B; jangan mengarang aturan kompatibilitas bahan kimia nyata.
- Botol dapat diambil, dibawa, dilepas, jatuh oleh gravitasi, dan bertabrakan dengan meja/lantai.
- Sediakan tabung gas yang mudah dikenali melalui bentuk, katup, label, serta dudukan/zona tujuan. Objektifnya menempatkan tabung secara tegak di dudukan, bukan mencoba kebocoran atau menyalakan gas.
- Validasi penempatan memakai posisi, orientasi, dan keadaan benda yang benar-benar terbaca. Benda yang hanya melintas pada trigger sambil melayang tidak otomatis dianggap tertata.
- Jika memakai snap, aktifkan hanya saat pemain melepaskan benda di zona yang benar dan toleransinya terpenuhi. Tunjukkan snap sebagai bantuan penempatan.
- Bila benda jatuh keluar area, sediakan reset benda ke posisi awal tanpa mengulang seluruh permainan.

### Misi 3 — Inspeksi akhir

- APAR tersedia sebagai model yang dapat diperiksa dan ditempatkan pada zona yang ditandai, atau diperiksa keterjangkauannya jika sudah terpasang tetap. Pilih mekanik yang benar-benar dapat diuji.
- Pemain perlu memastikan jalur keluar bebas dari kotak/benda penghalang yang dapat dipindahkan.
- Pemeriksaan akhir harus membaca keadaan objek dan zona secara nyata; tombol “Selesai” saja tidak boleh meluluskan semua syarat.
- Jangan menambahkan instruksi penanganan kebakaran bahan kimia atau tabung gas tanpa sumber/SOP yang diberikan. Versi awal berfokus pada persiapan, penataan, dan inspeksi.

## 6. Interaksi dan kamera

- Pertahankan cara kontrol yang sudah bekerja: Alt + mouse untuk arah pandang, titik bidik di tengah, klik kiri untuk memilih.
- Tambahkan kontrol desktop yang jelas untuk perpindahan, misalnya WASD. Arahkan instruksi dalam game sesuai implementasi aktual.
- Tentukan tombol ambil/lepas yang konsisten, misalnya `F`, dan cadangkan `Q/E` untuk snap turn bila dipakai. Tampilkan petunjuk ketika objek dapat dijangkau.
- Klik pada menu/interaksi tidak boleh sekaligus menggerakkan pemain maju. Audit `PlayerMovement`, event GoogleVR, dan komponen baru agar tidak memproses aksi yang sama dua kali.
- Hanya satu sistem yang mengendalikan rotasi kamera pada suatu waktu. Jangan memasang emulator GoogleVR dan controller mouse baru yang saling menimpa.
- Tentukan jarak interaksi terukur, misalnya 2 m. Nilai ini bisa diubah dari Inspector.
- Highlight hanya muncul pada target yang valid dan sedang dibidik. Kembalikan material saat target berubah.
- Saat membawa benda, benda tidak boleh memantul liar karena collider pemain sendiri. Gunakan aturan collision/layer yang terarah dan pulihkan keadaan saat dilepas.
- Hindari rigidbody dinamis yang dipaksa berpindah dengan mengubah `transform.position` setiap frame. Pilih mekanik hold yang stabil dan jelaskan transisi kinematic/dynamic jika digunakan.
- Menu pause/hentikan latihan harus mengembalikan kendali kursor dengan jelas.

## 7. Fisika dan visibilitas yang harus terlihat

### Fisika

- Gunakan Rigidbody dan Collider yang sesuai untuk botol, tabung latihan, serta kotak penghalang.
- Benda yang dilepas harus menunjukkan gravitasi dan kontak dengan permukaan; jangan mengganti simulasi dengan animasi jatuh yang selalu sama.
- Tidak boleh menembus lantai, jatuh tanpa batas, atau tetap melayang karena `isKinematic` tidak dipulihkan.
- Jika menampilkan massa, gaya, kecepatan, atau penetrasi, nilainya harus berasal dari konfigurasi/simulasi saat berjalan. Jangan menampilkan angka seolah hasil pengukuran jika belum dihitung.

### Visibilitas untuk interaksi

- Definisikan fitur ini secara jelas sebagai **line of sight dan batas jarak interaksi**, bukan klaim bahwa semua konsep visibilitas perkuliahan sudah tercakup.
- Raycast harus mempertimbangkan collider penghalang pertama. Pemain tidak dapat mengambil/memilih objek melalui dinding, rak tertutup, atau benda penghalang.
- Pisahkan pemeriksaan target dari visual highlight agar highlight tidak menembus dinding.
- Buat satu contoh uji yang mudah didemonstrasikan: objek di balik penghalang tidak dapat dipilih, lalu bisa dipilih setelah penghalang dipindahkan.

## 8. HUD, skor, dan hasil

- Seluruh teks utama berbahasa Indonesia dan mudah dipahami.
- HUD menampilkan misi aktif, petunjuk singkat, status kacamata, serta jumlah objektif selesai.
- Gunakan lima objektif bernilai 20 poin: kacamata, botol, tabung, APAR, dan jalur keluar. Total maksimum 100.
- Objektif dihitung berdasarkan ID unik. Event trigger atau klik yang berulang tidak boleh menggandakan skor.
- Tindakan salah boleh mengurangi 5 poin, dengan pencatatan per kejadian/cooldown agar tidak berkurang setiap frame. Skor tetap dalam 0-100.
- Waktu dicatat sebagai durasi latihan. Hindari memberi insentif untuk mengabaikan keselamatan demi kecepatan.
- Layar hasil memuat skor, objektif yang terpenuhi, kesalahan yang terjadi, dan penjelasan singkat. Bedakan objektif yang lengkap dari skor yang berkurang akibat kesalahan.
- Tombol “Ulangi” mereset posisi benda, skor, daftar kejadian, timer, status APD, highlight, dan status pegangan.
- Pakai umpan balik visual serta bunyi sederhana untuk keberhasilan/kesalahan. Gunakan aset audio yang tersedia dan berlisensi, atau bunyi sintetis ringan. Sediakan pengaturan volume.

## 9. Aset dan tampilan

Audit semua kandidat aset terlebih dahulu. Cari model berdasarkan nama, prefab, bentuk, dan pemakaiannya di scene; jangan menyimpulkan sebuah alat sudah ada hanya dari nama repo.

Jika model UTS milik Adrian belum terdapat di repo, jangan mengaku sudah mengimpornya. Buat prefab pengganti dari primitive Unity yang rapi dan jelas: APAR dengan badan, kepala, selang dan label; tabung dengan katup serta dudukan; kacamata dengan dua lensa dan pengikat. Gunakan satuan/dimensi yang wajar terhadap meja dan pemain. Penggantinya harus terlihat sebagai alat yang dimaksud, bukan hanya cube tanpa identitas.

Prefab pengganti harus bisa ditukar dengan model UTS asli nanti tanpa mengubah sistem misi. Simpan komponen perilaku terpisah dari model visual.

Gunakan tata ruang/model laboratorium dari repo yang sudah ada, dengan pencahayaan terbaca, penanda zona, dan teks yang tidak terpotong. Penggantian menjadi primitive terbatas pada alat yang memang belum tersedia; jangan mengganti seluruh lingkungan yang telah berhasil ditampilkan dengan scene generik baru. Batasi efek berat agar versi awal dapat dijalankan pada laptop teman pengguna. Jangan mengambil aset berbayar atau memasang paket besar tanpa kebutuhan implementasi.

## 10. Struktur implementasi yang disarankan

Gunakan area baru seperti:

```text
Assets/UASLabSafety/
  Scripts/
    Configuration/
    Interaction/
    Missions/
    UI/
  Editor/
  Scenes/
  Prefabs/
  Materials/
  Audio/
  Tests/
docs/
```

Nama kelas bebas disesuaikan hasil audit; hindari membuat dua sistem untuk fungsi sama. Pisahkan konfigurasi, kemajuan misi, interaksi, kontrol benda, dan tampilan.

Sediakan Editor builder yang idempotent, misalnya menu `Tools > Lab Safety > Build UAS Scene`. Menjalankannya dua kali tidak boleh menggandakan player, kamera, EventSystem, collider, atau HUD. Jangan menimpa scene yang sudah diubah pengguna tanpa memeriksa kondisi asetnya.

Gunakan Unity AssetDatabase/Editor API untuk menghasilkan material, prefab, scene, dan `.meta` secara konsisten. Hindari mengarang referensi GUID pada YAML. Bila bekerja lewat YAML, verifikasi referensi dengan metadata nyata.

## 11. Urutan kerja Codex

1. Baca `AGENTS.md` bila ada. Cek `git status`, branch, root proyek, versi Unity, dan perubahan lokal. Pertahankan perubahan pengguna; jangan `reset --hard`, menghapus aset, atau mengganti proyek dengan clone asal.
2. Buat atau gunakan branch pengembangan `feat/lab-safety-nim15` tanpa membuang pekerjaan lokal. Dokumentasikan keadaan awal agar bisa kembali ke versi yang sudah berjalan.
3. Audit input, kamera, UI/event, pemanggilan scene, aset, package, dan error Unity. Pertahankan patch kompatibilitas yang masih diperlukan.
4. Perbaiki jalur scene/build secara terarah. Jangan sekadar mengganti `_Scenes` menjadi `Scenes` tanpa mengecek keberadaan file, GUID, index, dan UnityEvent yang memanggilnya.
5. Buat satu bagian permainan utuh dahulu: menu -> kenakan kacamata -> ambil botol -> letakkan -> konfirmasi. Pastikan scene, prefab, komponen, collider, dan HUD sudah terhubung.
6. Tambahkan tabung, APAR, penghalang jalur, pemeriksaan line of sight, skor, serta reset.
   Integrasikan dan uji kelima modul bagian 3A dalam pengerjaan bertahap ini. Satu bagian permainan yang sudah berjalan adalah checkpoint, bukan alasan berhenti sebelum stereo, haptics, tracking, serta gestur/locomotion tersedia.
7. Periksa shader/material yang dipakai. Untuk error shader demo lama, tentukan apakah shader itu direferensikan game. Perbaiki ketergantungan atau pisahkan demo yang tidak dipakai secara terarah; jangan menghapus seluruh GoogleVR karena sistem yang berjalan masih menggunakannya.
8. Jangan meningkatkan Unity, mengganti render pipeline, atau migrasi total ke OpenXR/XRI hanya untuk fitur versi pertama ini. Jika diperlukan di kemudian hari, jadikan pekerjaan terpisah dengan uji tersendiri.
9. Audit Purchasing/Analytics sebelum mengubah paket. Jangan meng-upgrade mayor paket hanya karena badge deprecated. Jika benar-benar tidak dipakai, penghapusannya harus disertai pemeriksaan referensi dan kompilasi.
10. Cari instalasi Unity yang sesuai di laptop. Jika batch mode dapat dipakai dan tidak bertabrakan dengan Editor aktif, jalankan kompilasi serta pemeriksaan yang relevan dan baca lognya. Jika ada integrasi Editor yang tersedia, boleh digunakan setelah diperiksa kemampuannya.
11. Bila eksekusi Editor tidak memungkinkan, tetap selesaikan kode, builder, dan dokumentasi. Nyatakan uji runtime yang belum dilakukan serta langkah minimal untuk membukanya. Jangan mengklaim gameplay sudah lulus hanya karena tidak ada error pada pembacaan teks.
12. Jangan commit atau push otomatis. Serahkan ringkasan perubahan, hasil uji, file terkait, dan langkah menjalankan kepada pengguna.

## 12. Pemeriksaan penerimaan

Verifikasi kondisi berikut pada game baru; catat hasil aktual beserta keterbatasan:

| Uji | Hasil yang diharapkan |
| --- | --- |
| Buka proyek Unity | Tidak ada error kompilasi; versi dan paket sesuai kondisi lokal. |
| Menu dan perpindahan | Mulai benar-benar membuka scene UAS; tujuan scene tidak tertukar karena build index. |
| Kontrol titik bidik | Alt + mouse dan pemilihan bekerja, tanpa pergerakan pemain tak disengaja. |
| Syarat APD | Botol ditolak sebelum kacamata dikenakan dan dapat diambil setelahnya. |
| Ambil dan lepas | Benda dilepas menjadi dinamis, jatuh, dan berhenti pada permukaan. |
| Penempatan tabung | Hanya posisi/orientasi/zona yang memenuhi syarat yang dihitung. |
| Penghalang pandangan | Objek di balik penghalang tidak bisa dipilih sampai jalurnya terbuka. |
| Pemeriksaan akhir | APAR serta jalur keluar dinilai dari keadaan scene, bukan tombol saja. |
| Event berulang | Satu objektif tidak menambah skor dua kali; satu kejadian salah tidak dihitung tiap frame. |
| Ulangi permainan | Seluruh state dan posisi kembali awal; tidak ada objek/controller ganda. |
| Tampilan | Teks terbaca, `#511015` diterapkan, objek penting tidak pink atau hilang. |
| Kesinambungan visual | Lingkungan dan interaksi dari repo tetap terasa; pengembangan tidak berubah menjadi scene primitive generik. |
| Input-output UTS | Pose serta tiga perangkat dibaca nyata; mikrofon yang tidak tersedia dilaporkan dengan benar; keluaran visual/audio dapat diuji. |
| Stereo UTS | Dua kamera berjarak 58 mm; konvergensi 2 m; off-axis/toe-in dapat ditukar; offset mengikuti near clip. |
| Haptics UTS | Fungsi hitung/keluaran terpisah; k 50/100/200; penetrasi nyata dan perlambatan alat dapat dibandingkan. |
| Tracking UTS | Dua tracker sama-sama 6 mm; tiga filter dibandingkan dengan kondisi setara; mm tidak ditulis sebagai ms. |
| Waktu respons filter | Pengukuran 90% memakai timestamp simulasi, kondisi uji dicatat, dan tidak diklaim sebagai latensi perangkat nyata. |
| Gestur UTS | Dorong/angkat relatif kepala; ambang 0,45/0,9/1,8 diuji; putaran 180 derajat tidak mengubah makna dorong. |
| Locomotion UTS | Teleport/smooth bisa ditukar saat Play; snap turn ada; controller tidak saling menimpa. |
| Sumber proyek | Lisensi serta kredit sumber/aset tetap tersedia. |

Gunakan tes yang bermakna untuk objektif unik, reset state, dan aturan interaksi bila lingkungan mendukung. Fisika, input, kamera, audio, dan tampilan tetap memerlukan pengujian Play Mode/Editor; unit test saja tidak cukup.

## 13. Dokumentasi hasil

Lengkapi README untuk cabang pengembangan: versi Unity aktual, scene awal, menu builder bila diperlukan, kontrol, daftar fitur, cara menjalankan, dan keterbatasan.

Buat catatan singkat pada `docs/`:

- Pemetaan fitur terhadap arahan dosen: rigid body/fisika, visibilitas interaksi, input-output, serta perkembangan dari UTS.
- Pemetaan kelima modul UTS ke scene, script/adaptor, menu, parameter NIM, kontrol, dan bukti aktual. Sertakan tabel input-output, perbandingan simulasi/haptic device, hasil filter dengan satuan yang tepat, serta hasil tiga ambang gestur setelah uji dijalankan.
- Penjelasan teknis stereo, rumus serta perhitungan offset memakai near clip aktual, IPD nol, akurasi/presisi, kerangka kepala, dan pilihan locomotion. Jika dokumentasi UTS turut diperbarui, pertahankan paragraf sejarah yang memang diminta dalam soal UTS; tidak perlu menyisipkannya sebagai langkah permainan.
- Daftar aset yang dipakai, prefab pengganti yang dibuat, dan sumber lisensinya.
- Sumber dasar `chamx2/Laboratory-Simulator`, lisensi root BSD-3-Clause, serta pemberitahuan lisensi komponen seperti GoogleVR/Apache yang memang ada. Pertahankan header dan file lisensinya; lisensi root tidak otomatis menggantikan lisensi semua aset pihak ketiga.
- Hasil pengujian aktual, error yang masih ada, dan bagian yang belum diuji pada headset/Android.
- Bukti yang perlu direkam pengguna: pemakaian kacamata, ambil-lepas botol, penataan tabung, pemeriksaan APAR/jalur, objek di balik penghalang, serta layar hasil/reset.

Jangan membuat laporan akademik final dengan screenshot, angka pengujian, atau klaim perangkat yang belum benar-benar diperoleh. Hasil akhir pekerjaan ini adalah **pengembangan lima modul UTS di dalam game laboratorium keselamatan dengan lingkungan/interaksi repo Rahmat, tambahan misi, fisika, dan visibilitas**, beserta dokumentasi menjalankannya. Jangan menyatakan seluruh pekerjaan selesai bila salah satu modul dasar baru berupa teks konfigurasi atau belum dapat diakses dari game.
