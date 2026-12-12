using GS.Core;
using Steps = System.Collections.Generic.IReadOnlyDictionary<string, int>;

namespace GS.Actors
{
    public sealed class PolicyEdit
    {
        public PolicyEdit(Steps changes, DebtRelief? relief, WarMove? war = null, ChoiceGrant? grant = null)
        {
            Changes = changes;
            Relief = relief;
            War = war;
            Grant = grant;
        }

        public Steps Changes { get; }

        public DebtRelief? Relief { get; }

        public WarMove? War { get; }

        public ChoiceGrant? Grant { get; }

        public IntegrationMove? Integration { get; private set; }

        public DiplomacyMove? Diplomacy { get; private set; }

        public PolicyEdit WithIntegration(IntegrationMove move)
        {
            return new PolicyEdit(Changes, Relief, War, Grant) { Integration = move, Diplomacy = Diplomacy };
        }

        public PolicyEdit WithDiplomacy(DiplomacyMove move)
        {
            return new PolicyEdit(Changes, Relief, War, Grant) { Integration = Integration, Diplomacy = move };
        }
    }
}
