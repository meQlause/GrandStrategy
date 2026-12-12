using System;
using System.Collections.Generic;

namespace GS.Core
{
    public sealed class AiMilitaryRules
    {
        public AiMilitaryRules(int minTier, double productionBonus, double powerBonus, IReadOnlyList<string> recipes)
        {
            MinTier = minTier;
            ProductionBonus = productionBonus;
            PowerBonus = powerBonus;
            Recipes = recipes;
        }

        public static AiMilitaryRules None { get; } = new AiMilitaryRules(0, 0.0, 0.0, Array.Empty<string>());

        public int MinTier { get; }

        public double ProductionBonus { get; }

        public double PowerBonus { get; }

        public IReadOnlyList<string> Recipes { get; }

        public bool IsActive => MinTier > 0;
    }
}
