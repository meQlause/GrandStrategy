using System.Collections.Generic;

namespace GS.Sim
{
    internal sealed class MigrationReader
    {
        public IReadOnlyList<MigrationFlow> Flows { get; set; } = new List<MigrationFlow>();

        public MigrationReading Read(string countryId)
        {
            return new MigrationReading(countryId, Flows);
        }
    }
}
