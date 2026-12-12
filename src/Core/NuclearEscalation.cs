using Strike = GS.Core.NuclearStrikeRule;
using Threat = GS.Core.NuclearThreatRule;

namespace GS.Core
{
    public sealed class NuclearEscalation
    {
        public NuclearEscalation(string reputationStockId, Threat threat, Strike tactical, Strike strategic)
        {
            ReputationStockId = reputationStockId;
            Threat = threat;
            Tactical = tactical;
            Strategic = strategic;
        }

        public static NuclearEscalation None { get; } =
            new NuclearEscalation(string.Empty, Threat.None, Strike.None, Strike.None);

        public string ReputationStockId { get; }

        public Threat Threat { get; }

        public Strike Tactical { get; }

        public Strike Strategic { get; }
    }
}
