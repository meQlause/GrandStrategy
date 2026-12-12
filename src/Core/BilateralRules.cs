namespace GS.Core
{
    public sealed class BilateralRules
    {
        public BilateralRules(int maxAlliances, int maxTradePacts, int actionCooldownYears, int offerExpiryYears)
        {
            MaxAlliances = maxAlliances;
            MaxTradePacts = maxTradePacts;
            ActionCooldownYears = actionCooldownYears;
            OfferExpiryYears = offerExpiryYears;
        }

        public static BilateralRules None { get; } = new BilateralRules(0, 0, 0, 0);

        public bool IsActive => MaxAlliances > 0 || MaxTradePacts > 0;

        public int MaxAlliances { get; }

        public int MaxTradePacts { get; }

        public int ActionCooldownYears { get; }

        public int OfferExpiryYears { get; }

        public double AllianceMinRelation { get; private set; }

        public double TradePactMinRelation { get; private set; }

        public double ProposeAllianceCost { get; private set; }

        public double BreakAllianceCost { get; private set; }

        public double ProposeTradePactCost { get; private set; }

        public double BreakTradePactCost { get; private set; }

        public double TradePactLinkDiscount { get; private set; }

        public double TradePactTariffDiscount { get; private set; }

        public double TradePactMonthlyRelationDrift { get; private set; }

        public double AllyCombatContribution { get; private set; }

        public double AllyLossShare { get; private set; }

        public double AllyWarRelationGain { get; private set; }

        public double BetrayalRelationPenalty { get; private set; }

        public double BetrayalReputationPenalty { get; private set; }

        public double BreakPactRelationPenalty { get; private set; }

        public BilateralRules WithThresholds(double allianceMinRelation, double tradePactMinRelation)
        {
            BilateralRules copy = Clone();
            copy.AllianceMinRelation = allianceMinRelation;
            copy.TradePactMinRelation = tradePactMinRelation;
            return copy;
        }

        public BilateralRules WithCosts(double proposeAlly, double breakAlly, double proposeTrade, double breakTrade)
        {
            BilateralRules copy = Clone();
            copy.ProposeAllianceCost = proposeAlly;
            copy.BreakAllianceCost = breakAlly;
            copy.ProposeTradePactCost = proposeTrade;
            copy.BreakTradePactCost = breakTrade;
            return copy;
        }

        public BilateralRules WithTradeEffects(double linkDiscount, double tariffDiscount, double monthlyDrift)
        {
            BilateralRules copy = Clone();
            copy.TradePactLinkDiscount = linkDiscount;
            copy.TradePactTariffDiscount = tariffDiscount;
            copy.TradePactMonthlyRelationDrift = monthlyDrift;
            return copy;
        }

        public BilateralRules WithWarEffects(double allyCombat, double allyLoss, double allyRelationGain)
        {
            BilateralRules copy = Clone();
            copy.AllyCombatContribution = allyCombat;
            copy.AllyLossShare = allyLoss;
            copy.AllyWarRelationGain = allyRelationGain;
            return copy;
        }

        public BilateralRules WithBetrayal(double relationPenalty, double reputationPenalty, double breakPenalty)
        {
            BilateralRules copy = Clone();
            copy.BetrayalRelationPenalty = relationPenalty;
            copy.BetrayalReputationPenalty = reputationPenalty;
            copy.BreakPactRelationPenalty = breakPenalty;
            return copy;
        }

        private BilateralRules Clone()
        {
            return new BilateralRules(MaxAlliances, MaxTradePacts, ActionCooldownYears, OfferExpiryYears)
            {
                AllianceMinRelation = AllianceMinRelation,
                TradePactMinRelation = TradePactMinRelation,
                ProposeAllianceCost = ProposeAllianceCost,
                BreakAllianceCost = BreakAllianceCost,
                ProposeTradePactCost = ProposeTradePactCost,
                BreakTradePactCost = BreakTradePactCost,
                TradePactLinkDiscount = TradePactLinkDiscount,
                TradePactTariffDiscount = TradePactTariffDiscount,
                TradePactMonthlyRelationDrift = TradePactMonthlyRelationDrift,
                AllyCombatContribution = AllyCombatContribution,
                AllyLossShare = AllyLossShare,
                AllyWarRelationGain = AllyWarRelationGain,
                BetrayalRelationPenalty = BetrayalRelationPenalty,
                BetrayalReputationPenalty = BetrayalReputationPenalty,
                BreakPactRelationPenalty = BreakPactRelationPenalty,
            };
        }
    }
}
