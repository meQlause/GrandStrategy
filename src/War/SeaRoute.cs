using Ids = System.Collections.Generic.IReadOnlyList<string>;

namespace GS.War
{
    public sealed class SeaRoute
    {
        public SeaRoute(string zoneId, Ids originPorts, Ids targetPorts)
        {
            ZoneId = zoneId;
            OriginPorts = originPorts;
            TargetPorts = targetPorts;
        }

        public string ZoneId { get; }

        public Ids OriginPorts { get; }

        public Ids TargetPorts { get; }
    }
}
