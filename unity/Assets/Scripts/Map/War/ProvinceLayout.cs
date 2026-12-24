using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using UnityEngine;

namespace GS.Unity.Map
{
    internal sealed class ProvinceLayout
    {
        private const int BorderReach = 2;
        private const float MajorShare = 0.2f;
        private const float GateWeight = 5f;

        private readonly WarGrid _grid;
        private readonly WorldIdTable _table;
        private readonly Dictionary<string, (int Country, Province Source)> _provinces =
            new Dictionary<string, (int Country, Province Source)>();
        private readonly Dictionary<int, List<string>> _byCountry = new Dictionary<int, List<string>>();
        private readonly Dictionary<string, int[]> _cells = new Dictionary<string, int[]>();

        public ProvinceLayout(WarGrid grid, WorldIdTable table, IEnumerable<Country> countries)
        {
            _grid = grid;
            _table = table;
            foreach (Country country in countries)
            {
                if (!table.TryById(country.CountryId, out WorldCountryEntry entry))
                {
                    continue;
                }

                _byCountry[entry.index] = country.Provinces.Select(item => item.ProvinceId).ToList();
                foreach (Province province in country.Provinces)
                {
                    _provinces[province.ProvinceId] = (entry.index, province);
                }
            }
        }

        public int CountryOf(string provinceId) =>
            _provinces.TryGetValue(provinceId, out (int Country, Province Source) found) ? found.Country : 0;

        public int[] CellsOf(string provinceId)
        {
            if (_cells.TryGetValue(provinceId, out int[] cells))
            {
                return cells;
            }

            int country = CountryOf(provinceId);
            if (country == 0)
            {
                return Array.Empty<int>();
            }

            Place(country);
            return _cells[provinceId];
        }

        public Vector2 MiddleOf(string provinceId)
        {
            int[] cells = CellsOf(provinceId);
            Vector2 middle = Vector2.zero;
            foreach (int cell in cells)
            {
                middle += _grid.Center(cell) / cells.Length;
            }

            Vector2 best = middle;
            float shortest = float.MaxValue;
            foreach (int cell in cells)
            {
                float gap = (_grid.Center(cell) - middle).sqrMagnitude;
                best = gap < shortest ? _grid.Center(cell) : best;
                shortest = Mathf.Min(shortest, gap);
            }

            return best;
        }

        private void Place(int country)
        {
            List<string> ids = _byCountry[country];
            int[] cells = _grid.CellsOf(country);
            if (ids.Count == 1 || cells.Length < ids.Count)
            {
                ids.ForEach(id => _cells[id] = Array.Empty<int>());
                _cells[ids[0]] = cells;
                return;
            }

            Vector2[] centers = ProvinceSplitter.Centers(_grid, LandParts.Major(_grid, cells, MajorShare), ids.Count);
            Dictionary<int, Vector2> borders = Borders(country, cells);
            List<Vector2>[] pulls = ids.Select(id => Pulls(id, country, borders)).ToArray();
            List<int>[] links = ids.Select(id => Links(id, ids)).ToArray();
            int[] seats = ProvinceSeats.Assign(centers, pulls, links);
            List<(Vector2 Spot, float Weight, int Seat)> anchors = Gates(ids, borders);
            anchors.AddRange(seats.Select((seat, index) => (centers[seat], 1f, index)));
            int[][] parts = ProvinceSplitter.Share(_grid, cells, anchors, ids.Count);
            for (int index = 0; index < ids.Count; index++)
            {
                _cells[ids[index]] = parts[index];
            }
        }

        private List<(Vector2 Spot, float Weight, int Seat)> Gates(List<string> ids, Dictionary<int, Vector2> borders)
        {
            var gates = new List<(Vector2 Spot, float Weight, int Seat)>();
            foreach (KeyValuePair<int, Vector2> border in borders)
            {
                List<string> keepers = ids.FindAll(id =>
                    _provinces[id].Source.NeighbourIds.Any(next => CountryOf(next) == border.Key)
                );
                if (keepers.Count == 1)
                {
                    gates.Add((border.Value, GateWeight, ids.IndexOf(keepers[0])));
                }
            }

            return gates;
        }

        private List<Vector2> Pulls(string provinceId, int country, Dictionary<int, Vector2> borders)
        {
            var pulls = new List<Vector2>();
            foreach (string next in _provinces[provinceId].Source.NeighbourIds)
            {
                int other = CountryOf(next);
                if (other == 0 || other == country)
                {
                    continue;
                }

                pulls.Add(borders.TryGetValue(other, out Vector2 border) ? border : Anchor(other));
            }

            return pulls;
        }

        private List<int> Links(string provinceId, List<string> siblings) =>
            _provinces[provinceId]
                .Source.NeighbourIds.Select(next => siblings.IndexOf(next))
                .Where(index => index >= 0)
                .ToList();

        private Vector2 Anchor(int country)
        {
            return _table.TryByIndex(country, out WorldCountryEntry entry)
                ? new Vector2(
                    (entry.uvX - 0.5f) * WorldMap25D.MapWidth,
                    (entry.uvY - 0.5f) * WorldMap25D.MapHeight
                )
                : Vector2.zero;
        }

        private Dictionary<int, Vector2> Borders(int country, int[] cells)
        {
            var sums = new Dictionary<int, (Vector2 Sum, int Count)>();
            foreach (int cell in cells)
            {
                Touch(country, cell, _grid.Shift(cell, BorderReach, 0), sums);
                Touch(country, cell, _grid.Shift(cell, -BorderReach, 0), sums);
                Touch(country, cell, _grid.Shift(cell, 0, BorderReach), sums);
                Touch(country, cell, _grid.Shift(cell, 0, -BorderReach), sums);
            }

            return sums.ToDictionary(item => item.Key, item => item.Value.Sum / item.Value.Count);
        }

        private void Touch(int country, int cell, int next, Dictionary<int, (Vector2 Sum, int Count)> sums)
        {
            int other = next >= 0 ? _grid.CountryAt(next) : 0;
            if (other == 0 || other == country)
            {
                return;
            }

            sums.TryGetValue(other, out (Vector2 Sum, int Count) old);
            sums[other] = (old.Sum + _grid.Center(cell), old.Count + 1);
        }
    }
}
