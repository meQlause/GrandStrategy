using System;
using GS.Core;

namespace GS.War
{
    public static class BattleRule
    {
        public static BattleResult Resolve(Clash clash, BattleRules rules, double weeks)
        {
            Clash fight = clash ?? throw new ArgumentNullException(nameof(clash));
            BattleRules battle = rules ?? throw new ArgumentNullException(nameof(rules));
            double pressureA = fight.StrengthA / (1.0 + fight.DefenceB);
            double pressureB = fight.StrengthB / (1.0 + fight.DefenceA);
            double total = pressureA + pressureB;
            double lean = total > 0.0 ? (pressureA - pressureB) / total : 0.0;
            double lossA = battle.KillRate * weeks * fight.StrengthB / (1.0 + fight.DefenceA);
            double lossB = battle.KillRate * weeks * fight.StrengthA / (1.0 + fight.DefenceB);
            return new BattleResult(battle.PressureRate * weeks * lean, lossA, lossB);
        }
    }
}
