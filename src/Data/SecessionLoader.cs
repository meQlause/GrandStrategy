using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json.Linq;
using IdSet = System.Collections.Generic.ISet<string>;

namespace GS.Data
{
    internal static class SecessionLoader
    {
        private const string Owner = "secession";

        public static SecessionRules? Load(JToken? section, IdSet stocks)
        {
            if (section == null)
            {
                return null;
            }

            double relation = ContentCheck.Number(section, "relationPenalty", Owner);
            if (relation < -1.0 || relation > 0.0)
            {
                throw new InvalidDataException(Owner + " relationPenalty must be in [-1, 0]");
            }

            int minProvinces = ContentCheck.Count(section, "minParentProvinces", Owner);
            if (minProvinces < 2)
            {
                throw new InvalidDataException(Owner + " minParentProvinces must be >= 2");
            }

            return Build(section, stocks, relation, minProvinces);
        }

        private static SecessionRules Build(JToken section, IdSet stocks, double relation, int minProvinces)
        {
            return new SecessionRules
            {
                Threshold = ContentCheck.Fraction(section, "threshold", Owner),
                MaxParentStability = ContentCheck.Fraction(section, "maxParentStability", Owner),
                AnnexedThreshold = ContentCheck.Fraction(section, "annexedThreshold", Owner),
                MaxAnnexedStability = ContentCheck.Fraction(section, "maxAnnexedStability", Owner),
                NeighborThreshold = ContentCheck.Fraction(section, "neighborThreshold", Owner),
                MinParentProvinces = minProvinces,
                RelationPenalty = relation,
                StockShareScale = ContentCheck.Positive(section, "stockShareScale", Owner),
                ResearchInherit = ContentCheck.Fraction(section, "researchInherit", Owner),
                InitialStability = ContentCheck.Fraction(section, "initialStability", Owner),
                CooldownYears = ReadYears(section, "cooldownYears", false),
                AnnexGraceYears = ReadYears(section, "annexGraceYears", true),
                TransferStocks = ReadStocks(section, stocks),
                Prefixes = ReadSyllables(section, "prefixes"),
                Suffixes = ReadSyllables(section, "suffixes"),
            };
        }

        private static int ReadYears(JToken section, string key, bool optional)
        {
            if (optional && section[key] == null)
            {
                return 0;
            }

            int years = (int)ContentCheck.Number(section, key, Owner);
            if (years < 0)
            {
                throw new InvalidDataException(Owner + " " + key + " must be >= 0");
            }

            return years;
        }

        private static List<string> ReadStocks(JToken section, IdSet stocks)
        {
            var list = new List<string>();
            foreach (JToken item in ContentCheck.Items(section, "transferStocks"))
            {
                string id = item.Value<string>() ?? string.Empty;
                ContentCheck.Known(stocks, id, Owner);
                list.Add(id);
            }

            return list;
        }

        private static List<string> ReadSyllables(JToken section, string key)
        {
            var list = new List<string>();
            foreach (JToken item in ContentCheck.Items(section, key))
            {
                string text = item.Value<string>() ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(text))
                {
                    list.Add(text);
                }
            }

            if (list.Count == 0)
            {
                throw new InvalidDataException(Owner + " needs non-empty '" + key + "'");
            }

            return list;
        }
    }
}
