# AGENTS.md — serah-terima untuk agen AI

Tujuan: aturan kerja bagi agen AI mana pun yang melanjutkan proyek ini tanpa melihat percakapan asli.
Status: Berlaku sejak fase desain. Pengembangan DIMULAI 2026-12-06 (D-111): koding diizinkan, Fase 1 sedang berjalan.
Terkait: [README](README.md) · [Visi](docs/design/00-vision.md) · [Keputusan](docs/design/01-decisions.md) · [Building blocks](docs/design/02-building-blocks.md) · [Roadmap](docs/design/14-roadmap.md)

## Konteks singkat

Grand strategy geopolitik real-time-with-pause, dunia nyata tahun 2000 sampai 2500, masa depan procedural, simulasi emergent. Dokumen desain tetap dipelihara, dan pengembangan prototipe konsol (Fase 1) sudah dimulai (D-111). Proyek ini TIDAK berhubungan dengan `D:\game\AlienLastStand` (game lain pengguna yang sama); jangan mengambil desain, aset, atau keputusannya kecuali disebut eksplisit di bawah.

## Urutan baca wajib

1. [README.md](README.md)
2. [docs/design/00-vision.md](docs/design/00-vision.md)
3. [docs/design/01-decisions.md](docs/design/01-decisions.md)
4. [docs/design/02-building-blocks.md](docs/design/02-building-blocks.md)
5. Dokumen sistem yang relevan dengan tugas (03–12). Contoh: tugas ekonomi → [05](docs/design/05-economy-resources.md); tugas perang → [08](docs/design/08-war.md); tugas UI → [docs/ui/01-menus.md](docs/ui/01-menus.md), [docs/ui/02-tombol.md](docs/ui/02-tombol.md), dan [docs/ui/03-gaya-ui.md](docs/ui/03-gaya-ui.md) (gaya dan panduan pengerjaan, D-160).
6. Jika tugasnya prototipe/kode: [13-prototype-plan](docs/design/13-prototype-plan.md) dan [14-roadmap](docs/design/14-roadmap.md).
7. [glossary](docs/design/glossary.md) bila ada istilah yang belum jelas.

Jangan mulai bekerja sebelum langkah 1–4 dibaca.

## Prinsip inti: emergent

Lebih baik data + building block daripada aturan tulisan tangan. Sebelum menambahkan aturan, mekanik, atau pengecualian apa pun, tanyakan: "Bisa tidak ini muncul sendiri dari building block yang sudah ada?"

- Konten (teknologi, hukum, sumber daya, resep, kebutuhan, modifier, aksi) adalah data. Menambah teknologi tahun 2300 = menambah data, bukan kode.
- Siapa suka/benci suatu hukum TIDAK ditulis tangan; dihitung dari efeknya pada kebutuhan tiap kelompok.
- Event dipicu oleh angka/kondisi, bukan skrip. Template naratif hanya untuk rasa cerita.
- **Simulasi dalam, kontrol sederhana (D-66):** kalkulasi tetap dalam di bawah kap, tetapi pemain memegang sedikit tuas besar dan melihat hasil dengan tooltip "mengapa". Jangan menambah mekanik yang menuntut pemain mengelola detail (parlemen, pemilu, protes, obligasi satu per satu, mata-mata satu per satu). Pemain adalah bangsa, bukan presiden.
- Kalau terpaksa menambah aturan khusus, catat alasannya di [01-decisions](docs/design/01-decisions.md) sebagai USULAN dan jelaskan mengapa building block tidak cukup.

## Cara memperlakukan penanda keputusan

- **[DISEPAKATI]**: sudah diputuskan pengguna. Jangan diubah, dibalik, atau "diperbaiki" tanpa persetujuan pengguna. Jika menurut Anda keputusan itu bermasalah, sampaikan argumennya ke pengguna dan tunggu.
- **[USULAN]**: pendapat/draf yang belum dikonfirmasi. Boleh dipakai sebagai asumsi kerja, tetapi tandai jelas bahwa itu asumsi, dan jangan membangun sesuatu yang mahal di atasnya tanpa konfirmasi.
- **[DIGANTI]**: keputusan lama yang sudah digantikan keputusan baru (lihat ID penggantinya); baris dipertahankan untuk sejarah dan tidak boleh dipakai sebagai desain berlaku.
- Jangan pernah mengubah [USULAN] menjadi [DISEPAKATI] atas inisiatif sendiri. Hanya pernyataan eksplisit pengguna yang bisa melakukannya.

## Kewajiban pemeliharaan dokumen

- Setiap kali pengguna memutuskan sesuatu: perbarui [01-decisions.md](docs/design/01-decisions.md) (status, catatan, tanggal bila perlu) DAN dokumen sistem yang terdampak, pada sesi yang sama.
- Pertanyaan terbuka yang terjawab dipindahkan dari daftar pertanyaan ke tabel keputusan.
- Jangan membuat angka/rumus penyetelan di DOKUMEN desain. Angka penyetelan hidup di `data/*/*.json` (D-111) dan dibahas lewat hasil prototipe.
- Jangan menciptakan judul game. Jangan menyalin sistem atau nama dari game yang sudah ada; inspirasi genre boleh.

## Bahasa

- Dokumen ditulis dalam Bahasa Indonesia; istilah teknis Inggris baku (tick, stock, modifier, seed, headless, emergent) dibiarkan.
- Pengguna berkomunikasi dalam Bahasa Indonesia; balas dalam Bahasa Indonesia.

## Standar koding

Standar koding ada di [CODING_STANDARDS.md](CODING_STANDARDS.md) (D-93): tanpa komentar di kode, batas ukuran fungsi/file, panjang nama minimum, zero dead code, linter + formatter, modul = proyek/assembly terpisah tanpa siklus.

KODING DIIZINKAN sejak 2026-12-06 (D-111); patuhi standar itu tanpa pengecualian. Angka penyetelan ditaruh di `data/*/*.json`, bukan di kode dan bukan di dokumen desain. Jangan mengedit CODING_STANDARDS.md kecuali tugasnya memang itu. Urutan: prototipe konsol dulu, lalu uji visual Unity/Android; simbol unit dibuat sebagai SVG di `tools/svg` (D-116), gambar dan ikon UI ada di `unity/Assets/Resources/UI/Baja` (D-160); peta = 2.5D Blender geografi nyata di `tools/blender` (D-125).

## Commit git

Aturan pengguna (2026-12-12), berlaku untuk semua agen:

- Pesan commit dalam **Bahasa Inggris** dengan format **Conventional Commits**: `type(scope): summary`. Type yang dipakai: `feat`, `fix`, `refactor`, `perf`, `docs`, `test`, `build`, `chore`, `style`. Scope opsional (mis. `sim`, `map`, `ui`, `data`, `tools`, `docs`). Ringkasan huruf kecil, mode perintah, tanpa titik, maksimal ±72 karakter; badan pesan opsional untuk alasan.
- **Tanpa baris atribusi**: tidak ada `Co-Authored-By`, `Claude-Session`, atau tautan sesi apa pun di pesan commit maupun deskripsi PR.
- Contoh: `refactor(data): move data folders under data/`, `fix(map): keep runways flat on site pads`.
- Push ke `origin` (`meQlause/GrandStrategy`, privat) memakai akun GitHub meQlause tanpa mengganti akun `gh` aktif; jangan pernah memakai `--no-verify`.

## Aturan arsitektur (arah yang disepakati)

- Prototipe dulu, Unity belakangan. Prototipe = konsol C# murni, headless, TIGA negara fiktif iterasi pertama (D-112; menambah negara = menambah JSON), tanpa peta, dengan provinsi abstrak kecil (D-96, D-103). Prototipe KECIL sudah disetujui (D-94). Lihat [13-prototype-plan](docs/design/13-prototype-plan.md).
- Platform target: ANDROID SAJA, UI touch-first (D-107 DISEPAKATI); prototipe konsol tetap di PC. Tanpa hotkey/hover; aturan sentuh = D-108, batasan teknis = D-109 (USULAN).
- Simulasi terpisah dari presentasi: inti C# murni yang bisa jalan headless; UI/rendering hanya membaca state.
- Deterministik dengan seed; save/load penuh sejak awal (masih USULAN, D-14).
- Data-driven (JSON; ScriptableObject nanti); konten dan angka penyetelan tidak di-hardcode.

## Hal yang sering salah

- Menulis aturan "jika X maka Y" untuk perilaku yang seharusnya muncul dari block.
- Menambahkan angka konkret ke dokumen desain.
- Menganggap USULAN sebagai final.
- Menyalin keputusan dari AlienLastStand.
- Memulai Unity atau peta sebelum prototipe membuktikan emergent.
