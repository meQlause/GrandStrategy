using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Society;

namespace GS.Sim
{
    internal static class MigrationNodes
    {
        public static IReadOnlyList<MigrationFlow> Run(IReadOnlyList<Country> live, ModelSet models, MigrationStep step)
        {
            string people = models.Content.World.Population.PopulationStockId;
            var nodes = live.Select(item => For(item, item.Ledger, models)).ToList();
            List<double> before = live.Select(item => item.Ledger.Get(people)).ToList();
            IReadOnlyList<MigrationFlow> flows = step.Run(nodes, models.Trade);
            for (int index = 0; index < live.Count; index++)
            {
                live[index].UpdateIdentity(nodes[index].Identity);
                live[index].Age.Resettle(before[index], live[index].Ledger.Get(people));
            }

            return flows;
        }

        public static MigrationNode For(Country country, StockLedger ledger, ModelSet models)
        {
            string countryId = country.CountryId;
            SocietyReading society = models.Society.Read(countryId);
            double income = models.Finance.Read(countryId).LivingStandard;
            double standard = country.Modifiers.Resolve(SocietyKeys.LivingStandard, income);
            var levels = new Dictionary<string, double>
            {
                { SocietyKeys.LivingStandard, standard },
                { SocietyKeys.Stability, society.Stability },
                { SocietyKeys.Jobs, 1.0 - society.Unemployment },
            };
            MigrationLevel policy = Policy(countryId, models);
            var node = new MigrationNode(countryId, ledger, levels, policy)
            {
                IsCrisis = society.IsExtreme || models.War.IsWarZone(countryId),
                Emigrants = society.Emigrants,
            };
            node.SetIdentity(country.Identity);
            return node;
        }

        private static MigrationLevel Policy(string countryId, ModelSet models)
        {
            MigrationRules rules = models.Content.World.Population.Migration;
            FiscalPolicy policy = models.Finance.Policy(countryId);
            bool isSet = policy.Steps.ContainsKey(MigrationKeys.Immigration);
            if (!rules.IsActive || !isSet)
            {
                return new MigrationLevel(string.Empty, 0.0, 0.0);
            }

            return rules.Table.Level(policy.Steps[MigrationKeys.Immigration]);
        }
    }
}
