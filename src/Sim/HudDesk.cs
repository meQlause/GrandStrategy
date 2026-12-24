using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using Steps = System.Collections.Generic.IReadOnlyDictionary<string, int>;

namespace GS.Sim
{
    public sealed class HudDesk : Forkable
    {
        private static readonly string[] Metrics =
        {
            HudMetricIds.Stability,
            HudMetricIds.Satisfaction,
            HudMetricIds.Output,
            HudMetricIds.Budget,
            HudMetricIds.Trust,
            HudMetricIds.Direction,
            HudMetricIds.Rank,
            HudMetricIds.Capital,
        };

        private ModelSet _models;
        private ActorStep _actors;
        private PlayerDesk _player;
        private RankingBook _rankings;
        private Dictionary<string, List<double>> _series = new Dictionary<string, List<double>>();
        private string? _seriesOwner;

        internal HudDesk(ModelSet models, ActorStep actors, PlayerDesk player, RankingBook rankings)
        {
            _rankings = rankings;
            Dollars = models.Dollars;
            _models = models;
            _actors = actors;
            _player = player;
        }

        public DollarDesk Dollars { get; private set; }

        public IReadOnlyList<double> Series(string metric) =>
            _series.TryGetValue(metric, out List<double>? found) ? found : Array.Empty<double>();

        public double Value(string metric) =>
            _player.PlayerCountryId == null ? 0.0 : Reading(_player.PlayerCountryId, metric);

        public CauseReport Explain(string id, string topic) =>
            RankingBook.IsTopic(topic)
                ? _rankings.Explain(id)
                : Dollars.Convert(CausalExplainer.Explain(_models, _actors, id, topic));

        public PolicyProjection? Project(Steps changes)
        {
            string? id = _player.PlayerCountryId;
            if (id == null || !_models.ById.ContainsKey(id))
            {
                return null;
            }

            int delay = _player.PreviewPolicy(id, changes).MaxDelayMonths;
            return LeverProjector.Run(_models, _actors, id, (changes, delay));
        }

        public PolicyProjection? ProjectInForce(Steps changes)
        {
            string? id = _player.PlayerCountryId;
            return id == null || !_models.ById.ContainsKey(id)
                ? null
                : LeverProjector.Run(_models, _actors, id, (changes, 0));
        }

        internal void Record(TickInfo info)
        {
            string? id = _player.PlayerCountryId;
            if (!info.Fires(TickTier.Monthly) || id == null || !_models.IsLive(id))
            {
                return;
            }

            _models.Society.Refresh(_models.ById[id], TickScheduler.MonthOfYear(info.Week));
            if (_seriesOwner != id)
            {
                _series.Clear();
                _seriesOwner = id;
            }

            int keep = _models.Content.World.Politics.Actors.Scoring.Forecast.Scale.History.RecentMonths;
            foreach (string metric in Metrics)
            {
                if (!_series.TryGetValue(metric, out List<double>? list))
                {
                    list = new List<double>();
                    _series[metric] = list;
                }

                list.Add(Reading(id, metric));
                if (list.Count > keep)
                {
                    list.RemoveAt(0);
                }
            }
        }

        protected override void Rewire(ForkMap map)
        {
            ForkMap forks = map ?? throw new ArgumentNullException(nameof(map));
            _models = forks.Fork(_models);
            _actors = forks.Fork(_actors);
            _player = forks.Fork(_player);
            _rankings = forks.Fork(_rankings);
            Dollars = forks.Fork(Dollars);
            _series = forks.CopyEach(_series, list => list.ToList());
        }

        private double Reading(string id, string metric)
        {
            if (metric == HudMetricIds.Rank)
            {
                return _rankings.Latest.GetValueOrDefault(id, PowerRanking.Empty).Rank;
            }

            double value = HudMetricReader.Read(_models, _actors, id, metric);
            bool isMoney = metric == HudMetricIds.Output || metric == HudMetricIds.Budget;
            return isMoney ? Dollars.Now(id, value) : value;
        }
    }
}
