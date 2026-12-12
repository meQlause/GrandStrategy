using Delivery = GS.Core.NuclearDelivery;
using Escalation = GS.Core.NuclearEscalation;
using Retaliation = GS.Core.SecondStrikeRules;
using WinterRules = GS.Core.NuclearWinterRules;

namespace GS.Core
{
    public sealed class NuclearRules
    {
        public NuclearRules(Delivery delivery, Escalation escalation, Retaliation secondStrike, WinterRules winter)
        {
            Delivery = delivery;
            Escalation = escalation;
            SecondStrike = secondStrike;
            Winter = winter;
        }

        public static NuclearRules None { get; } = Empty();

        public Delivery Delivery { get; }

        public Escalation Escalation { get; }

        public Retaliation SecondStrike { get; }

        public WinterRules Winter { get; }

        public bool IsActive => !string.IsNullOrEmpty(Delivery.StockId);

        private static NuclearRules Empty()
        {
            return new NuclearRules(Delivery.None, Escalation.None, Retaliation.None, WinterRules.None);
        }
    }
}
