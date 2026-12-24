namespace GS.Sim
{
    public sealed class CountryWar
    {
        internal CountryWar(string opponentId, double strength, double supply)
        {
            OpponentId = opponentId;
            Strength = strength;
            Supply = supply;
        }

        public string OpponentId { get; }

        public bool AtWar => OpponentId.Length > 0;

        public double Strength { get; }

        public double Supply { get; }

        public string OccupierId { get; internal set; } = string.Empty;

        public int Held { get; internal set; }

        public double Territory { get; internal set; }

        public double Blockade { get; internal set; }
    }
}
