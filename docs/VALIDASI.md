# Validasi LabGuard

Pengujian pada 14 Desember 2026, Unity 6000.6.0f1 Windows. Sumber spesifikasi disertakan di root. Permintaan langsung pengguna mengizinkan commit/push; catatan larangan push dalam contoh prompt dokumen tidak dipakai sebagai pembatalan permintaan tersebut.

## Bukti yang dijalankan

- Editor mengompilasi implementasi dan menghasilkan scene/prefab/material beserta metadata dengan AssetDatabase.
- **30 pemeriksaan Play Mode lulus** pada eksekusi akhir: alur menu/tutorial, APD, hold/release, jatuh dan kontak meja, posisi/orientasi tabung, penghalang raycast, inspeksi APAR, overlap jalur, skor unik, reset, stereo, haptics, tracking dan akses semua modul. Rincian PASS/FAIL: [playmode-tests.md](playmode-tests.md). Setelah tes ini, perubahan terakhir hanya meningkatkan kontras label praktikum serta melindungi scene yang belum disimpan pada menu Editor; build Windows dikompilasi ulang.
- Build Windows x64 Development: status, jumlah error dan warning aktual ada di [windows-build.txt](windows-build.txt). File lokal `Builds/LabGuard/LabGuard.exe` beserta folder pendampingnya diperlukan untuk menjalankan player; executable saja tidak cukup. Build dikecualikan dari Git.
- [Menu](scene-preview.png), [area misi](mission-preview.png), [stasiun praktikum](practicum-preview.png) adalah **render kamera Unity**, bukan screenshot interaksi manusia atau bukti headset. Render dipakai untuk menemukan dan memperbaiki ukuran label, depth teks dan keterlihatan alat. UI HUD memakai IMGUI dan tidak terdapat pada render kamera ini.
- Pengujian mengulang builder pada scene yang sudah ada dan memvalidasi satu LabGame, satu AudioListener aktif dan referensi kelima modul; scene yang sudah dihasilkan dibuka tanpa membuat controller tambahan.

## Hasil simulasi aktual

Data lengkap: [tracking-actual.csv](tracking-actual.csv), [gestures-actual.csv](gestures-actual.csv). Setiap file dihasilkan eksekusi C# di Unity, bukan penyalinan hasil UTS lama.

| Filter | Galat rata-rata mm | Jitter RMS mm | Respons 90% simulasi ms |
|---|---:|---:|---:|
| Tanpa | 5,768 | 5,972 | 10 |
| Sedang | 3,666 | 2,329 | 80 |
| Berat | 8,699 | 0,983 | 370 |

Galat rata-rata mencakup transien langkah. Karena itu filter berat dapat memiliki jitter lebih rendah tetapi galat rata-rata lebih besar akibat tertinggal dari acuan yang berubah. Detail seed, jendela statistik, amplitudo noise dan interval ada di IMPLEMENTASI.md. Ini pengukuran respons simulator, bukan sensor nyata.

| Ambang m/s | Sampel | False positive | Miss | Salah arah | Konsisten 180° |
|---|---:|---:|---:|---:|---|
| 0,45 | 9 | 1 | 0 | 0 | Ya |
| 0,90 | 9 | 0 | 2 | 0 | Ya |
| 1,80 | 9 | 0 | 4 | 0 | Ya |

## Masalah yang diperbaiki

Path build legacy tidak sesuai direktori; diperbaiki berdasarkan GUID asli dengan indeks tetap. Shader demo GoogleVR mengacu pada include distorsi yang tidak tersedia; kini memakai transform standar desktop. Tiga metadata plugin DLL lama diserialisasi ulang lewat Unity agar format importer didukung. Callback Awake script eksperimen lama tetap dipanggil walau komponen disabled; script tersebut dilepas dari salinan scene, sehingga error referensi lama tidak berjalan dalam Lab_Utama. Scene sumber tidak diubah. Dua material sumber yang digunakan melalui prefab dinormalisasi serialisasinya oleh Unity 6.

Render awal menunjukkan label terlalu besar serta teks menembus papan; ukuran dikurangi dan shader teks memakai ZTest LEqual. Perlengkapan meja yang tumpang tindih dengan stasiun haptics dinonaktifkan pada salinan, dan target stereo/tracking dipindah ke depan rak. Kontrol klik UI dipisahkan dari klik objek agar pilihan menu tidak sekaligus memicu interaksi dunia. Tes tambahan setelah reset sempat gagal pada gerak jatuh; rigidbody kini dibangunkan eksplisit saat reset/lepas, dan fixture teleport tes menunggu satu langkah fisika setelah transisi hold. Pengujian ulang mencatat jatuh dari y=1,64 ke sekitar 1,23 m dan kemudian berhenti di meja; seluruh 30 pemeriksaan lulus.

## Batas pemeriksaan

Warning kode/aset legacy masih ada (API usang, variabel lama tak dipakai, importer/native plugin). Lihat jumlah aktual build; ini tidak dilaporkan sebagai proyek tanpa warning. Paket Purchasing/Analytics tidak di-upgrade/dihapus; belum ada fitur pembelian, backend, atau inisialisasi layanan baru oleh LabGuard.

Helper computer-use gagal tersambung dengan pesan `Computer Use native pipe is unavailable ... (os error 2)`, tetap gagal setelah retry/reset. Karena itu klik/Alt+mouse/WASD secara interaktif, tampilan HUD pada layar pengguna, suara speaker, dan perangkat mikrofon fisik **belum diverifikasi langsung**. Tes otomatis memanggil fungsi permainan dan menjalankan simulasi fisika nyata, bukan mensimulasikan semua penekanan tombol OS. Headset, Android, tracking tangan fisik, aktuator haptik dan kenyamanan peserta belum diuji.

Pemeriksaan manual minimal: buka Lab_Utama lalu Play; coba papan dengan Alt+mouse/klik, selesaikan misi dengan F dan perpindahan, buka tiap modul, aktifkan mikrofon jika tersedia, dengarkan nada dan coba volume, sembunyikan panel stereo dengan Tab, lalu hasil dan Ulangi. Rekam bukti yang diminta dokumen hanya sesudah langkah tersebut benar-benar dilakukan.

## Mengulang pengujian

Tutup Editor proyek sebelum batch. Jalankan Unity dengan `-batchmode -projectPath <root> -executeMethod LabVerification.FinalVerify -logFile Logs/lab-final-verification.log`. Jangan tambahkan `-quit`: runner keluar sendiri setelah Play Mode selesai. Proses ini membangun Windows player, membuat render, kemudian menjalankan tes. Laporan CSV/Markdown akan diperbarui. `BuildAndTest` menjalankan tes tanpa build Windows. Gunakan salinan/worktree khusus untuk menguji perubahan scene pengguna; migrasi scene awal hanya berlaku pada versi presentasi yang belum diperbarui.
