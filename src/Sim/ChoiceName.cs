using System.Collections.Generic;
using System.Linq;
using GS.Events;

namespace GS.Sim
{
    public sealed class ChoiceName
    {
        internal ChoiceName(EventChoice choice)
        {
            ChoiceId = choice.ChoiceId;
            Name = choice.Name;
            Stocks = choice.Outcome.StockChanges;
            Targets = choice.Outcome.Effects.Select(item => item.Target).ToList();
        }

        public string ChoiceId { get; }

        public string Name { get; }

        public IReadOnlyDictionary<string, double> Stocks { get; }

        public IReadOnlyList<string> Targets { get; }
    }
}
