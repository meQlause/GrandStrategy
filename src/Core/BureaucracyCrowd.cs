using System.Collections.Generic;
using Targets = System.Collections.Generic.IReadOnlyList<string>;

namespace GS.Core
{
    public sealed class BureaucracyCrowd
    {
        private static readonly Targets EmptyTargets = new List<string>();

        public BureaucracyCrowd(double research, double economy, double minFactor, Targets targets)
        {
            ResearchCrowdOut = research;
            EconomyCrowdOut = economy;
            MinResearchFactor = minFactor;
            EconomyTargets = targets;
        }

        public static BureaucracyCrowd None { get; } = new BureaucracyCrowd(0.0, 0.0, 1.0, EmptyTargets);

        public double ResearchCrowdOut { get; }

        public double EconomyCrowdOut { get; }

        public double MinResearchFactor { get; }

        public Targets EconomyTargets { get; }
    }
}
