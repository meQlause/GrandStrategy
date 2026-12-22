using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Economy;
using Kinds = GS.Economy.OutputBreakdownKinds;
using Names = System.Collections.Generic.Dictionary<string, string>;
using Parts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Sim
{
    internal static class OutputCause
    {
        private const string SectorLabel = "sektor ";
        private const string ModifierLabel = "pengubah kapasitas";
        private const string ModifierDetail = "teknologi, sifat pemimpin, kebijakan";
        private const string ShortageLabel = "kekurangan ";
        private const string ShortageDetail = "produksi tertahan";
        private const string QualityLabel = "mutu sipil";
        private const string QualityDetail = "pengali mutu";
        private const string SectorDetail = "nilai tambah dasar";

        public static CauseReport Build(ModelSet models, Country country)
        {
            FinanceReading fin = models.Finance.ReadNow(country.CountryId);
            var sectorOf = models.Content.Recipes.ToDictionary(item => item.RecipeId, item => item.Sector);
            var factors = new List<CauseFactor>();
            factors.AddRange(Sectors(fin.OutputParts, sectorOf));
            factors.AddRange(Single(fin.OutputParts, Kinds.Modifier, ModifierLabel, ModifierDetail));
            factors.AddRange(Shortages(fin.OutputParts));
            factors.AddRange(Single(fin.OutputParts, Kinds.Quality, QualityLabel, QualityDetail));
            return new CauseReport(country.CountryId, "output", fin.Output, factors);
        }

        private static IEnumerable<CauseFactor> Sectors(Parts parts, Names sectorOf)
        {
            return Pick(parts, Kinds.Base)
                .GroupBy(item => sectorOf.GetValueOrDefault(item.Key, item.Key))
                .Select(group => new CauseFactor(SectorLabel + group.Key, 0.0, group.Sum(i => i.Value), SectorDetail))
                .OrderByDescending(factor => factor.Impact);
        }

        private static IEnumerable<CauseFactor> Shortages(Parts parts)
        {
            return Pick(parts, Kinds.Shortage)
                .Select(item => new CauseFactor(ShortageLabel + item.Key, 0.0, item.Value, ShortageDetail))
                .OrderBy(factor => factor.Impact);
        }

        private static IEnumerable<CauseFactor> Single(Parts parts, string kind, string label, string detail)
        {
            double total = Pick(parts, kind).Sum(item => item.Value);
            return total == 0.0
                ? Enumerable.Empty<CauseFactor>()
                : new[] { new CauseFactor(label, 0.0, total, detail) };
        }

        private static IEnumerable<KeyValuePair<string, double>> Pick(Parts parts, string kind)
        {
            string prefix = Kinds.Prefix(kind);
            return parts
                .Where(item => item.Key.StartsWith(prefix, System.StringComparison.Ordinal))
                .Select(item => new KeyValuePair<string, double>(item.Key.Substring(prefix.Length), item.Value));
        }
    }
}
