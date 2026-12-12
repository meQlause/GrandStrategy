using Ids = System.Collections.Generic.IReadOnlyList<string>;

namespace GS.Core
{
    public sealed class OccupationRules
    {
        public OccupationRules(OccupationRates rates, Ids levyStocks, Ids annexStocks)
        {
            Rates = rates;
            LevyStocks = levyStocks;
            AnnexStocks = annexStocks;
        }

        public OccupationRates Rates { get; }

        public Ids LevyStocks { get; }

        public Ids AnnexStocks { get; }

        public IdentityRules Identity { get; private set; } = IdentityRules.None;

        public OccupationRules WithIdentity(IdentityRules identity)
        {
            return new OccupationRules(Rates, LevyStocks, AnnexStocks) { Identity = identity ?? IdentityRules.None };
        }
    }
}
