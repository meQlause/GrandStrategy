using GS.Core;

namespace GS.Unity.UI
{
    internal readonly struct WarMoveText
    {
        private WarMoveText(string icon, string title, string line, string need)
        {
            Icon = icon;
            Title = title;
            Line = line;
            Need = need;
        }

        public string Icon { get; }

        public string Title { get; }

        public string Line { get; }

        public string Need { get; }

        public static WarMoveText From(WarMove move)
        {
            switch (move.Kind)
            {
                case WarMoveKind.SendAid:
                    return New("bantuan", "Kirim bantuan", "Kas dan barang untuk korban perang", "Belum ada korban");
                case WarMoveKind.ProxySupply:
                    return New("kargo", "Dukung diam-diam", "Senjata tanpa ikut perang", "Butuh perang pihak lain");
                case WarMoveKind.NuclearThreat:
                    return New("nuklir", "Ancaman nuklir", "Menekan lawan, merusak nama", "Butuh hulu ledak");
                case WarMoveKind.NuclearTactical:
                    return New("rudal", "Serangan taktis", "Pukulan terbatas di front", "Butuh hulu ledak");
                case WarMoveKind.NuclearStrategic:
                    return New(
                        "serangan_strategis",
                        "Serangan strategis",
                        "Pukulan ke pusat lawan",
                        "Butuh hulu ledak"
                    );
                case WarMoveKind.AnnexOccupied:
                    return New("sasaran", "Caplok", "Jadi bagian negaramu, dunia marah", "Belum menduduki negara");
                case WarMoveKind.LeaveOccupied:
                    return New("damai", "Tinggalkan", "Pendudukan berakhir sekarang", "Belum menduduki negara");
                default:
                    return Proposal(move);
            }
        }

        public static ActionSpec Armed(ActionSpec spec) =>
            new ActionSpec(spec.Icon, "Tekan sekali lagi: " + spec.Title, spec.Line)
            {
                Cost = spec.Cost,
                Run = spec.Run,
            };

        private static WarMoveText Proposal(WarMove move) =>
            move.Terms == PeaceTerms.KeepOccupied
                ? New("sasaran", "Minta wilayah", "Damai dengan wilayah direbut tetap", "Belum menduduki wilayah")
                : New("damai", "Damai batas semula", "Perang berhenti, batas kembali", "Tidak sedang perang");

        private static WarMoveText New(string icon, string title, string line, string need) =>
            new WarMoveText(icon, title, line, need);
    }
}
