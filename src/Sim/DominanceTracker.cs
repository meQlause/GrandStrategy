using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GS.Core;
using Entries = System.Collections.Generic.IReadOnlyList<(string CountryId, GS.Sim.PowerRanking Ranking)>;

namespace GS.Sim
{
    internal sealed class DominanceTracker : Forkable
    {
        private readonly RankingRules _rules;
        private List<DominanceEra> _eras = new List<DominanceEra>();
        private Dictionary<string, int> _peakYears = new Dictionary<string, int>();
        private Dictionary<string, double> _scoreSum = new Dictionary<string, double>();
        private Dictionary<string, int> _scoreCount = new Dictionary<string, int>();
        private Dictionary<string, PowerRanking> _last = new Dictionary<string, PowerRanking>();
        private List<string> _events = new List<string>();
        private DominanceEra? _current;
        private string? _lastDominant;

        public DominanceTracker(RankingRules rules)
        {
            _rules = rules;
        }

        public void Update(int year, Entries ranked, bool recordHistory)
        {
            foreach ((string countryId, PowerRanking ranking) in ranked)
            {
                _last[countryId] = ranking;
            }

            if (!recordHistory || ranked.Count == 0)
            {
                return;
            }

            RecordScores(ranked);
            string? dominant = DominantId(ranked);
            TrackEra(year, dominant);
        }

        public IReadOnlyList<string> DrainEvents()
        {
            var drained = _events.ToList();
            _events.Clear();
            return drained;
        }

        public IReadOnlyList<DominanceEra> Eras()
        {
            var list = new List<DominanceEra>(_eras);
            if (_current != null && _current.Years >= _rules.Dominance.MinYears)
            {
                list.Add(_current);
            }

            return list;
        }

        public IReadOnlyList<LegacyScore> Legacy()
        {
            return _last
                .Keys.Select(BuildLegacy)
                .OrderByDescending(item => item.PeakYears)
                .ThenByDescending(item => item.AverageScore)
                .ThenBy(item => item.CountryId, StringComparer.Ordinal)
                .ToList();
        }

        protected override void Rewire(ForkMap map)
        {
            _eras = map.Copy(_eras, list => list.ToList());
            _peakYears = map.Copy(_peakYears);
            _scoreSum = map.Copy(_scoreSum);
            _scoreCount = map.Copy(_scoreCount);
            _last = map.Copy(_last);
            _events = map.Copy(_events, list => list.ToList());
            _current = map.Fork(_current);
        }

        private static string EraLine(int year, DominanceEra era)
        {
            return year.ToString(CultureInfo.InvariantCulture)
                + " era adidaya: "
                + era.CountryId
                + " ("
                + era.StartYear.ToString(CultureInfo.InvariantCulture)
                + "-"
                + era.EndYear.ToString(CultureInfo.InvariantCulture)
                + ", "
                + era.Years.ToString(CultureInfo.InvariantCulture)
                + " tahun)";
        }

        private void RecordScores(Entries ranked)
        {
            string topId = ranked[0].CountryId;
            _peakYears[topId] = _peakYears.GetValueOrDefault(topId) + 1;
            foreach ((string countryId, PowerRanking ranking) in ranked)
            {
                _scoreSum[countryId] = _scoreSum.GetValueOrDefault(countryId) + ranking.Score;
                _scoreCount[countryId] = _scoreCount.GetValueOrDefault(countryId) + 1;
            }
        }

        private string? DominantId(Entries ranked)
        {
            PowerRanking top = ranked[0].Ranking;
            if (top.Tier != _rules.SuperpowerTier)
            {
                return null;
            }

            double lead = ranked.Count > 1 ? top.Score - ranked[1].Ranking.Score : top.Score;
            return lead >= _rules.Dominance.MinLead ? ranked[0].CountryId : null;
        }

        private void TrackEra(int year, string? dominant)
        {
            if (dominant == null)
            {
                CloseCurrent(year);
                return;
            }

            if (_current != null && _current.CountryId == dominant)
            {
                _current.EndYear = year;
                return;
            }

            CloseCurrent(year);
            _current = new DominanceEra(dominant, year, year);
            if (_lastDominant != null && _lastDominant != dominant)
            {
                string stamp = year.ToString(CultureInfo.InvariantCulture);
                _events.Add(stamp + " adidaya: " + dominant + " menggantikan " + _lastDominant + " sebagai adidaya");
            }
        }

        private void CloseCurrent(int year)
        {
            if (_current == null)
            {
                return;
            }

            if (_current.Years >= _rules.Dominance.MinYears)
            {
                _eras.Add(_current);
                _lastDominant = _current.CountryId;
                _events.Add(EraLine(year, _current));
            }

            _current = null;
        }

        private LegacyScore BuildLegacy(string countryId)
        {
            int count = _scoreCount.GetValueOrDefault(countryId);
            double average = count > 0 ? _scoreSum.GetValueOrDefault(countryId) / count : 0.0;
            return new LegacyScore(countryId, _peakYears.GetValueOrDefault(countryId), average, _last[countryId]);
        }
    }
}
