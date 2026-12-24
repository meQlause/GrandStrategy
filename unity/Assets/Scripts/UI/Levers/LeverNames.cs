using System.Collections.Generic;
using GS.Core;

namespace GS.Unity.UI
{
    internal static class LeverNames
    {
        private static readonly Dictionary<string, (string Label, string Icon)> Known = new Dictionary<
            string,
            (string, string)
        >
        {
            { "tax:income", ("Pajak penghasilan", "pajak_penghasilan") },
            { "tax:consumption", ("Pajak konsumsi", "pajak_konsumsi") },
            { "tax:corporate", ("Pajak perusahaan", "pajak_perusahaan") },
            { "budget:kesehatan", ("Anggaran kesehatan", "kesehatan") },
            { "budget:pendidikan", ("Anggaran pendidikan", "pendidikan") },
            { "budget:kesejahteraan", ("Kesejahteraan", "kesejahteraan") },
            { "budget:infrastruktur", ("Infrastruktur", "infrastruktur") },
            { "budget:investasi", ("Belanja investasi", "investasi") },
            { "budget:militer", ("Anggaran militer", "anggaran_militer") },
            { "research:budget", ("Anggaran riset", "anggaran_riset") },
            { "social:ubi", ("Jaminan pendapatan", "jaminan_pendapatan") },
            { "migration:immigration", ("Imigrasi", "imigrasi") },
            { "governance:civil_liberty", ("Kebebasan sipil", "kebebasan_sipil") },
            { "governance:bureaucracy", ("Birokrasi", "birokrasi") },
            { "climate:carbon_tax", ("Pajak karbon", "pajak_karbon") },
            { "economy:quality_standard", ("Standar mutu", "standar_mutu") },
            { "military:mobilization", ("Rekrutmen", "rekrutmen") },
            { "military:quality", ("Kualitas produksi", "kualitas_produksi") },
            { "ai:program", ("Program AI", "program_ai") },
            { "subsidy:pangan", ("Subsidi pangan", "pangan") },
            { "subsidy:energi", ("Subsidi BBM dan listrik", "energi") },
            { "sector:pertanian", ("Subsidi pertanian", "benih") },
            { "sector:industri", ("Subsidi industri", "barang_industri") },
            { "sector:cip", ("Subsidi cip", "cip") },
            { "sector:energi_bersih", ("Subsidi energi bersih", "iklim") },
            { "stimulus:proyek", ("Proyek stimulus", "infrastruktur") },
            { "stimulus:pajak", ("Potongan pajak", "kepercayaan") },
            { "stimulus:kredit", ("Kredit murah", "investasi") },
            { "ownership:state", ("Kepemilikan negara", "negara") },
            { "price:control", ("Kontrol harga", "terkunci") },
            { "labor:minimum_wage", ("Upah minimum", "anggaran") },
            { "labor:law", ("Hukum perburuhan", "kepuasan") },
        };

        private static readonly Dictionary<string, string> About = new Dictionary<string, string>
        {
            { "tax:income", "Makin tinggi, penerimaan naik dan beban warga bertambah." },
            { "tax:consumption", "Pajak belanja warga, menambah penerimaan negara." },
            { "tax:corporate", "Pajak laba perusahaan, memengaruhi penerimaan dan modal." },
            { "budget:kesehatan", "Belanja layanan kesehatan." },
            { "budget:pendidikan", "Belanja sekolah dan pelatihan." },
            { "budget:kesejahteraan", "Bantuan untuk warga, menambah belanja." },
            { "budget:infrastruktur", "Belanja jalan, pelabuhan, dan jaringan." },
            { "budget:investasi", "Belanja untuk menambah modal produksi." },
            { "budget:militer", "Belanja angkatan bersenjata." },
            { "ban:pangan", "Pangan ditahan di dalam negeri, tetapi uang ekspor hilang." },
            { "ban:energi", "Energi ditahan di dalam negeri, tetapi uang ekspor hilang." },
            { "subsidy:pangan", "Harga pangan warga turun, dibayar anggaran. Warga marah bila dicabut." },
            { "subsidy:energi", "Harga energi warga turun, dibayar anggaran. Warga marah bila dicabut." },
            { "sector:pertanian", "Petani menghasilkan lebih banyak, dibayar anggaran." },
            { "sector:industri", "Pabrik menghasilkan lebih banyak, dibayar anggaran." },
            { "sector:cip", "Pabrik cip dan pusat data tumbuh, dibayar anggaran." },
            { "sector:energi_bersih", "Emisi turun, listrik butuh lebih banyak pekerja, dibayar anggaran." },
            { "stimulus:proyek", "Menghidupkan ekonomi yang lesu. Saat ekonomi penuh, harga yang naik." },
            { "stimulus:pajak", "Uang warga bertambah, utang ikut naik. Paling berguna saat ekonomi lesu." },
            { "stimulus:kredit", "Modal usaha bertambah, tabungan warga tergerus dan harga naik." },
            { "ownership:state", "Laba masuk kas dan kerja lebih aman, tetapi produksi turun dan elite marah." },
            { "price:control", "Harga ditahan paksa, lama-lama produksi turun. Hanya bisa dinaikkan saat darurat." },
            { "labor:minimum_wage", "Pekerja lebih puas, tetapi laba dan lowongan kerja turun." },
            { "labor:law", "Ketat: pekerja lebih aman. Longgar: produksi lebih besar." },
        };

        private const string Sanction = "sanction:";

        public static string Describe(string target) =>
            About.TryGetValue(target, out string line) ? line : "Bandingkan tiap tingkat sebelum menerapkan.";

        public static string Label(string target)
        {
            if (Known.TryGetValue(target, out var entry))
            {
                return entry.Label;
            }

            return target.StartsWith(Sanction) ? "Sanksi ekonomi" : ChartData.Name(Tail(target));
        }

        public static string Icon(string target)
        {
            if (Known.TryGetValue(target, out var entry))
            {
                return entry.Icon;
            }

            return target.StartsWith(Sanction) ? "sanksi" : Tail(target);
        }

        public static string Level(LeverRange range, int index)
        {
            string raw = index >= 0 && index < range.Names.Count ? range.Names[index].Replace('_', ' ') : string.Empty;
            return raw.Length > 0 ? char.ToUpperInvariant(raw[0]) + raw.Substring(1) : $"Tingkat {index + 1}";
        }

        private static string Tail(string target) => target.Substring(target.IndexOf(':') + 1);
    }
}
