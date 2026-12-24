using System;
using System.Collections.Generic;
using GS.Core;

namespace GS.Sim
{
    internal sealed class PowerScores
    {
        private readonly ModelSet _models;
        private readonly IReadOnlyDictionary<string, double> _known;
        private readonly string _populationId;
        private double _largest = -1.0;

        public PowerScores(ModelSet models)
        {
            _models = models;
            _known = models.Diplomacy.LatestScores;
            _populationId = models.Content.World.Population.PopulationStockId;
        }

        public double Of(string countryId) =>
            _known.TryGetValue(countryId, out double score) ? score : PopulationShare(countryId);

        public double StrongestOther(string countryId)
        {
            double strongest = double.NegativeInfinity;
            foreach (Country country in _models.Countries)
            {
                string id = country.CountryId;
                if (id != countryId && _models.IsLive(id))
                {
                    strongest = Math.Max(strongest, Of(id));
                }
            }

            return double.IsNegativeInfinity(strongest) ? 0.0 : strongest;
        }

        private double PopulationShare(string countryId)
        {
            _largest = _largest < 0.0 ? LargestPopulation() : _largest;
            return _largest > 0.0 && _models.ById.TryGetValue(countryId, out Country? self)
                ? Math.Clamp(self.Ledger.Get(_populationId) / _largest, 0.0, 1.0)
                : 0.0;
        }

        private double LargestPopulation()
        {
            double largest = 0.0;
            foreach (Country country in _models.Countries)
            {
                if (_models.IsLive(country.CountryId))
                {
                    largest = Math.Max(largest, country.Ledger.Get(_populationId));
                }
            }

            return largest;
        }
    }
}
