## Aset / render
- Aturan render: SEMUA render di laptop lewat SSH: `ssh -T -i ~/.ssh/render_laptop -o BatchMode=yes ardial@192.168.1.4` (kunci saja, jangan pernah password).
  - Satu agen render setiap kali. Job baru hanya bila RAM kosong ≥ ~1,5 GB. Tutup msedge/blender setelah tiap job.
  - Perintah panjang ditulis ke .ps1 lalu dijalankan dengan `-File`.
- Data dunia 2000: sources/world2000/ (192 negara, WB CC BY 4.0 + CIA Factbook 2000 PD).
- Peta dunia: art/worldmap_world/ (world_z0 + 3 region). Jawa: art/worldmap_sample/ (atlas hijau, landmark procedural, zoom Z1–Z4).
- Ikon teknologi: art/placeholder/tech/ (367 × 3 era), generator tools/svg/make_tech_icons.py.
  - Belum dikerjakan: motif sub-jalur jadi simbol utama, judul kartu atlas mepet, teks digital pucat, nuklir digabung vs dipisah (belum dijawab pengguna).
- Ilustrasi SVG event: art/placeholder/events/<era>/ (435 di atlas), generator tools/svg/make_event_art.py + event_art.json, daftar tools/svg/event_list.json.
  - Dihentikan sebelum render pratinjau di laptop dan sebelum dicek. Perlu: cek jumlah digital/hologram, render lembar kontak + 3 mockup pop-up di laptop, lalu lihat hasilnya.
- Animasi peta: art/events_sample/ (SEMUA Batch A, B, dan C — total 38 klip animasi + lembar 6 frame kunci — SELESAI dirender via Tailscale `100.84.112.39` dan terverifikasi visual di PC pada 2026-12-08).
  - Batch A (11 klip + aftermath/night stills): perang_front, rudal_konvensional, blokade_laut, nuklir_serangan, nuklir_serangan_malam, serangan_udara, serangan_udara_malam, kota_hancur_perang, kota_hancur_perang_malam, kota_hangus_pulih, siang_ke_malam, superioritas_udara, konvoi_blokade, invasi_amfibi, nuklir_antar_benua, nuklir_antar_benua_malam.
  - Batch B (5 klip): pengungsi, letusan_merapi, banjir_naik_muka_laut, pandemi, musim_dingin_nuklir.
  - Batch C (22/22 klip SELESAI 960×432, atlas hijau):
    - C1: pengepungan, perang_saudara, pemberontakan_pendudukan, gempa_tsunami, badai_topan.
    - C2: kekeringan_gagal_panen, kebakaran_hutan, supervolcano, asteroid, badai_matahari, runtuh_lapisan_es.
    - C3: kelaparan, separatisme_negara_baru, negara_runtuh, kota_tumbuh_megapolitan, krisis_keuangan.
    - C4: guncangan_minyak, kecelakaan_reaktor, insiden_ai, megaproyek_selesai, peluncuran_roket, terobosan_teknologi.
  - Script: tools/blender/worldmap/ (blok "events" di worldmap.json).
  - Gaya: atlas hijau, overlay terbaca di HP, 5–7 s, EEVEE 1280×576 (batch C 960×432), setiap klip disertai lembar 6 frame kunci.

## Pertanyaan terbuka ke pengguna
- Ikon teknologi: kerjakan perbaikan? Kartu nuklir digabung atau dipisah (hulu ledak vs rudal)?
- AlienLastStand/CLAUDE.md: perlu aturan agen yang sama?
- Lama: konten prototipe D-114, D-108/D-109, D-36, tingkat kesulitan, folder D:\tmp_* dihapus manual.
