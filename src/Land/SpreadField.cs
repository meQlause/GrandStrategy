using System;
using System.Collections.Generic;

namespace GS.Land
{
    public sealed class SpreadField
    {
        private const int Unit = 16;
        private const int DiagonalUnit = 23;
        private const int ByteTop = 255;
        private const int Sides = 9;
        private const int Middle = 4;

        private readonly LandSurvey _survey;
        private readonly SpreadRules _rules;
        private readonly int[] _costs;
        private readonly List<int>[] _buckets;
        private readonly CellNoise _noise;

        public SpreadField(LandSurvey survey, SpreadRules rules, long seed)
        {
            _survey = survey ?? throw new ArgumentNullException(nameof(survey));
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            _noise = new CellNoise(seed);
            _costs = new int[survey.CellCount];
            Array.Fill(_costs, int.MaxValue);
            _buckets = new List<int>[Units(rules.MaxCost) + 1];
        }

        public double CostAt(int cell) => _costs[cell] == int.MaxValue ? _rules.MaxCost : _costs[cell] / (double)Unit;

        public bool IsReached(int cell) => _costs[cell] != int.MaxValue;

        public bool IsProtected(int cell) => _survey.HarshAt(cell) >= _rules.ProtectedFrom;

        public void Seed(int cell, double cost)
        {
            if (cell >= 0 && _survey.ProvinceAt(cell) != 0)
            {
                Offer(cell, Units(cost));
            }
        }

        public void Spread()
        {
            for (int cost = 0; cost < _buckets.Length; cost++)
            {
                List<int>? ready = _buckets[cost];
                for (int index = 0; ready != null && index < ready.Count; index++)
                {
                    if (_costs[ready[index]] == cost)
                    {
                        Visit(ready[index], cost);
                    }
                }

                _buckets[cost] = null!;
            }
        }

        private static int Units(double cells) => (int)Math.Round(cells * Unit);

        private void Visit(int cell, int cost)
        {
            for (int side = 0; side < Sides; side++)
            {
                int next = side == Middle ? -1 : _survey.Shift(cell, (side % 3) - 1, (side / 3) - 1);
                if (next >= 0 && _survey.ProvinceAt(next) != 0)
                {
                    Offer(next, cost + Step(next, side % 2 == 1 ? Unit : DiagonalUnit));
                }
            }
        }

        private int Step(int cell, int length)
        {
            double harsh = _survey.HarshAt(cell) / (double)ByteTop;
            double appeal = _survey.AppealAt(cell) / (double)ByteTop;
            double pace = 1.0 + (_rules.HarshCost * harsh * harsh) - (_rules.AppealGain * appeal);
            return Math.Max(1, (int)Math.Round(length * pace * Rough(cell)));
        }

        private double Rough(int cell)
        {
            int row = cell / _survey.Width / _rules.RoughCells;
            int patch = (row * _survey.Width) + ((cell % _survey.Width) / _rules.RoughCells);
            double mixed = (_noise.Unit(cell) + _noise.Unit(patch + _survey.CellCount)) * 0.5;
            return 1.0 + (_rules.Roughness * ((2.0 * mixed) - 1.0));
        }

        private void Offer(int cell, int cost)
        {
            if (cost < _costs[cell] && cost < _buckets.Length)
            {
                _costs[cell] = cost;
                List<int> bucket = _buckets[cost] ?? new List<int>();
                bucket.Add(cell);
                _buckets[cost] = bucket;
            }
        }
    }
}
