using System;
using System.Collections.Generic;

namespace GS.Core
{
    public sealed class CivilQualityRules
    {
        public CivilQualityRules(string targetRecipe, string schoolingStock, string capitalStock, double valueBonus)
        {
            TargetRecipe = targetRecipe;
            SchoolingStock = schoolingStock;
            CapitalStock = capitalStock;
            ValueBonus = valueBonus;
        }

        public static CivilQualityRules None { get; } =
            new CivilQualityRules(string.Empty, string.Empty, string.Empty, 0.0);

        public string TargetRecipe { get; }

        public string SchoolingStock { get; }

        public string CapitalStock { get; }

        public double ValueBonus { get; }

        public double SchoolingHalf { get; private set; } = 1.0;

        public double CapitalHalf { get; private set; } = 0.2;

        public double LivingBonus { get; private set; }

        public IReadOnlyList<double> StandardLevels { get; private set; } = Array.Empty<double>();

        public IReadOnlyList<double> VolumeFactors { get; private set; } = Array.Empty<double>();

        public bool IsActive => !string.IsNullOrEmpty(TargetRecipe) && StandardLevels.Count > 0;

        public CivilQualityRules WithCurves(double schoolingHalf, double capitalHalf, double livingBonus)
        {
            return new CivilQualityRules(TargetRecipe, SchoolingStock, CapitalStock, ValueBonus)
            {
                SchoolingHalf = schoolingHalf,
                CapitalHalf = capitalHalf,
                LivingBonus = livingBonus,
                StandardLevels = StandardLevels,
                VolumeFactors = VolumeFactors,
            };
        }

        public CivilQualityRules WithTiers(IReadOnlyList<double> standards, IReadOnlyList<double> volumes)
        {
            return new CivilQualityRules(TargetRecipe, SchoolingStock, CapitalStock, ValueBonus)
            {
                SchoolingHalf = SchoolingHalf,
                CapitalHalf = CapitalHalf,
                LivingBonus = LivingBonus,
                StandardLevels = standards,
                VolumeFactors = volumes,
            };
        }

        public double StandardAt(int step)
        {
            if (StandardLevels.Count == 0)
            {
                return 0.5;
            }

            int clamped = Math.Max(0, Math.Min(StandardLevels.Count - 1, step));
            return StandardLevels[clamped];
        }

        public double VolumeAt(int step)
        {
            if (VolumeFactors.Count == 0)
            {
                return 1.0;
            }

            int clamped = Math.Max(0, Math.Min(VolumeFactors.Count - 1, step));
            return VolumeFactors[clamped];
        }
    }
}
