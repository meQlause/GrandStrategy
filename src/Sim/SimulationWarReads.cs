using System.Collections.Generic;
using GS.Core;

namespace GS.Sim
{
    public sealed partial class Simulation
    {
        internal IReadOnlyList<Front> Fronts => _models.War.Book.Fronts;

        public IReadOnlyList<FrontReading> ReadFronts() => FrontReader.Read(_models.War);

        public IReadOnlyList<GroundReading> ReadMovedGround() => FrontReader.Moved(_models.War);
    }
}
