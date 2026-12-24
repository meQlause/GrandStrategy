using System.Collections.Generic;
using GS.Core;

namespace GS.Sim
{
    internal sealed class MigrationReader : Forkable
    {
        public IReadOnlyList<MigrationFlow> Flows { get; set; } = new List<MigrationFlow>();

        public MigrationReading Read(string countryId)
        {
            return new MigrationReading(countryId, Flows);
        }
    }
}
