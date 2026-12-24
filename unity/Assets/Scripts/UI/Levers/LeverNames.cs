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
        };

        private const string Sanction = "sanction:";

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
