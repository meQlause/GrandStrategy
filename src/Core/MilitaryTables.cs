using System;
using Ids = System.Collections.Generic.IReadOnlyList<string>;
using Mobilizations = System.Collections.Generic.IReadOnlyList<GS.Core.MobilizationLevel>;
using Qualities = System.Collections.Generic.IReadOnlyList<GS.Core.QualityLevel>;

namespace GS.Core
{
    public sealed class MilitaryTables
    {
        public MilitaryTables(Qualities quality, Mobilizations mobilization, double recruitRate, Ids recipes)
        {
            Quality = quality;
            Mobilization = mobilization;
            RecruitRate = recruitRate;
            Recipes = recipes;
        }

        public Qualities Quality { get; }

        public Mobilizations Mobilization { get; }

        public double RecruitRate { get; }

        public Ids Recipes { get; }

        public QualityLevel QualityAt(int step)
        {
            return Quality[Math.Min(Math.Max(0, step), Quality.Count - 1)];
        }

        public MobilizationLevel MobilizationAt(int step)
        {
            return Mobilization[Math.Min(Math.Max(0, step), Mobilization.Count - 1)];
        }
    }
}
