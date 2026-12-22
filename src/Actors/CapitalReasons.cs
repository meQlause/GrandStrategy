using System.Collections.Generic;

namespace GS.Actors
{
    public static class CapitalReasons
    {
        public const string Opening = "modal awal";
        public const string Accrual = "pemasukan dari stabilitas";
        public const string Upkeep = "pemeliharaan dan kedaulatan";
        public const string Clipped = "terpotong batas";
        public const string Agenda = "bonus agenda";
        public const string Refund = "pengembalian";
        public const string Policy = "belanja kebijakan";
        public const string Diplomacy = "belanja diplomasi";
        public const string War = "belanja perang";
        public const string Integration = "belanja integrasi provinsi";
        public const string Other = "belanja lainnya";

        private static readonly Dictionary<CandidateKind, string> Kinds = new Dictionary<CandidateKind, string>
        {
            { CandidateKind.War, War },
            { CandidateKind.Peace, War },
            { CandidateKind.Diplomacy, Diplomacy },
            { CandidateKind.Organization, Diplomacy },
            { CandidateKind.Aid, Diplomacy },
            { CandidateKind.Integration, Integration },
            { CandidateKind.Step, Policy },
            { CandidateKind.Package, Policy },
            { CandidateKind.Crisis, Policy },
        };

        public static string ForKind(CandidateKind kind) =>
            Kinds.TryGetValue(kind, out string? reason) ? reason : Other;
    }
}
