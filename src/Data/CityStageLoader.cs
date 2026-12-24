using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace GS.Data
{
    internal static class CityStageLoader
    {
        private const string Owner = "city stage";

        public static CityStageRules Load(JToken stage)
        {
            var rules = new CityStageRules
            {
                Knots = Knots(stage),
                KnowledgeOffset = ContentCheck.Positive(stage, "knowledgeOffset", Owner),
                BonusBranch = ContentCheck.Text(stage, "bonusBranch", Owner),
                BonusTier = ContentCheck.Count(stage, "bonusTier", Owner),
                BonusStage = ContentCheck.Fraction(stage, "bonusStage", Owner),
                LevelLow = ContentCheck.Fraction(stage, "levelLow", Owner),
                LevelHigh = ContentCheck.Fraction(stage, "levelHigh", Owner),
                BuiltLow = ContentCheck.Fraction(stage, "builtLow", Owner),
                BuiltHigh = ContentCheck.Fraction(stage, "builtHigh", Owner),
                BuiltGain = ContentCheck.Positive(stage, "builtGain", Owner),
                BuiltBase = ContentCheck.Fraction(stage, "builtBase", Owner),
                PaceUp = ContentCheck.Fraction(stage, "paceUp", Owner),
                PaceDown = ContentCheck.Fraction(stage, "paceDown", Owner),
            };
            return rules.LevelHigh > rules.LevelLow && rules.BuiltHigh > rules.BuiltLow
                ? rules
                : throw new InvalidDataException("city stage needs each high value above its low value");
        }

        private static List<(double Knowledge, double Stage)> Knots(JToken stage)
        {
            List<(double Knowledge, double Stage)> knots = ContentCheck
                .Items(stage, "knots")
                .Select(item => (item.Value<double>("knowledge"), item.Value<double>("stage")))
                .ToList();
            bool isRising = knots.Count > 1;
            for (int index = 1; index < knots.Count; index++)
            {
                isRising &= knots[index].Knowledge > knots[index - 1].Knowledge;
                isRising &= knots[index].Stage > knots[index - 1].Stage;
            }

            return isRising ? knots : throw new InvalidDataException("city stage needs rising knots");
        }
    }
}
