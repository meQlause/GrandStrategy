using System.Collections.Generic;
using System.Linq;
using GS.Core;
using GS.Events;

namespace GS.Sim
{
    internal sealed class EventEffects : Forkable
    {
        private ModelSet _models;
        private EventEngine _engine;
        private EventReach _reach;
        private SortedSet<string> _scopes = new SortedSet<string>();
        private SlotTable<string, List<Modifier>> _applied = new SlotTable<string, List<Modifier>>();

        public EventEffects(ModelSet models, EventEngine engine, EventReach reach)
        {
            _models = models;
            _engine = engine;
            _reach = reach;
        }

        public void Settle(EventResolution result, Country country, EventChoice choice)
        {
            var grant = new ChoiceGrant(result.StockChanges, new List<Modifier>());
            grant.WithStockRatios(result.StockRatios).ApplyTo(country);
            if (choice.Outcome.Effects.Count > 0)
            {
                _scopes.Add(result.Instance.ScopeId);
            }
        }

        public void Refresh(long week)
        {
            var wanted = new Dictionary<string, List<Modifier>>();
            foreach (string scope in _scopes.ToList())
            {
                IReadOnlyList<Modifier> modifiers = _engine.ModifiersFor(scope, week);
                if (modifiers.Count == 0)
                {
                    _scopes.Remove(scope);
                }

                foreach (string countryId in _reach.Countries(scope).Where(_ => modifiers.Count > 0))
                {
                    wanted[countryId] = wanted.TryGetValue(countryId, out List<Modifier>? held)
                        ? held.Concat(modifiers).ToList()
                        : modifiers.ToList();
                }
            }

            foreach (string countryId in _applied.Keys.Concat(wanted.Keys).Distinct().ToList())
            {
                Replace(_models.ById[countryId], wanted.GetValueOrDefault(countryId));
            }
        }

        protected override void Rewire(ForkMap map)
        {
            _models = map.Fork(_models);
            _engine = map.Fork(_engine);
            _reach = map.Fork(_reach);
            _scopes = map.Copy(_scopes);
            _applied = map.CopyEach(_applied, list => list.ToList());
        }

        private void Replace(Country country, List<Modifier>? modifiers)
        {
            if (_applied.TryGetValue(country.CountryId, out List<Modifier>? held))
            {
                held.ForEach(old => country.Modifiers.RemoveSource(old.Source));
            }

            foreach (Modifier modifier in modifiers ?? new List<Modifier>())
            {
                country.Modifiers.Put(modifier);
            }

            if (modifiers == null)
            {
                _applied.Remove(country.CountryId);
            }
            else
            {
                _applied[country.CountryId] = modifiers;
            }
        }
    }
}
