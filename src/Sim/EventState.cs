using System;
using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Economy;
using GS.Events;
using GS.Society;

namespace GS.Sim
{
    internal sealed class EventState : Forkable, IEventState
    {
        private readonly IReadOnlyDictionary<string, StockLevel> _levels;
        private ModelSet _models;
        private EventReach _reach;
        private Dictionary<string, Func<string, double>> _readers;
        private Dictionary<string, SocietyReading> _society = new Dictionary<string, SocietyReading>();
        private Dictionary<string, FinanceReading> _finance = new Dictionary<string, FinanceReading>();
        private ResearchStep? _research;

        public EventState(ModelSet models, EventReach reach, EventTuning tuning)
        {
            _models = models;
            _reach = reach;
            _levels = tuning.Levels;
            _readers = Readers();
        }

        public void Begin(ResearchStep? research)
        {
            _research = research;
            _society.Clear();
            _finance.Clear();
        }

        public IReadOnlyList<string> ScopeIds(EventScope scope)
        {
            return _reach.Ids(scope);
        }

        public bool Supports(string metric)
        {
            return _levels.ContainsKey(metric) || _readers.ContainsKey(metric);
        }

        public double Read(string scopeId, string metric)
        {
            if (_levels.TryGetValue(metric, out StockLevel? level))
            {
                string id = Chooser(scopeId);
                return level.Share(_models.ById[id].Ledger.Get(level.StockId), Finance(id).Output);
            }

            return _readers[metric](scopeId);
        }

        protected override void Rewire(ForkMap map)
        {
            _models = map.Fork(_models);
            _reach = map.Fork(_reach);
            _readers = Readers();
            _society = map.Copy(_society);
            _finance = map.Copy(_finance);
            _research = map.Fork(_research);
        }

        private Dictionary<string, Func<string, double>> Readers() =>
            new Dictionary<string, Func<string, double>>
            {
                { EventKeys.Stability, scope => Society(Chooser(scope)).Stability },
                { EventKeys.LowestSatisfaction, scope => Society(Chooser(scope)).Satisfaction.Values.Min() },
                { EventKeys.DebtRatio, scope => Finance(Chooser(scope)).DebtToOutput },
                { EventKeys.WorstRelation, scope => WorstRelation(Chooser(scope)) },
                { EventKeys.FrontPressure, scope => FrontPressure(Chooser(scope)) },
                { EventKeys.BlockadePressure, scope => _models.War.Blockade(Chooser(scope), _models.Focus) },
                {
                    EventKeys.ResearchBreakthrough,
                    scope => _research?.HasBreakthrough(Chooser(scope)) == true ? 1.0 : 0.0
                },
                { EventKeys.ProvinceShare, ProvinceShare },
                {
                    EventKeys.ProvinceDamage,
                    scope => _models.War.Damage.MaxNonRadiation(_models.War.Map, Chooser(scope))
                },
                { EventKeys.GlobalTemperature, _ => _models.Climate.TemperatureDelta },
                { EventKeys.SeaLevel, _ => _models.Climate.SeaLevelMeters },
                { EventKeys.CoastalShare, scope => ClimateImpact.CoastalShare(_models.War.Map, Chooser(scope)) },
                {
                    EventKeys.AutomationLevel,
                    scope => AiStep.AutomationLevel(_models.ById[Chooser(scope)], _models, _research)
                },
                { EventKeys.Inflation, scope => Finance(Chooser(scope)).Inflation },
            };

        private string Chooser(string scopeId)
        {
            return _reach.Chooser(scopeId);
        }

        private double ProvinceShare(string scopeId)
        {
            return _reach.IsProvince(scopeId) ? _models.War.Map.Province(scopeId).PopulationShare : 0.0;
        }

        private SocietyReading Society(string id)
        {
            if (!_society.TryGetValue(id, out SocietyReading? reading))
            {
                reading = _models.Society.Read(id);
                _society[id] = reading;
            }

            return reading;
        }

        private FinanceReading Finance(string id)
        {
            if (!_finance.TryGetValue(id, out FinanceReading? reading))
            {
                reading = _models.Finance.Read(id);
                _finance[id] = reading;
            }

            return reading;
        }

        private double WorstRelation(string id)
        {
            RelationBook relations = _models.Trade.Relations;
            var others = relations.Ids.Where(other => other != id && _models.IsLive(other)).ToList();
            return others.Count == 0 ? 1.0 : others.Min(other => relations.Mean(id, other));
        }

        private double FrontPressure(string id)
        {
            Front? front = _models.War.Book.FrontOf(id);
            if (front == null)
            {
                return 0.0;
            }

            double lead = front.SideA == id ? -front.Balance : front.Balance;
            return Math.Max(0.0, lead / _models.War.Rules.Combat.Battle.CaptureAt);
        }
    }
}
