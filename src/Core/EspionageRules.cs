using System;
using Operations = System.Collections.Generic.IReadOnlyList<GS.Core.EspionageOperationRule>;
using Targets = System.Collections.Generic.IReadOnlyList<string>;

namespace GS.Core
{
    public sealed class EspionageRules
    {
        public EspionageRules(int cooldownYears, int maxTargetsPerTurn, string aiBranchId, string reputationStockId)
        {
            ActionCooldownYears = cooldownYears;
            MaxTargetsPerTurn = maxTargetsPerTurn;
            AiBranchId = aiBranchId ?? throw new ArgumentNullException(nameof(aiBranchId));
            ReputationStockId = reputationStockId ?? throw new ArgumentNullException(nameof(reputationStockId));
        }

        public static EspionageRules None { get; } = new EspionageRules(0, 0, string.Empty, string.Empty);

        public int ActionCooldownYears { get; }

        public int MaxTargetsPerTurn { get; }

        public string AiBranchId { get; }

        public string ReputationStockId { get; }

        public Operations Operations { get; private set; } = Array.Empty<EspionageOperationRule>();

        public double TechEdgeWeight { get; private set; }

        public double DefenseWeight { get; private set; }

        public double DetectDefenseWeight { get; private set; }

        public double DetectAttackerWeight { get; private set; }

        public double MinSuccessChance { get; private set; }

        public double MaxSuccessChance { get; private set; }

        public double MinDetectChance { get; private set; }

        public double MaxDetectChance { get; private set; }

        public int PropagandaDurationYears { get; private set; } = 2;

        public Targets SabotageTargets { get; private set; } = Array.Empty<string>();

        public bool IsActive => Operations.Count > 0 && MaxTargetsPerTurn > 0;

        public EspionageRules WithOperations(Operations operations)
        {
            Operations checkedOps = operations ?? throw new ArgumentNullException(nameof(operations));
            EspionageRules copy = Clone();
            copy.Operations = checkedOps;
            return copy;
        }

        public EspionageRules WithWeights(double techEdge, double defense, double detectDefense, double detectAttacker)
        {
            EspionageRules copy = Clone();
            copy.TechEdgeWeight = techEdge;
            copy.DefenseWeight = defense;
            copy.DetectDefenseWeight = detectDefense;
            copy.DetectAttackerWeight = detectAttacker;
            return copy;
        }

        public EspionageRules WithClamp(double minSuccess, double maxSuccess, double minDetect, double maxDetect)
        {
            EspionageRules copy = Clone();
            copy.MinSuccessChance = minSuccess;
            copy.MaxSuccessChance = maxSuccess;
            copy.MinDetectChance = minDetect;
            copy.MaxDetectChance = maxDetect;
            return copy;
        }

        public EspionageRules WithTargets(int propagandaDurationYears, Targets sabotageTargets)
        {
            EspionageRules copy = Clone();
            copy.PropagandaDurationYears = propagandaDurationYears;
            copy.SabotageTargets = sabotageTargets ?? throw new ArgumentNullException(nameof(sabotageTargets));
            return copy;
        }

        public EspionageOperationRule? OperationOf(string operationId)
        {
            for (int index = 0; index < Operations.Count; index++)
            {
                if (Operations[index].OperationId == operationId)
                {
                    return Operations[index];
                }
            }

            return null;
        }

        private EspionageRules Clone()
        {
            return new EspionageRules(ActionCooldownYears, MaxTargetsPerTurn, AiBranchId, ReputationStockId)
            {
                Operations = Operations,
                TechEdgeWeight = TechEdgeWeight,
                DefenseWeight = DefenseWeight,
                DetectDefenseWeight = DetectDefenseWeight,
                DetectAttackerWeight = DetectAttackerWeight,
                MinSuccessChance = MinSuccessChance,
                MaxSuccessChance = MaxSuccessChance,
                MinDetectChance = MinDetectChance,
                MaxDetectChance = MaxDetectChance,
                PropagandaDurationYears = PropagandaDurationYears,
                SabotageTargets = SabotageTargets,
            };
        }
    }
}
