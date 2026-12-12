using System.Collections.Generic;

namespace GS.Events
{
    public sealed class EventResolution
    {
        public EventResolution(EventInstance instance, IReadOnlyDictionary<string, double> stockChanges)
        {
            Instance = instance;
            StockChanges = stockChanges;
        }

        public EventInstance Instance { get; }

        public IReadOnlyDictionary<string, double> StockChanges { get; }

        public IReadOnlyDictionary<string, double> StockRatios { get; private set; } = new Dictionary<string, double>();

        public EventResolution WithStockRatios(IReadOnlyDictionary<string, double> ratios)
        {
            return new EventResolution(Instance, StockChanges) { StockRatios = ratios };
        }
    }
}
