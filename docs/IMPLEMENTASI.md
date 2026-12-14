# LabGuard — pemetaan implementasi

Identitas: Adrian Firmansyah, 2510511015. Konfigurasi terpusat `Assets/UASLabSafety/Configuration/Adrian.asset`: warna #511015, IPD 0,058 m, konvergensi 2 m, k 100 N/m, noise 0,006 m, ambang 0,9 m/s. Ini pengembangan lima modul sesuai arahan pengguna; bukan klaim persyaratan UAS tambahan dari dosen.

## Dasar dan perubahan

Keadaan awal: branch main, commit `81ea4cb`; perubahan lokal `Assets/Prefabs/FadeOut.prefab` sudah ada sebelum pekerjaan dan tidak dimasukkan ke commit implementasi. Branch pengembangan `feat/lab-safety-nim15`. Scene sumber `_Laboratory.unity` disalin melalui Unity Editor API. Geometri, meja, lemari, alat dan papan sumber dipertahankan, dengan penyesuaian intensitas lampu. Script eksperimen/controller lama dilepas hanya dari salinan agar callback Awake tidak memanggil referensi yang tidak terpasang; player lama dinonaktifkan. Kontrol pandangan desktop Alt + mouse dan titik bidik disediakan oleh satu `LabPlayer`; GoogleVR native bukan pengendali scene baru. Scene lama tetap tersedia.

Builder idempotent: jika scene tujuan sudah ada, buka dan validasi tanpa membangunnya ulang atau menimpa perubahan. Material, prefab, konfigurasi, scene dan metadata dihasilkan Unity. Untuk mengubah layout yang sudah dihasilkan, edit scene atau buat versi salinan baru; builder bukan tombol reset destruktif.

Daftar build lama diselesaikan dari GUID nyata: indeks 0 merujuk `LaboratoryApparatusScene` (GUID lama `_Class_002`), indeks 1 Selection, indeks 2–10 eksperimen. `sceneLoad`, `SceneSwticher`, `StartGame` dan `fuseCountDown` tetap memperoleh arti indeks lama. Lab_Utama dan StartGame ditambahkan setelahnya. Mulai game baru dengan membuka Lab_Utama, bukan menekan Build otomatis yang memakai scene legacy pertama.

## Misi, fisika, visibilitas

`LabGame` mengatur tutorial, menu, HUD, hasil dan konteks modul. `LabProgress` menghitung lima ID unik, masing-masing 20 poin: APD, botol, tabung, APAR, jalur keluar. Penalti 5 per kesalahan dengan cooldown satu detik; skor dijepit 0–100. Objektif posisi dievaluasi ulang sehingga memindahkan benda dari zona membatalkan kelengkapannya. Durasi tidak memberi bonus.

`LabItem` memisahkan perilaku dari visual. Botol, tabung dan kotak memakai Rigidbody dan collider. Hold mengubah benda menjadi kinematic, menggunakan MovePosition/MoveRotation pada FixedUpdate; lepas mengembalikan dynamic dan gravitasi. Layer 8 mengidentifikasi benda portabel; layer Ignore Raycast (2) dipakai saat dibawa. Collision dengan CharacterController diabaikan hanya selama hold dan dipulihkan saat lepas. Spherecast membatasi hold terhadap permukaan terdekat. Reset memulihkan pose dan kecepatan; benda di bawah y=-5 otomatis kembali.

`LabZone` memeriksa ID, jarak horizontal, toleransi tinggi, arah atas (dot >0,94), tidak dipegang, tidak kinematic, kecepatan <0,12 m/s. Snap hanya pada pelepasan yang sudah memenuhi toleransi posisi/orientasi. Botol memakai label latihan A, bukan aturan bahan kimia nyata. Tabung hanya ditempatkan tegak; tidak ada simulasi kebocoran/pembakaran.

APAR menggunakan model sumber yang terpasang tetap. Klik mencatat inspeksi; evaluasi tetap memeriksa posisi dan raycast dari titik akses. Jalur keluar menggunakan overlap box terhadap collider benda portabel. Target kecil di belakang kotak jalur menyediakan demonstrasi line of sight: raycast harus mengenai penghalang pertama sebelum benda dapat diinteraksikan. Jarak interaksi dikonfigurasi 2 m. Highlight hanya berlaku pada hasil raycast terdekat.

## Lima modul yang terpasang

| Modul/menu | Implementasi | Parameter dan keluaran |
|---|---|---|
| 1 Fondasi input-output | IOMonitor, LabPlayer | Pose viewer m/derajat, keyboard Space, mouse xy/klik, RMS mikrofon aktual; status visual dan nada cooldown |
| 2 Stereo | StereoRig | Dua kamera ±0,029 m, near 0,30 m, konvergensi 2 m; off-axis/toe-in, IPD nol, slider saat Play |
| 3 Pseudo-haptics | HapticSim | Bantalan dan proxy, penetrasi dari posisi, k 50/100/200, F, amplitudo visual, perlambatan, reset |
| 4 Tracking | Dua TrackerSim | Viewer dan objek, noise sama, filter 0/1/2, pembandingan seed dan waktu sampling yang sama, CSV aktual |
| 5 Gestur/locomotion | GestureLab, LabPlayer | Marker desktop J/K, v relatif kepala, tiga ambang, putar 180°, teleport/smooth, snap 45° |

Semua menu masuk melalui Praktikum UTS di scene yang sama. Keluar modul mengakhiri mikrofon, stereo, tracker dan gerak proxy, memulihkan pose viewer serta mengaktifkan HUD permainan. Tidak ada dua AudioListener aktif. Panel teknis bisa disembunyikan dengan Tab.

### Input-output

| Perangkat/sumber | Data | Satuan | DoF | Output |
|---|---|---|---|---|
| Keyboard | tombol ditekan/dilepas | boolean | 0 | status dan nada Space, locomotion |
| Mouse | posisi, delta dan klik | piksel / delta input | 2 | arah, titik bidik, pilihan, nada klik saat uji |
| Viewer simulasi | posisi/orientasi | m / derajat | 6 | kamera dan panel |
| Mikrofon | RMS 256 sampel dari rekaman | amplitudo ternormalisasi | 0 | meter dan nada jika RMS >0,08 dengan cooldown |

Mikrofon hanya dimulai atas klik Aktifkan mikrofon. Tidak tersambung/izin ditolak ditampilkan sesuai kondisi. Tidak ada loopback speaker. Keberadaan kode bukan bukti perangkat telah diuji.

### Stereo

Frustum off-axis: s=(IPD/2)×near/convergence = 0,029×0,30/2 = 0,00435 m. Mata kiri menggeser frustum +s, kanan -s; sumbu paralel. Toe-in memutar kedua mata menuju titik konvergensi. Near aktual dibaca dari kamera sumber setiap frame. IPD nol menghilangkan disparitas binokular namun ukuran, perspektif dan oklusi tetap memberi kedalaman monokular. Tepi objek/papan dan batang vertikal merupakan geometri nyata, tanpa menggeser citra secara buatan. UI panel bukan overlay stereo VR dan dapat disembunyikan untuk perbandingan.

### Gaya

HitungGaya(k,d) murni menghitung max(0,k)×max(0,d). KirimHaptik menerima F untuk amplitudo clamp(F/10), warna, dan perlambatan kecepatan 0,12/(1+0,35F) m/s. Posisi proxy diukur terhadap permukaan acuan bantalan. Tombol pembandingan menempatkan proxy pada penetrasi yang sama, lalu mengukur ulang dari pose. Pada 0,05 m, hasil 2,5/5/10 N.

| Simulasi ini | Perangkat haptik fisik |
|---|---|
| Warna dan gerak visual melambat | Aktuator memberikan gaya/getaran |
| Tidak ada gaya pada tangan pengguna | Perlu perangkat dan kalibrasi |
| F adalah perhitungan virtual | Gaya fisik perlu pengukuran perangkat |

### Tracking dan hasil

Noise uniform independen ±6 mm per sumbu, bukan klaim RMS 6 mm. EMA alpha 1 / 0,25 / 0,06. Pembandingan menjalankan 400 sampel per filter dengan seed 251051101, interval 10 ms dan langkah acuan +0,20 m pada t=1 s. Galat rata-rata adalah rata-rata jarak keluaran terhadap acuan semua sampel. Jitter adalah RMS vektor galat setelah mean dikeluarkan, pada sampel stabil 0–99 dan 250–399. Waktu respons 90% adalah selisih timestamp langkah terhadap sampel pertama keluaran x≥0,18 m. Filter tanpa smoothing dapat merespons pada sampel yang sama (0 ms); resolusi pengukuran 10 ms. Ini bukan latensi headset/sensor fisik. Simulasi pembandingan memakai clock tetap untuk kesetaraan, bukan framerate komputer.

Hasil eksekusi disimpan `tracking-actual.csv` oleh tes Unity, atau `LabGuardResults/tracking.csv` di Application.persistentDataPath lewat tombol modul. Akurasi berarti dekat pada acuan; presisi berarti variasi kecil. Filter meredam noise acak tetapi tidak otomatis menghilangkan bias sistematis.

### Gestur

Marker bergerak 1,2 m/s saat J (dorong) atau K (angkat), kemudian kembali 0,6 m/s. Delta posisi marker dibagi delta waktu dan diubah ke kerangka kepala. Rotasi kepala tidak dianggap sebagai gerak tangan. Dominansi komponen maju/atas menentukan gestur. Ambang Inspector aktif bisa diubah; UI menyediakan 0,45/0,90/1,80 m/s. Putar 180° mengubah yaw pengendali tunggal sehingga tidak ditimpa emulator lain.

Uji tetap: 9 sampel/ambang. Enam positif terdiri dari dorong dan angkat pada 0,6/1,2/2 m/s. Tiga negatif: gerak maju 0,5; atas 0,3; lateral 2 m/s. False positive = negatif terdeteksi, miss = positif tidak terdeteksi, wrong_direction = label positif salah. `gestures-actual.csv` mencatat hasil eksekusi dan invariansi rotasi 180°. Bukan studi pengguna atau tracking tangan fisik.

Teleport bawaan mengurangi aliran visual kontinu; kenyamanan belum diuji pada partisipan. T memerlukan permukaan mendatar dalam 6 m dan ruang kapsul kosong. L beralih ke smooth WASD; Q/E berputar 45°. Benda perlu dilepas sebelum teleport.

## Aset dan lisensi

- Dasar `chamx2/Laboratory-Simulator`, lisensi root BSD-3-Clause tetap tersedia; jangan menganggap lisensi root mengganti lisensi aset lain.
- GoogleVR dan header Apache-2.0 dipertahankan. Shader demo AO kehilangan include GvrDistortion dalam distribusi sumber; transform desktop standar menggantikan rujukan yang hilang. Dukungan distorsi headset lama tidak diklaim.
- Model lingkungan `_Laboratory`, `lab_table`, `flask_5`, `extinguisher`, `box_1` berasal dari aset repo. Provenance dan ketentuan asli pihak ketiga mengikuti distribusi sumber; tidak ada pembelian/download aset baru.
- Kacamata dua lensa/pengikat, tabung badan/bahu/katup, papan, marka zona, proxy dan target dibuat dari primitive Unity. Hanya alat tambahan memakai primitive; lingkungan sumber tidak diganti.
- Material #511015 dipakai pada papan, aksen meja, badan tabung. Rambu kuning, area hijau dan warna APAR sumber dipertahankan.
- Nada sintetis dibuat saat runtime, tanpa aset suara pihak ketiga baru. Tidak ada paket besar, AI, API, backend atau perubahan render pipeline.

## Bukti pengguna

Rekam menu dengan Alt+mouse, APD membuka botol, ambil/lepas jatuh, tabung tegak vs miring, APAR/jalur keluar, target terhalang, hasil/reset; lalu kelima menu praktikum termasuk mikrofon nyata, stereo tanpa panel, tiga bahan pada d sama, CSV tracking, gestur J/K sesudah 180° dan teleport/smooth. Hasil unit/otomatis tidak menggantikan penilaian visual, audio dan input manusia. Headset/Android belum diuji.
