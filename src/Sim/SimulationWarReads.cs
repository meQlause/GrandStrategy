using System.Collections.Generic;

namespace GS.Sim
{
    public sealed partial class Simulation
    {
        public IReadOnlyList<FrontReading> ReadFronts() => FrontReader.Read(_models.War);

        public IReadOnlyList<GroundReading> ReadMovedGround() => FrontReader.Moved(_models.War.Map);
    }
}
