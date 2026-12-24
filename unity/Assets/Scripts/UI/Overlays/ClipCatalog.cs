using System;
using System.Linq;

namespace GS.Unity.UI
{
    internal static class ClipCatalog
    {
        public static readonly (string file, string title, string keys)[] All =
        {
            ("nuklir_serangan.mp4", "Serangan Nuklir (Siang)", "nuklir,hulu ledak,atom"),
            ("nuklir_serangan_malam.mp4", "Serangan Nuklir (Malam)", "nuklir malam"),
            ("nuklir_antar_benua.mp4", "Rudal Nuklir Antarbenua", "antarbenua,icbm"),
            ("nuklir_antar_benua_malam.mp4", "Nuklir Antarbenua (Malam)", "icbm malam"),
            ("musim_dingin_nuklir.mp4", "Musim Dingin Nuklir", "musim dingin,fallout"),
            ("perang_front.mp4", "Pertempuran Front", "perang,front,tempur"),
            ("serangan_udara.mp4", "Serangan Udara", "udara,pesawat,bom"),
            ("serangan_udara_malam.mp4", "Serangan Udara (Malam)", "udara malam"),
            ("superioritas_udara.mp4", "Superioritas Udara", "superioritas"),
            ("rudal_konvensional.mp4", "Serangan Rudal Konvensional", "rudal,misil"),
            ("blokade_laut.mp4", "Blokade Laut", "blokade,armada,laut"),
            ("konvoi_blokade.mp4", "Konvoi Diblokade", "konvoi"),
            ("invasi_amfibi.mp4", "Invasi Amfibi", "amfibi,pendaratan"),
            ("pengepungan.mp4", "Pengepungan Kota", "pengepungan,kepung"),
            ("kota_hancur_perang.mp4", "Kota Hancur Perang", "hancur,puing,kerusakan"),
            ("kota_hancur_perang_malam.mp4", "Kota Hancur (Malam)", "hancur malam"),
            ("kota_hangus_pulih.mp4", "Rekonstruksi Kota", "pulih,rekonstruksi"),
            ("perang_saudara.mp4", "Perang Saudara", "saudara,faksi"),
            ("pemberontakan_pendudukan.mp4", "Pemberontakan Pendudukan", "pemberontakan,pendudukan"),
            ("separatisme_negara_baru.mp4", "Separatisme & Negara Baru", "separatisme,merdeka,pisah"),
            ("negara_runtuh.mp4", "Keruntuhan Negara", "runtuh,kolaps,game over"),
            ("pengungsi.mp4", "Arus Pengungsi", "pengungsi,migran"),
            ("asteroid.mp4", "Tumbukan Asteroid", "asteroid,meteor"),
            ("supervolcano.mp4", "Letusan Supervolcano", "supervolcano"),
            ("letusan_merapi.mp4", "Letusan Gunung Berapi", "merapi,gunung,vulkanik"),
            ("gempa_tsunami.mp4", "Gempa & Tsunami", "gempa,tsunami"),
            ("badai_topan.mp4", "Badai Topan Besar", "topan,badai,siklon"),
            ("badai_matahari.mp4", "Badai Matahari", "matahari,geomagnet"),
            ("banjir_naik_muka_laut.mp4", "Banjir & Muka Laut Naik", "banjir,muka laut,pesisir"),
            ("kebakaran_hutan.mp4", "Kebakaran Hutan Luas", "kebakaran,hutan"),
            ("kekeringan_gagal_panen.mp4", "Kekeringan & Gagal Panen", "kekeringan,panen,gelombang panas"),
            ("runtuh_lapisan_es.mp4", "Runtuhnya Lapisan Es", "lapisan es,glasier"),
            ("kelaparan.mp4", "Krisis Kelaparan", "kelaparan,pangan"),
            ("pandemi.mp4", "Pandemi Global", "pandemi,wabah,penyakit"),
            ("kecelakaan_reaktor.mp4", "Kecelakaan Reaktor", "reaktor,radiasi"),
            ("krisis_keuangan.mp4", "Krisis Keuangan & Utang", "krisis,utang,inflasi,gagal bayar"),
            ("guncangan_minyak.mp4", "Guncangan Harga Minyak", "minyak,energi"),
            ("insiden_ai.mp4", "Insiden & Disrupsi AI", "ai,agi,otomasi,superintelijen"),
            ("terobosan_teknologi.mp4", "Terobosan Teknologi", "terobosan,riset,teknologi"),
            ("kota_tumbuh_megapolitan.mp4", "Kota Tumbuh Megapolitan", "megapolitan,urban"),
            ("megaproyek_selesai.mp4", "Megaproyek Selesai", "megaproyek,infrastruktur"),
            ("peluncuran_roket.mp4", "Peluncuran Roket Antariksa", "roket,antariksa,koloni"),
            ("siang_ke_malam.mp4", "Transisi Siang ke Malam", "siang,malam"),
        };

        public static string Match(string text)
        {
            string lower = (text ?? string.Empty).ToLowerInvariant();
            var found = All.FirstOrDefault(clip =>
                clip.keys.Split(',').Any(key => lower.Contains(key.Trim(), StringComparison.Ordinal))
            );
            return found.file ?? "terobosan_teknologi.mp4";
        }
    }
}
