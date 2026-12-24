using System;
using GS.Data;

namespace GS.Sim
{
    internal static class CityStage
    {
        public static double Target(double knowledge, int bonusTier, double level, CityStageRules rules)
        {
            double bonus = bonusTier >= rules.BonusTier ? rules.BonusStage : 0.0;
            double learned = (Learned(knowledge, rules) + bonus) * Rise(rules.LevelLow, rules.LevelHigh, level);
            return Math.Max(learned, Built(level, rules));
        }

        public static double Near(double current, double target, CityStageRules rules)
        {
            return current + Math.Min(rules.PaceUp, Math.Max(-rules.PaceDown, target - current));
        }

        private static double Built(double level, CityStageRules rules) =>
            (rules.BuiltGain * Rise(rules.BuiltLow, rules.BuiltHigh, level)) + rules.BuiltBase;

        private static double Learned(double knowledge, CityStageRules rules)
        {
            double value = Math.Max(0.0, knowledge);
            for (int index = 1; index < rules.Knots.Count; index++)
            {
                (double Knowledge, double Stage) high = rules.Knots[index];
                if (value <= high.Knowledge)
                {
                    (double Knowledge, double Stage) low = rules.Knots[index - 1];
                    double start = Scale(low.Knowledge, rules);
                    double part = (Scale(value, rules) - start) / (Scale(high.Knowledge, rules) - start);
                    return low.Stage + ((high.Stage - low.Stage) * Math.Max(0.0, part));
                }
            }

            return rules.Knots[rules.Knots.Count - 1].Stage;
        }

        private static double Scale(double knowledge, CityStageRules rules) =>
            Math.Log(knowledge + rules.KnowledgeOffset);

        private static double Rise(double low, double high, double value)
        {
            double part = Math.Min(1.0, Math.Max(0.0, (value - low) / (high - low)));
            return part * part * (3.0 - (2.0 * part));
        }
    }
}
