using System.Collections.Generic;
using Effects = System.Collections.Generic.IReadOnlyList<GS.Events.EffectSpec>;
using Stock = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Events
{
    public sealed class EventOutcome
    {
        public EventOutcome(Effects effects, Stock stockChanges, FollowUp? followUp)
        {
            Effects = effects;
            StockChanges = stockChanges;
            FollowUp = followUp;
        }

        public Effects Effects { get; }

        public Stock StockChanges { get; }

        public Stock StockRatios { get; private set; } = new Dictionary<string, double>();

        public FollowUp? FollowUp { get; }

        public EventOutcome WithStockRatios(Stock ratios)
        {
            return new EventOutcome(Effects, StockChanges, FollowUp) { StockRatios = ratios };
        }
    }
}
