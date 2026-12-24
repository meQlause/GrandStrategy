using System;
using System.Collections.Generic;
using GS.Sim;
using GS.Unity.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class MapState
    {
        private static readonly Dictionary<string, Func<CountrySnapshot, string, float>> Readers = new Dictionary<
            string,
            Func<CountrySnapshot, string, float>
        >
        {
            ["tier"] = (snap, key) => snap.TechTiers.TryGetValue(key, out int tier) ? tier : 0f,
            ["tech"] = (snap, key) => snap.Techs.Knows(key) ? 1f : 0f,
            ["stock"] = (snap, key) => Lookup(snap.Stocks, key),
            ["perCapita"] = (snap, key) => Lookup(snap.PerCapita, key),
            ["capacity"] = (snap, key) => Lookup(snap.Capacities, key),
            ["rank"] = (snap, key) => Lookup(snap.Ranking.Categories, key),
            ["trade"] = (snap, key) => (float)(snap.Trade.Imports + snap.Trade.Exports),
            ["war"] = (snap, key) => snap.War != null && snap.War.AtWar ? 1f : 0f,
            ["ai"] = (snap, key) => snap.AiState.AiLevel,
        };

        private readonly GameSession _session;

        public MapState(GameSession session)
        {
            _session = session;
        }

        public bool ForceAll { get; set; }

        public object Stamp => _session?.LatestYear;

        public int Year => _session?.LatestYear != null ? _session.LatestYear.Year : 2000;

        public CountrySnapshot Read(string countryId)
        {
            return _session?.ReadCountry(countryId);
        }

        public float Value(CountrySnapshot snap, string source, string key)
        {
            if (source == "year")
            {
                return Year;
            }

            return snap != null && Readers.TryGetValue(source, out Func<CountrySnapshot, string, float> read)
                ? read(snap, key)
                : 0f;
        }

        public bool IsKnown(CountrySnapshot snap)
        {
            return snap != null || ForceAll;
        }

        public bool Passes(CountrySnapshot snap, MapCondition[] conditions)
        {
            if (ForceAll)
            {
                return true;
            }

            foreach (MapCondition condition in conditions)
            {
                float value = Value(snap, condition.source, condition.key);
                if (value < condition.min || value > condition.max)
                {
                    return false;
                }
            }

            return true;
        }

        public float Fraction(CountrySnapshot snap, MapAmount amount)
        {
            if (ForceAll)
            {
                return 1f;
            }

            float value = Mathf.Max(0f, Value(snap, amount.source, amount.key));
            float ratio = amount.isLog
                ? Mathf.Log(1f + value) / Mathf.Log(1f + Mathf.Max(amount.full, 0.0001f))
                : value / Mathf.Max(amount.full, 0.0001f);
            return Mathf.Clamp01(ratio);
        }

        public int Count(CountrySnapshot snap, MapAmount amount)
        {
            return Mathf.RoundToInt(Mathf.Lerp(amount.low, amount.high, Fraction(snap, amount)));
        }

        private static float Lookup(IReadOnlyDictionary<string, double> table, string key)
        {
            return table != null && table.TryGetValue(key, out double value) ? (float)value : 0f;
        }
    }
}
