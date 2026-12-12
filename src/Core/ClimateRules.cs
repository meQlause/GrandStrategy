using System;
using System.Collections.Generic;
using Atmo = GS.Core.ClimateAtmosphere;
using Coast = GS.Core.ClimateCoastal;
using EmissionsMap = System.Collections.Generic.IReadOnlyDictionary<string, double>;
using Farm = GS.Core.ClimateFarmImpact;

namespace GS.Core
{
    public sealed class ClimateRules
    {
        private static readonly EmissionsMap EmptyEmissions = new Dictionary<string, double>();

        public ClimateRules(Atmo atmosphere, Coast coastal, Farm farmImpact, EmissionsMap emissions)
        {
            Atmosphere = atmosphere ?? throw new ArgumentNullException(nameof(atmosphere));
            Coastal = coastal ?? throw new ArgumentNullException(nameof(coastal));
            FarmImpact = farmImpact ?? throw new ArgumentNullException(nameof(farmImpact));
            Emissions = emissions ?? throw new ArgumentNullException(nameof(emissions));
        }

        public static ClimateRules None { get; } =
            new ClimateRules(ClimateAtmosphere.None, ClimateCoastal.None, ClimateFarmImpact.None, EmptyEmissions);

        public bool IsActive => Emissions.Count > 0;

        public ClimateAtmosphere Atmosphere { get; }

        public ClimateCoastal Coastal { get; }

        public ClimateFarmImpact FarmImpact { get; }

        public EmissionsMap Emissions { get; }

        public CarbonTaxRules CarbonTax { get; private set; } = CarbonTaxRules.None;

        public ClimateMilestones Milestones { get; private set; } = ClimateMilestones.None;

        public string CleanTechBranch { get; private set; } = string.Empty;

        public double CleanTechReductionPerTier { get; private set; }

        public ClimateRules WithPolicy(CarbonTaxRules carbonTax, ClimateMilestones milestones)
        {
            return new ClimateRules(Atmosphere, Coastal, FarmImpact, Emissions)
            {
                CarbonTax = carbonTax ?? CarbonTaxRules.None,
                Milestones = milestones ?? ClimateMilestones.None,
                CleanTechBranch = CleanTechBranch,
                CleanTechReductionPerTier = CleanTechReductionPerTier,
            };
        }

        public ClimateRules WithCleanTech(string branch, double reductionPerTier)
        {
            return new ClimateRules(Atmosphere, Coastal, FarmImpact, Emissions)
            {
                CarbonTax = CarbonTax,
                Milestones = Milestones,
                CleanTechBranch = branch ?? string.Empty,
                CleanTechReductionPerTier = reductionPerTier,
            };
        }

        public double CleanCut(int cleanTier, int carbonTaxStep)
        {
            double techCut = Math.Clamp(cleanTier * CleanTechReductionPerTier, 0.0, 1.0);
            double taxCut = Math.Clamp(CarbonTax.EmissionCut(carbonTaxStep), 0.0, 1.0);
            return 1.0 - ((1.0 - techCut) * (1.0 - taxCut));
        }
    }
}
