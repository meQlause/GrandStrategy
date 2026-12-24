using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;

namespace GS.Trade
{
    internal sealed class LinkMap : Forkable
    {
        private HashSet<(string, string)> _borders;

        public LinkMap(IReadOnlyList<Country> countries, RelationRules rules)
        {
            _borders = new HashSet<(string, string)>();
            var owners = new Dictionary<string, string>();
            foreach (Country country in countries)
            {
                foreach (Province province in country.Provinces)
                {
                    owners[province.ProvinceId] = country.CountryId;
                }
            }

            foreach (Country country in countries)
            {
                AddBorders(country, owners);
            }

            Relations = new RelationBook(rules, countries.Select(country => country.CountryId).ToList());
        }

        private LinkMap(LinkMap source)
        {
            _borders = source._borders;
            Relations = source.Relations.Clone();
        }

        private LinkMap(LinkMap source, IReadOnlyList<string> activeIds)
        {
            _borders = source._borders;
            Relations = source.Relations.ForkForForecast(activeIds);
        }

        public RelationBook Relations { get; private set; }

        public LinkMap Fork()
        {
            return new LinkMap(this);
        }

        public LinkMap ForkForForecast(IReadOnlyList<string> activeIds)
        {
            return new LinkMap(this, activeIds);
        }

        public void Register(Country country, TerritoryMap map)
        {
            Relations.Register(country.CountryId);
            foreach (Province province in country.Provinces)
            {
                foreach (string neighbour in province.NeighbourIds)
                {
                    string other = map.Owner(neighbour);
                    if (other != country.CountryId)
                    {
                        _borders.Add((country.CountryId, other));
                        _borders.Add((other, country.CountryId));
                    }
                }
            }
        }

        public double Distance(string from, string target, LinkCosts costs)
        {
            return _borders.Contains((from, target)) ? costs.Neighbour : costs.Sea;
        }

        public double Cost(string from, string target, LinkCosts costs)
        {
            return Math.Max(0.0, Distance(from, target, costs) + Relations.Extra(from, target));
        }

        protected override void Rewire(ForkMap map)
        {
            _borders = map.Copy(_borders);
            Relations = map.Fork(Relations);
        }

        private void AddBorders(Country country, Dictionary<string, string> owners)
        {
            foreach (Province province in country.Provinces)
            {
                foreach (string neighbour in province.NeighbourIds)
                {
                    string other = owners[neighbour];
                    if (other != country.CountryId)
                    {
                        _borders.Add((country.CountryId, other));
                        _borders.Add((other, country.CountryId));
                    }
                }
            }
        }
    }
}
