using GS.Data;

namespace GS.Sim
{
    internal static class StageRule
    {
        public static CollapseStage Next(CollapseStage now, double arrears, bool canBreak, CollapseRules rules)
        {
            if (canBreak && Reaches(now >= CollapseStage.Breaking, arrears, rules.Breaking, rules.Release))
            {
                return CollapseStage.Breaking;
            }

            if (Reaches(now >= CollapseStage.RestlessRegions, arrears, rules.RestlessRegions, rules.Release))
            {
                return CollapseStage.RestlessRegions;
            }

            return Reaches(now >= CollapseStage.UnpaidArmy, arrears, rules.UnpaidArmy, rules.Release)
                ? CollapseStage.UnpaidArmy
                : CollapseStage.Calm;
        }

        private static bool Reaches(bool isPast, double arrears, double limit, double release) =>
            arrears >= (isPast ? limit - release : limit);
    }
}
