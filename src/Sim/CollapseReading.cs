using System.Collections.Generic;
using GS.Economy;

namespace GS.Sim
{
    public sealed class CollapseReading
    {
        internal CollapseReading(string countryId)
        {
            CountryId = countryId;
        }

        public string CountryId { get; }

        public CollapseStage Stage { get; internal set; }

        public double Arrears { get; internal set; }

        public PayStress Stress { get; internal set; } = PayStress.None;

        public double Stability { get; internal set; } = 1.0;

        public double StabilityLimit { get; internal set; }

        public double Hold { get; internal set; } = 1.0;

        public int MonthsLeft { get; internal set; }

        public IReadOnlyList<string> AtRisk { get; internal set; } = new List<string>();

        public IReadOnlyList<string> Rebels { get; internal set; } = new List<string>();

        public bool IsCapitalFight { get; internal set; }

        public double CapitalTilt { get; internal set; }

        public double RebelTroops { get; internal set; }

        public int FallenYear { get; internal set; }

        public bool HasFallen => FallenYear > 0;
    }
}
