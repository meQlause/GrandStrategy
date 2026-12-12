using System;

namespace GS.Core
{
    public sealed class OrganizationTypeRule
    {
        public OrganizationTypeRule(string typeId, int minMembers, int maxMembers, double minRelation)
        {
            TypeId = typeId ?? throw new ArgumentNullException(nameof(typeId));
            MinMembers = minMembers;
            MaxMembers = maxMembers;
            MinRelation = minRelation;
        }

        public string TypeId { get; }

        public int MinMembers { get; }

        public int MaxMembers { get; }

        public double MinRelation { get; }

        public double CreateCost { get; private set; }

        public double JoinCost { get; private set; }

        public double LeaveCost { get; private set; }

        public bool SharedDefense { get; private set; }

        public double TradeLinkDiscount { get; private set; }

        public double TradeTariffDiscount { get; private set; }

        public double ResearchBonus { get; private set; }

        public double DuesShare { get; private set; }

        public double ResearchMultiplier { get; private set; } = 1.0;

        public double DefenseMultiplier { get; private set; } = 1.0;

        public double StabilityAddend { get; private set; }

        public double SovereigntyCapitalPenalty { get; private set; }

        public OrganizationTypeRule WithCosts(double createCost, double joinCost, double leaveCost)
        {
            OrganizationTypeRule copy = Clone();
            copy.CreateCost = createCost;
            copy.JoinCost = joinCost;
            copy.LeaveCost = leaveCost;
            return copy;
        }

        public OrganizationTypeRule WithEffects(bool sharedDefense, double link, double tariff, double research)
        {
            OrganizationTypeRule copy = Clone();
            copy.SharedDefense = sharedDefense;
            copy.TradeLinkDiscount = link;
            copy.TradeTariffDiscount = tariff;
            copy.ResearchBonus = research;
            copy.ResearchMultiplier = 1.0 + research;
            return copy;
        }

        public OrganizationTypeRule WithMembership(double dues, double research, double defense, double stability)
        {
            OrganizationTypeRule copy = Clone();
            copy.DuesShare = dues;
            copy.ResearchMultiplier = research;
            copy.DefenseMultiplier = defense;
            copy.StabilityAddend = stability;
            return copy;
        }

        public OrganizationTypeRule WithSovereignty(double capitalPenalty)
        {
            OrganizationTypeRule copy = Clone();
            copy.SovereigntyCapitalPenalty = capitalPenalty;
            return copy;
        }

        private OrganizationTypeRule Clone()
        {
            return new OrganizationTypeRule(TypeId, MinMembers, MaxMembers, MinRelation)
            {
                CreateCost = CreateCost,
                JoinCost = JoinCost,
                LeaveCost = LeaveCost,
                SharedDefense = SharedDefense,
                TradeLinkDiscount = TradeLinkDiscount,
                TradeTariffDiscount = TradeTariffDiscount,
                ResearchBonus = ResearchBonus,
                DuesShare = DuesShare,
                ResearchMultiplier = ResearchMultiplier,
                DefenseMultiplier = DefenseMultiplier,
                StabilityAddend = StabilityAddend,
                SovereigntyCapitalPenalty = SovereigntyCapitalPenalty,
            };
        }
    }
}
