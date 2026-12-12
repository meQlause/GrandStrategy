using System;

namespace GS.Core
{
    public sealed class EspionageOperationRule
    {
        public EspionageOperationRule(string operationId, double capitalCost, double moneyCost, double baseSuccess)
        {
            OperationId = operationId ?? throw new ArgumentNullException(nameof(operationId));
            CapitalCost = capitalCost;
            MoneyCost = moneyCost;
            BaseSuccess = baseSuccess;
        }

        public string OperationId { get; }

        public double CapitalCost { get; }

        public double MoneyCost { get; }

        public double BaseSuccess { get; }

        public double BaseDetect { get; private set; }

        public double RelationPenalty { get; private set; }

        public double ReputationPenalty { get; private set; }

        public double EffectMagnitude { get; private set; }

        public EspionageOperationRule WithEffects(double detect, double relation, double reputation, double effect)
        {
            return new EspionageOperationRule(OperationId, CapitalCost, MoneyCost, BaseSuccess)
            {
                BaseDetect = detect,
                RelationPenalty = relation,
                ReputationPenalty = reputation,
                EffectMagnitude = effect,
            };
        }
    }
}
