namespace GS.Core
{
    public sealed class PoliticsSetup
    {
        public PoliticsSetup(SocietySetup society, ActorRules actors, WarRules war)
        {
            Society = society;
            Actors = actors;
            War = war;
        }

        public SocietySetup Society { get; }

        public ActorRules Actors { get; }

        public WarRules War { get; }
    }
}
