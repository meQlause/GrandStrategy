using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Countries = System.Collections.Generic.IReadOnlyList<GS.Core.Country>;
using Entries = System.Collections.Generic.IReadOnlyList<(string CountryId, GS.Sim.PowerRanking Ranking)>;
using Normalized = System.Collections.Generic.Dictionary<string, System.Collections.Generic.Dictionary<string, double>>;
using RankList = System.Collections.Generic.List<(string CountryId, GS.Sim.PowerRanking Ranking)>;
using RawScores = System.Collections.Generic.Dictionary<string, double>;

namespace GS.Sim
{
    internal static class PowerRanker
    {
        public static Entries Evaluate(RankingRules rules, Countries live, Readers readers)
        {
            if (live.Count == 0)
            {
                return Array.Empty<(string, PowerRanking)>();
            }

            Dictionary<string, RawScores> raw = CollectRaw(rules, live, readers);
            RawScores maxima = Maxima(raw);
            Dictionary<string, RawScores> normalized = Normalize(rules, raw, maxima);
            Dictionary<string, double> scores = Weighted(rules, normalized);
            var ordered = live.Select(item => item.CountryId)
                .OrderByDescending(id => scores[id])
                .ThenBy(id => id, StringComparer.Ordinal)
                .ToList();
            return Build(rules, ordered, scores, normalized);
        }

        internal static double NormalizeCategory(double value, double observedMax, double reference)
        {
            return Divide(value, Math.Max(observedMax, reference));
        }

        private static Dictionary<string, RawScores> CollectRaw(RankingRules rules, Countries live, Readers readers)
        {
            IReadOnlyDictionary<string, double>? tech = readers.Research?.Powers();
            var raw = new Dictionary<string, RawScores>();
            foreach (Country country in live)
            {
                string id = country.CountryId;
                raw[id] = new RawScores
                {
                    { RankingKeys.Economy, Math.Max(0.0, readers.Finance.Read(id).Output) },
                    { RankingKeys.Military, MilitaryRaw(country, rules.Dominance) },
                    { RankingKeys.Technology, tech?.GetValueOrDefault(id) ?? 0.0 },
                    { RankingKeys.Influence, InfluenceRaw(country, rules.Dominance.Influence, readers.Relations) },
                    { RankingKeys.Stability, ClampUnit(readers.Society.Read(id).Stability) },
                    { RankingKeys.Population, Math.Max(0.0, country.Ledger.Get(readers.PopulationId)) },
                };
            }

            return raw;
        }

        private static double MilitaryRaw(Country country, DominanceRules dominance)
        {
            return dominance.MilitaryWeights.Sum(item => country.Ledger.Get(item.Key) * item.Value);
        }

        private static double InfluenceRaw(Country country, DominanceInfluence influence, RelationBook relations)
        {
            double reputation = country.Ledger.Get(influence.ReputationStock);
            double repPart = reputation > 0.0 ? reputation / (reputation + influence.ReputationHalf) : 0.0;
            double relPart = Math.Max(0.0, relations.Reciprocity(country.CountryId));
            return (influence.ReputationWeight * repPart) + (influence.RelationWeight * relPart);
        }

        private static RawScores Maxima(Dictionary<string, RawScores> raw)
        {
            var maxima = new RawScores();
            foreach (string key in RankingKeys.Categories)
            {
                double observed = raw.Values.Select(item => item[key]).DefaultIfEmpty(0.0).Max();
                maxima[key] = observed;
            }

            return maxima;
        }

        private static Normalized Normalize(RankingRules rules, Normalized raw, RawScores maxima)
        {
            var result = new Dictionary<string, RawScores>();
            foreach (KeyValuePair<string, RawScores> entry in raw)
            {
                var scores = new RawScores();
                foreach (string key in RankingKeys.Categories)
                {
                    double value = entry.Value[key];
                    double reference = rules.CategoryReference.GetValueOrDefault(key);
                    scores[key] =
                        key == RankingKeys.Stability ? value : NormalizeCategory(value, maxima[key], reference);
                }

                result[entry.Key] = scores;
            }

            return result;
        }

        private static Dictionary<string, double> Weighted(RankingRules rules, Dictionary<string, RawScores> normalized)
        {
            double weightSum = rules.Weights.Values.Sum();
            var totals = new Dictionary<string, double>();
            foreach (KeyValuePair<string, RawScores> entry in normalized)
            {
                double sum = rules.Weights.Sum(weight => weight.Value * entry.Value[weight.Key]);
                totals[entry.Key] = weightSum > 0.0 ? ClampUnit(sum / weightSum) : 0.0;
            }

            return totals;
        }

        private static RankList Build(RankingRules rules, List<string> ordered, RawScores scores, Normalized norm)
        {
            double total = scores.Values.Sum();
            var list = new RankList(ordered.Count);
            for (int index = 0; index < ordered.Count; index++)
            {
                string id = ordered[index];
                double score = scores[id];
                double share = total > 0.0 ? score / total : 0.0;
                string tier = rules.Classify(score, share);
                list.Add((id, new PowerRanking(index + 1, score, tier, norm[id])));
            }

            return list;
        }

        private static double Divide(double value, double max) => max > 0.0 ? ClampUnit(value / max) : 0.0;

        private static double ClampUnit(double value) => Math.Min(1.0, Math.Max(0.0, value));
    }
}
