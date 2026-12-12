using GS.Core;
using Levels = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Sim
{
    internal sealed class MigrationNode
    {
        public MigrationNode(string id, StockLedger ledger, Levels levels, MigrationLevel policy)
        {
            CountryId = id;
            Ledger = ledger;
            Levels = levels;
            Policy = policy;
        }

        public string CountryId { get; }

        public StockLedger Ledger { get; }

        public Levels Levels { get; }

        public MigrationLevel Policy { get; }

        public IdentityProfile Identity { get; private set; } = IdentityProfile.Empty;

        public bool IsCrisis { get; set; }

        public double Emigrants { get; set; }

        public void SetIdentity(IdentityProfile identity)
        {
            Identity = identity ?? throw new System.ArgumentNullException(nameof(identity));
        }

        public MigrationNode Fresh()
        {
            return new MigrationNode(CountryId, Ledger.Clone(), Levels, Policy)
            {
                IsCrisis = IsCrisis,
                Emigrants = Emigrants,
                Identity = Identity,
            };
        }
    }
}
