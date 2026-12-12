using System;
using System.Collections.Generic;
using GS.Core;
using Policies = System.Collections.Generic.IReadOnlyDictionary<string, GS.Data.IntegrationPolicyRule>;

namespace GS.Data
{
    public sealed class ProvinceLifeRules
    {
        public string PopulationId { get; internal set; } = string.Empty;

        public IdentityRules Identity { get; internal set; } = IdentityRules.None;

        public double OutflowRate { get; internal set; }

        public IReadOnlyDictionary<string, double> Pulls { get; internal set; } = new Dictionary<string, double>();

        public double SatisfactionBase { get; internal set; }

        public double SatisfactionOutput { get; internal set; }

        public double SatisfactionCrowding { get; internal set; }

        public double SatisfactionDamage { get; internal set; }

        public double InequalityWeight { get; internal set; }

        public double SeparatismRate { get; internal set; }

        public double SeparatismDecay { get; internal set; }

        public double SeparatismThreshold { get; internal set; }

        public double SeparatismTrigger { get; internal set; }

        public double SeparatismRelease { get; internal set; }

        public double SeparatismStability { get; internal set; }

        public double SeparatismAnnexedRateScale { get; internal set; } = 1.0;

        public double SeparatismAnnexedThreshold { get; internal set; } = -1.0;

        public double SeparatismAnnexedDecayScale { get; internal set; } = 1.0;

        public int OverstretchFreeProvinces { get; internal set; }

        public double OverstretchPerProvince { get; internal set; }

        public double OverstretchMaxPenalty { get; internal set; }

        public string CampusFocus { get; internal set; } = string.Empty;

        public string CampusStock { get; internal set; } = string.Empty;

        public double CampusRate { get; internal set; }

        public string TourismFocus { get; internal set; } = string.Empty;

        public string TourismStock { get; internal set; } = string.Empty;

        public string ReputationStock { get; internal set; } = string.Empty;

        public double TourismRate { get; internal set; }

        public double ReputationRate { get; internal set; }

        public double TourismWarDrop { get; internal set; }

        public string GarrisonStock { get; internal set; } = string.Empty;

        public double GarrisonRate { get; internal set; }

        public double ChronicleShare { get; internal set; }

        public Policies IntegrationPolicies { get; internal set; } = new Dictionary<string, IntegrationPolicyRule>();

        public IReadOnlyList<string> IntegrationPolicyOrder { get; internal set; } = Array.Empty<string>();

        public ProvinceProfileRules Profile { get; internal set; } = ProvinceProfileRules.Inactive;

        public SecessionRules? Secession { get; internal set; }

        public IntegrationPolicyRule IntegrationPolicy(string policyId) =>
            IntegrationPolicies.TryGetValue(policyId, out IntegrationPolicyRule? rule)
                ? rule
                : IntegrationPolicyRule.Default;
    }
}
