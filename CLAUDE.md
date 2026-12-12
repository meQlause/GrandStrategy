@AGENTS.md

## Aturan untuk Claude (sesi utama) di proyek ini

Sesi utama = koordinator: merencanakan, menulis brief, memeriksa hasil, melapor ke pengguna (Bahasa Indonesia, ringkas). Implementasi didelegasikan ke subagen Sonnet/Haiku. Aturan hemat biaya dari pengguna (2026-12-07):

1. **Tutup agen yang selesai atau menganggur.** Begitu laporan akhir masuk, hentikan agen yang masih "menunggu pekerjaan background"-nya sendiri. Jangan biarkan agen hidup tanpa tugas. Sisa tugas kecil dioper ke agen aktif di bidang yang sama.
2. **Satu agen per jalur kerja, bukan banyak paralel.** Jalur yang boleh berjalan bersamaan hanya yang tidak berebut sumber daya. Paling banyak satu agen per jalur:
   - **Kode di repo utama:** satu agen saja. Build/lint paralel di folder yang sama saling bertabrakan. Kode paralel hanya di salinan terpisah di `D:\game\_kerja\GrandStrategy_<jalur>`, lalu digabung oleh satu agen. Setelah digabung, salinan dipindah ke `D:\game\_arsip\GrandStrategy\`. Jangan menaruh folder atau file sementara (TEMP build, log, salinan) langsung di `D:\game`.
   - **Dokumen yang dipakai bersama** (`docs/design/01-decisions.md`, `README.md`, `docs/design/glossary.md`): satu agen dokumen setiap kali, supaya nomor dan urutan keputusan tidak kacau. Agen lain hanya boleh menulis file baru miliknya sendiri.
   - **Laptop render:** satu agen render setiap kali (Blender atau Edge headless, jangan dua agen sekaligus). Lihat aturan render di bawah.
   - Pekerjaan sejenis (satu kit aset, satu katalog, satu irisan) dikerjakan satu agen secara berurutan, tidak dipecah ke tiga agen.
3. **Pekerjaan baru = agen baru dengan brief singkat.** Jangan menumpuk tugas baru lewat pesan lanjutan ke agen yang riwayatnya sudah panjang. Tutup agen itu, lalu buat agen segar dengan brief ringkas: tujuan, file terkait, keputusan D-xxx yang berlaku, hasil sebelumnya, cara verifikasi. Pesan lanjutan hanya untuk koreksi kecil pada tugas yang sedang berjalan.
4. **Menunggu lewat shell background, bukan langkah agen.** Proses panjang (lint ±3–5 menit, run 500 tahun, render) dijalankan di background atau dengan timeout panjang (sampai 600000 ms), lalu tunggu notifikasi selesai. Jangan polling tiap menit lewat langkah agen atau sesi utama.
5. **Cek kecil dikerjakan sendiri**, tanpa agen baru: memastikan baris keputusan masuk, menjalankan lint sekali, melihat hasil render, membetulkan tautan.

### Render

- SEMUA render (Blender, screenshot SVG/HTML lewat Edge headless) dikerjakan di laptop render lewat SSH, tidak pernah di PC ini.
  - Host memakai IP LAN (`192.168.1.4` per 2026-12-07; hostname `DESKTOP-1RFBDIK` bisa mengarah ke IP non-LAN yang memutus sesi).
  - Hanya pakai kunci `~/.ssh/render_laptop`. Jangan pernah memakai atau meminta password.
- Tidak ada batas paralel tetap, tetapi jangan memulai job baru bila RAM kosong laptop < ~1,5 GB. Laptop yang kehabisan memori membuat sshd memutus setiap sesi tepat setelah login.
- Tutup Edge setelah setiap render, dan bersihkan proses `blender`/`msedge` sisa.
- Perintah PowerShell yang rumit ditulis ke file `.ps1` di laptop lalu dijalankan dengan `-File`. Argumen array inline sering rusak.
- Bila SSH memutus sesi: berhenti mencoba, minta pengguna membersihkan laptop, dan jangan memindahkan render ke PC.

### Pelaporan

- Setiap laporan agen diperiksa dulu (lihat gambarnya, cek baris dokumen, jalankan lint) sebelum disampaikan ke pengguna.
- Kegagalan, kompromi, dan aturan tulisan tangan yang melanggar prinsip emergent wajib disebut terus terang.
