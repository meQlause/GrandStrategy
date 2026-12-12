using System.Collections.Generic;
using System.Globalization;
using GS.Sim;

namespace GS.Console
{
    internal static class RankingColumns
    {
        public const string Header = "peringkat,skor_kekuatan,status_kekuatan";

        public static IEnumerable<string> Cells(PowerRanking ranking)
        {
            yield return ranking.Rank.ToString(CultureInfo.InvariantCulture);
            yield return ranking.Score.ToString("F4", CultureInfo.InvariantCulture);
            yield return ranking.Tier;
        }
    }
}
