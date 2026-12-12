using System.Collections.Generic;
using GS.Sim;
using UnityEngine;

namespace GS.Unity.Map
{
    public sealed class CityGrowth
    {
        private readonly CityKitConfig _config;
        private readonly Dictionary<string, double> _baseline = new Dictionary<string, double>();

        public CityGrowth(CityKitConfig config)
        {
            _config = config;
        }

        public float Of(int tier, CountrySnapshot snapshot)
        {
            float tierBase = _config.tierBaseGrowth[Mathf.Clamp(tier, 0, _config.tierBaseGrowth.Length - 1)];
            if (snapshot == null)
            {
                return tierBase;
            }

            float ratio = PopulationRatio(snapshot);
            float warPenalty = snapshot.War != null && snapshot.War.AtWar ? _config.warGrowthPenalty : 0f;
            float growth = tierBase * Mathf.Pow(ratio, _config.populationExponent) - warPenalty;
            return Mathf.Clamp(growth, _config.growthMin, _config.growthMax);
        }

        private float PopulationRatio(CountrySnapshot snapshot)
        {
            if (!snapshot.Stocks.TryGetValue(_config.populationStock, out double population) || population <= 0.0)
            {
                return 1f;
            }

            if (!_baseline.TryGetValue(snapshot.CountryId, out double baseline))
            {
                baseline = population;
                _baseline[snapshot.CountryId] = baseline;
            }

            return (float)(population / baseline);
        }
    }
}
