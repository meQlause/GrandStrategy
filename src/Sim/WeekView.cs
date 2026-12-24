using System.Collections.Generic;

namespace GS.Sim
{
    public sealed class WeekView
    {
        internal WeekView(Simulation world)
        {
            Week = world.CurrentWeek;
            Fronts = world.ReadFronts();
            MovedGround = world.ReadMovedGround();
        }

        public long Week { get; }

        public IReadOnlyList<FrontReading> Fronts { get; }

        public IReadOnlyList<GroundReading> MovedGround { get; }
    }
}
