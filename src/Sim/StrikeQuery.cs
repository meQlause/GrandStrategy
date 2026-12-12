namespace GS.Sim
{
    internal readonly struct StrikeQuery
    {
        public StrikeQuery(string attackerId, string defenderId, double reach, double reachScale)
        {
            AttackerId = attackerId;
            DefenderId = defenderId;
            Reach = reach;
            ReachScale = reachScale;
        }

        public string AttackerId { get; }

        public string DefenderId { get; }

        public double Reach { get; }

        public double ReachScale { get; }
    }
}
