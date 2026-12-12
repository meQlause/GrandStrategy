using System.Collections.Generic;

namespace GS.Data
{
    internal sealed class EventReferences
    {
        public EventReferences(ISet<string> stocks, ISet<string> recipes, ISet<string> metrics)
        {
            Stocks = stocks;
            Recipes = recipes;
            Metrics = metrics;
        }

        public ISet<string> Stocks { get; }

        public ISet<string> Recipes { get; }

        public ISet<string> Metrics { get; }
    }
}
