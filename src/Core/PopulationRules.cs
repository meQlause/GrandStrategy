using System.Collections.Generic;

namespace GS.Core
{
    public sealed class PopulationRules
    {
        public PopulationRules(string populationId, string foodId, DemographyRates rates, IReadOnlyList<Need> needs)
        {
            PopulationStockId = populationId;
            FoodStockId = foodId;
            Rates = rates;
            Needs = needs;
        }

        public MigrationRules Migration { get; private set; } = MigrationRules.None;

        public IdentityRules Identity { get; private set; } = IdentityRules.None;

        public AgeRules Age { get; private set; } = AgeRules.None;

        public string PopulationStockId { get; }

        public string FoodStockId { get; }

        public DemographyRates Rates { get; }

        public IReadOnlyList<Need> Needs { get; }

        public PopulationRules WithMigration(MigrationRules migration)
        {
            return new PopulationRules(PopulationStockId, FoodStockId, Rates, Needs)
            {
                Migration = migration,
                Identity = Identity,
                Age = Age,
            };
        }

        public PopulationRules WithIdentity(IdentityRules identity)
        {
            return new PopulationRules(PopulationStockId, FoodStockId, Rates, Needs)
            {
                Migration = Migration,
                Identity = identity,
                Age = Age,
            };
        }

        public PopulationRules WithAge(AgeRules age)
        {
            return new PopulationRules(PopulationStockId, FoodStockId, Rates, Needs)
            {
                Migration = Migration,
                Identity = Identity,
                Age = age ?? AgeRules.None,
            };
        }
    }
}
