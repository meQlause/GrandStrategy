using System.Collections.Generic;

namespace GS.Core
{
    public sealed class WarRules
    {
        private static readonly List<string> NoIds = new List<string>();

        public WarRules(WarStocks stocks, CombatRules combat, MilitaryTables tables, WarTerms terms)
        {
            Stocks = stocks;
            Combat = combat;
            Tables = tables;
            Terms = terms;
            IsActive = true;
        }

        private WarRules()
        {
            Stocks = new WarStocks(string.Empty, string.Empty, string.Empty, string.Empty);
            Combat = EmptyCombat();
            Tables = new MilitaryTables(new List<QualityLevel>(), new List<MobilizationLevel>(), 0.0, NoIds);
            Terms = EmptyTerms();
        }

        public static WarRules None { get; } = new WarRules();

        public bool IsActive { get; }

        public WarStocks Stocks { get; }

        public CombatRules Combat { get; }

        public MilitaryTables Tables { get; }

        public WarTerms Terms { get; }

        public AidRules Aid { get; private set; } = AidRules.None;

        public AnnexationRules Annexation { get; private set; } = AnnexationRules.None;

        public WarUpkeepRules Upkeep { get; private set; } = WarUpkeepRules.None;

        public IdentityRules Identity { get; private set; } = IdentityRules.None;

        public ProxyRules Proxy { get; private set; } = ProxyRules.None;

        public CivilWarRules CivilWar { get; private set; } = CivilWarRules.None;

        public SettlementRules Settlement { get; private set; } = SettlementRules.None;

        public WarRules WithAid(AidRules aid)
        {
            WarRules copy = Copy(Terms);
            copy.Aid = aid ?? AidRules.None;
            return copy;
        }

        public WarRules WithAnnexation(AnnexationRules annexation)
        {
            WarRules copy = Copy(Terms);
            copy.Annexation = annexation ?? AnnexationRules.None;
            return copy;
        }

        public WarRules WithUpkeep(WarUpkeepRules upkeep)
        {
            WarRules copy = Copy(Terms);
            copy.Upkeep = upkeep ?? WarUpkeepRules.None;
            return copy;
        }

        public WarRules WithIdentity(IdentityRules identity)
        {
            IdentityRules resolved = identity ?? IdentityRules.None;
            WarRules copy = Copy(Terms.WithIdentity(resolved));
            copy.Identity = resolved;
            return copy;
        }

        public WarRules WithProxy(ProxyRules proxy)
        {
            WarRules copy = Copy(Terms);
            copy.Proxy = proxy ?? ProxyRules.None;
            return copy;
        }

        public WarRules WithCivilWar(CivilWarRules civilWar)
        {
            WarRules copy = Copy(Terms);
            copy.CivilWar = civilWar ?? CivilWarRules.None;
            return copy;
        }

        public WarRules WithSettlement(SettlementRules settlement)
        {
            WarRules copy = Copy(Terms);
            copy.Settlement = settlement ?? SettlementRules.None;
            return copy;
        }

        private static CombatRules EmptyCombat()
        {
            var supply = new SupplyRules(0.0, 0.0, 0.0, 0.0);
            var battle = new BattleRules(0.0, 0.0, 1.0, new Dictionary<string, double>());
            return new CombatRules(supply, new ForceRules(1.0, 0.0, 0.0), battle);
        }

        private static WarTerms EmptyTerms()
        {
            var rates = new OccupationRates(0.0, 0.0, 0.0);
            var occupation = new OccupationRules(rates, new List<string>(), new List<string>());
            var exhaustion = new ExhaustionRules(string.Empty, new ExhaustionRates(0.0, 0.0, 0.0), 1.0);
            return new WarTerms(occupation, exhaustion, new WarCosts(0.0, 0, 0.0), new WarRelations(0.0, 0.0));
        }

        private WarRules Copy(WarTerms terms)
        {
            return new WarRules(Stocks, Combat, Tables, terms)
            {
                Aid = Aid,
                Annexation = Annexation,
                Upkeep = Upkeep,
                Identity = Identity,
                Proxy = Proxy,
                CivilWar = CivilWar,
                Settlement = Settlement,
            };
        }
    }
}
