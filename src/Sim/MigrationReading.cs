using System.Collections.Generic;
using System.Linq;

namespace GS.Sim
{
    public sealed class MigrationReading
    {
        internal MigrationReading(string countryId, IReadOnlyList<MigrationFlow> all)
        {
            Outgoing = all.Where(flow => flow.Origin == countryId).ToList();
            Incoming = all.Where(flow => flow.Target == countryId).ToList();
        }

        public IReadOnlyList<MigrationFlow> Outgoing { get; }

        public IReadOnlyList<MigrationFlow> Incoming { get; }

        public double Received => Incoming.Sum(flow => flow.People);

        public double Left => Outgoing.Sum(flow => flow.People);

        public double Sent(string targetId)
        {
            return Outgoing.Where(flow => flow.Target == targetId).Sum(flow => flow.People);
        }
    }
}
