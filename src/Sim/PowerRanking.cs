using System.Collections.Generic;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Sim
{
    public sealed class PowerRanking
    {
        public PowerRanking(int rank, double score, string tier, Amounts categories)
        {
            Rank = rank;
            Score = score;
            Tier = tier;
            Categories = categories;
        }

        public static PowerRanking Empty { get; } =
            new PowerRanking(0, 0.0, string.Empty, new Dictionary<string, double>());

        public int Rank { get; }

        public double Score { get; }

        public string Tier { get; }

        public Amounts Categories { get; }
    }
}
