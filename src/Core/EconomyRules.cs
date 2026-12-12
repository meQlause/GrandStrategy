namespace GS.Core
{
    public sealed class EconomyRules
    {
        public EconomyRules(CapacityScaling scaling, FinanceSetup finance, TradeRules trade)
        {
            Scaling = scaling;
            Finance = finance;
            Trade = trade;
        }

        public CapacityScaling Scaling { get; }

        public FinanceSetup Finance { get; }

        public TradeRules Trade { get; }
    }
}
