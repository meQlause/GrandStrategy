using System.Collections.Generic;
using System.Text;
using GS.Sim;

namespace GS.Unity.Map
{
    internal static class CaptureTiers
    {
        public static string Describe(YearSnapshotEventArgs year)
        {
            var text = new StringBuilder();
            foreach (CountrySnapshot country in year.Countries)
            {
                text.Append("CAPTURE_TIERS ").Append(country.CountryId);
                foreach (KeyValuePair<string, int> tier in country.TechTiers)
                {
                    text.Append(' ').Append(tier.Key).Append('=').Append(tier.Value);
                }

                text.Append(" infrastruktur=").Append(country.Stocks.GetValueOrDefault("infrastruktur"));
                text.AppendLine();
            }

            return text.ToString();
        }
    }
}
