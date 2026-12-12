using System;
using System.Collections.Generic;
using Levels = System.Collections.Generic.IReadOnlyList<string>;

namespace GS.Data
{
    public sealed class ProvinceProfileRules
    {
        public static ProvinceProfileRules Inactive { get; } = new ProvinceProfileRules();

        public bool IsActive { get; internal set; }

        public double CoreThreshold { get; internal set; } = 0.9;

        public double InitialAnnexIntegration { get; internal set; } = 0.15;

        public IReadOnlyList<double> LevelThresholds { get; internal set; } = Array.Empty<double>();

        public IReadOnlyList<double> IntegrationThresholds { get; internal set; } = Array.Empty<double>();

        public Levels EducationLevels { get; internal set; } = Array.Empty<string>();

        public Levels IncomeLevels { get; internal set; } = Array.Empty<string>();

        public Levels HealthLevels { get; internal set; } = Array.Empty<string>();

        public Levels UrbanizationLevels { get; internal set; } = Array.Empty<string>();

        public Levels YouthLevels { get; internal set; } = Array.Empty<string>();

        public Levels IntegrationStages { get; internal set; } = Array.Empty<string>();

        public IReadOnlyDictionary<string, double> ClassWeights { get; internal set; } =
            new Dictionary<string, double>();

        public IReadOnlyList<ProvinceClassBand> Classes { get; internal set; } = Array.Empty<ProvinceClassBand>();

        public ProfileHealthRules Health { get; internal set; } = new ProfileHealthRules();

        public ProfileEducationRules Education { get; internal set; } = new ProfileEducationRules();

        public ProfileIncomeRules Income { get; internal set; } = new ProfileIncomeRules();

        public ProfileUrbanRules Urbanization { get; internal set; } = new ProfileUrbanRules();

        public ProfileYouthRules Youth { get; internal set; } = new ProfileYouthRules();

        public ProfileRecruitRules Recruit { get; internal set; } = new ProfileRecruitRules();

        public string LevelName(double value, Levels names)
        {
            Levels list = names ?? throw new ArgumentNullException(nameof(names));
            return PickName(value, LevelThresholds, list);
        }

        public string StageName(double value) => PickName(value, IntegrationThresholds, IntegrationStages);

        public string ClassName(double composite)
        {
            string chosen = Classes.Count > 0 ? Classes[0].ClassId : string.Empty;
            for (int index = 0; index < Classes.Count; index++)
            {
                if (composite >= Classes[index].Min)
                {
                    chosen = Classes[index].ClassId;
                }
            }

            return chosen;
        }

        private static string PickName(double value, IReadOnlyList<double> thresholds, Levels names)
        {
            if (names.Count == 0 || thresholds.Count == 0)
            {
                return string.Empty;
            }

            string chosen = names[0];
            int count = Math.Min(names.Count, thresholds.Count);
            for (int index = 0; index < count; index++)
            {
                if (value >= thresholds[index])
                {
                    chosen = names[index];
                }
            }

            return chosen;
        }
    }
}
