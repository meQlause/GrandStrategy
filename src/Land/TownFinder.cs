using System;
using System.Collections.Generic;

namespace GS.Land
{
    public sealed class TownFinder
    {
        private const double ByteTop = 255.0;

        private readonly LandSurvey _survey;
        private readonly SpreadRules _rules;
        private readonly CellNoise _noise;

        public TownFinder(LandSurvey survey, SpreadRules rules, long seed)
        {
            _survey = survey ?? throw new ArgumentNullException(nameof(survey));
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            _noise = new CellNoise(seed);
        }

        public IReadOnlyList<TownSite> Find(SpreadField field)
        {
            SpreadField reached = field ?? throw new ArgumentNullException(nameof(field));
            var sites = new List<TownSite>();
            int spacing = _rules.TownSpacing;
            for (int row = 0; row < _survey.Height; row += spacing)
            {
                for (int col = 0; col < _survey.Width; col += spacing)
                {
                    int cell = Best((row * _survey.Width) + col, reached);
                    if (cell >= 0)
                    {
                        sites.Add(new TownSite(cell, Birth(cell), -1));
                    }
                }
            }

            return sites;
        }

        private int Best(int corner, SpreadField field)
        {
            int best = -1;
            double top = double.MinValue;
            for (int slot = 0; slot < _rules.TownSpacing * _rules.TownSpacing; slot++)
            {
                int cell = _survey.Shift(corner, slot % _rules.TownSpacing, slot / _rules.TownSpacing);
                if (cell < 0 || !IsOpen(cell, field))
                {
                    continue;
                }

                double score = Score(cell);
                best = score > top ? cell : best;
                top = Math.Max(top, score);
            }

            return best;
        }

        private bool IsOpen(int cell, SpreadField field)
        {
            return _survey.ProvinceAt(cell) != 0 && !field.IsProtected(cell) && field.CostAt(cell) > _rules.TownGap;
        }

        private double Score(int cell)
        {
            double worth = (_survey.AppealAt(cell) - _survey.HarshAt(cell)) / ByteTop;
            return worth + (_noise.Unit(cell) * _rules.TownJitter);
        }

        private double Birth(int cell)
        {
            double weak = 1.0 - (_survey.AppealAt(cell) / ByteTop);
            double luck = _noise.Unit(cell + _survey.CellCount);
            double share = ((1.0 - _rules.TownJitter) * weak) + (_rules.TownJitter * luck);
            return _rules.TownFirst + (_rules.TownSpan * share);
        }
    }
}
