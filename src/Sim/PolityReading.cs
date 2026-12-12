using GS.Economy;
using GS.Society;

namespace GS.Sim
{
    public sealed class PolityReading
    {
        public PolityReading(SocietyReading people, FinanceReading money, ActorReading actors, MigrationReading flow)
        {
            Society = people;
            Finance = money;
            Actors = actors;
            Migration = flow;
        }

        public SocietyReading Society { get; }

        public FinanceReading Finance { get; }

        public ActorReading Actors { get; }

        public MigrationReading Migration { get; }
    }
}
