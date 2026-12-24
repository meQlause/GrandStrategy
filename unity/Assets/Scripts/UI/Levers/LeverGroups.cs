using System.Collections.Generic;

namespace GS.Unity.UI
{
    internal static class LeverGroups
    {
        public static IReadOnlyList<(string Name, IReadOnlyList<string> Targets)> All { get; } =
            new (string, IReadOnlyList<string>)[]
            {
                Group(
                    "Rakyat",
                    "budget:kesehatan",
                    "budget:pendidikan",
                    "budget:kesejahteraan",
                    "social:ubi",
                    "migration:immigration",
                    "labor:minimum_wage",
                    "labor:law"
                ),
                Group("Kebijakan", "governance:civil_liberty", "governance:bureaucracy", "climate:carbon_tax"),
                Group(
                    "Pajak & belanja",
                    "tax:income",
                    "tax:consumption",
                    "tax:corporate",
                    "budget:infrastruktur",
                    "budget:investasi",
                    "economy:quality_standard"
                ),
                Group(
                    "Subsidi",
                    "subsidy:pangan",
                    "subsidy:energi",
                    "sector:pertanian",
                    "sector:industri",
                    "sector:cip",
                    "sector:energi_bersih"
                ),
                Group(
                    "Stimulus & kendali",
                    "stimulus:proyek",
                    "stimulus:pajak",
                    "stimulus:kredit",
                    "ownership:state",
                    "price:control"
                ),
                Group(
                    "Dagang",
                    "tariff:pangan",
                    "tariff:energi",
                    "tariff:mineral",
                    "tariff:barang_industri",
                    "tariff:cip",
                    "ban:pangan",
                    "ban:energi",
                    "ban:mineral",
                    "ban:barang_industri",
                    "ban:cip"
                ),
                Group(
                    "Cadangan",
                    "reserve:pangan",
                    "reserve:energi",
                    "reserve:mineral",
                    "reserve:barang_industri",
                    "reserve:cip"
                ),
                Group("Militer", "budget:militer", "military:mobilization", "military:quality"),
                Group("Riset", "research:budget", "ai:program"),
            };

        private static (string, IReadOnlyList<string>) Group(string name, params string[] targets) => (name, targets);
    }
}
