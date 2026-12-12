using System.Collections.Generic;
using System.Globalization;
using GS.Sim;

namespace GS.Console
{
    internal sealed class AiKronik
    {
        private readonly IReadOnlyList<string> _tiers;
        private readonly HashSet<int> _reachedTiers = new HashSet<int>();
        private readonly HashSet<string> _ubiCountries = new HashSet<string>();

        public AiKronik(IReadOnlyList<string> tiers)
        {
            _tiers = tiers;
        }

        public IEnumerable<string> Notable(int year, IReadOnlyList<CountrySnapshot> countries)
        {
            string yearText = year.ToString(CultureInfo.InvariantCulture);
            foreach (CountrySnapshot country in countries)
            {
                if (MilestoneLine(yearText, country) is string milestone)
                {
                    yield return milestone;
                }

                if (UbiLine(yearText, country) is string ubi)
                {
                    yield return ubi;
                }
            }
        }

        private string? MilestoneLine(string yearText, CountrySnapshot country)
        {
            int level = country.AiState.AiLevel;
            if (level < 2 || !_reachedTiers.Add(level))
            {
                return null;
            }

            string name = level <= _tiers.Count ? _tiers[level - 1] : "level_" + level;
            string levelText = level.ToString(CultureInfo.InvariantCulture);
            return yearText
                + " tonggak AI: "
                + country.CountryId
                + " pertama mencapai "
                + name
                + " (level "
                + levelText
                + ")";
        }

        private string? UbiLine(string yearText, CountrySnapshot country)
        {
            string level = country.AiState.UbiLevel;
            if (string.IsNullOrEmpty(level) || level == "tidak" || !_ubiCountries.Add(country.CountryId))
            {
                return null;
            }

            return yearText + " jaminan pendapatan (UBI): " + country.CountryId + " mengadopsi tingkat '" + level + "'";
        }
    }
}
