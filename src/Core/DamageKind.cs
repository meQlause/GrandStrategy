using System.Collections.Generic;

namespace GS.Core
{
    public sealed class DamageKind
    {
        public DamageKind(Recipe reconstruction, DamageRates rates, IReadOnlyDictionary<string, double> impacts)
        {
            Reconstruction = reconstruction;
            Rates = rates;
            Impacts = impacts;
        }

        public string StockId => Reconstruction.RecipeId;

        public Recipe Reconstruction { get; }

        public DamageRates Rates { get; }

        public IReadOnlyDictionary<string, double> Impacts { get; }
    }
}
