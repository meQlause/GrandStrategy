using System;
using Operation = GS.Core.EspionageOperationRule;
using Profile = GS.Core.EspionageProfile;
using Rules = GS.Core.EspionageRules;

namespace GS.Core
{
    public static class EspionageMath
    {
        public static EspionageOutcome Estimate(Rules rules, Operation operation, Profile attacker, Profile defender)
        {
            Rules checkedRules = rules ?? throw new ArgumentNullException(nameof(rules));
            Operation checkedOp = operation ?? throw new ArgumentNullException(nameof(operation));
            Profile checkedAttacker = attacker ?? throw new ArgumentNullException(nameof(attacker));
            Profile checkedDefender = defender ?? throw new ArgumentNullException(nameof(defender));
            double attackScore = Math.Max(0.0, checkedAttacker.ResearchScore) + Math.Max(0.0, checkedAttacker.AiLevel);
            double defenseScore = Math.Max(0.0, checkedDefender.AiLevel) + Math.Max(0.0, checkedDefender.Bureaucracy);
            double rawSuccess =
                checkedOp.BaseSuccess
                + (attackScore * checkedRules.TechEdgeWeight)
                - (defenseScore * checkedRules.DefenseWeight);
            double rawDetect =
                checkedOp.BaseDetect
                + (defenseScore * checkedRules.DetectDefenseWeight)
                - (attackScore * checkedRules.DetectAttackerWeight);
            double success = Math.Clamp(rawSuccess, checkedRules.MinSuccessChance, checkedRules.MaxSuccessChance);
            double detect = Math.Clamp(rawDetect, checkedRules.MinDetectChance, checkedRules.MaxDetectChance);
            return new EspionageOutcome(success, detect);
        }

        public static EspionageOutcome Resolve(EspionageOutcome estimate, double successRoll, double detectRoll)
        {
            EspionageOutcome chances = estimate ?? throw new ArgumentNullException(nameof(estimate));
            CheckRoll(successRoll, nameof(successRoll));
            CheckRoll(detectRoll, nameof(detectRoll));
            bool succeeded = successRoll < chances.SuccessChance;
            bool detected = detectRoll < chances.DetectChance;
            return new EspionageOutcome(chances.SuccessChance, chances.DetectChance, succeeded, detected);
        }

        private static void CheckRoll(double roll, string name)
        {
            if (roll < 0.0 || roll >= 1.0)
            {
                throw new ArgumentOutOfRangeException(name, "roll must be in [0, 1)");
            }
        }
    }
}
