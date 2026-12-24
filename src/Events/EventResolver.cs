using System.Linq;
using GS.Core;

namespace GS.Events
{
    internal sealed class EventResolver : Forkable
    {
        private readonly EventTuning _tuning;
        private EffectLedger _ledger;

        public EventResolver(EventTuning tuning, EffectLedger ledger)
        {
            _tuning = tuning;
            _ledger = ledger;
        }

        public static ChoiceGrant Preview(EventInstance instance, EventChoice choice)
        {
            double magnitude = instance.Draw.Magnitude;
            var modifiers = choice.Outcome.Effects.Select(spec => Scaled(instance, spec)).ToList();
            var stocks = choice.Outcome.StockChanges.ToDictionary(item => item.Key, item => item.Value * magnitude);
            var ratios = choice.Outcome.StockRatios.ToDictionary(item => item.Key, item => item.Value * magnitude);
            return new ChoiceGrant(stocks, modifiers).WithStockRatios(ratios);
        }

        public ChoiceGrant Apply(EventInstance instance, EventChoice choice, long tick)
        {
            ChoiceGrant grant = Preview(instance, choice);
            for (int index = 0; index < grant.Modifiers.Count; index++)
            {
                DurationClass duration = _tuning.Durations[choice.Outcome.Effects[index].DurationId];
                _ledger.Add(new ActiveEffect(instance.ScopeId, grant.Modifiers[index], duration, tick));
            }

            return grant;
        }

        protected override void Rewire(ForkMap map)
        {
            _ledger = map.Fork(_ledger);
        }

        private static Modifier Scaled(EventInstance instance, EffectSpec spec)
        {
            double magnitude = instance.Draw.Magnitude;
            double multiplier = 1.0 + ((spec.Multiplier - 1.0) * magnitude);
            return new Modifier(instance.InstanceId, spec.Target, multiplier, spec.Addend * magnitude);
        }
    }
}
