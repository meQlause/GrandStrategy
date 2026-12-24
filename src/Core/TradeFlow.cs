using System.Collections.Generic;

namespace GS.Core
{
    public sealed class TradeFlow
    {
        public TradeFlow(IReadOnlyDictionary<string, double> orders, double output)
        {
            Orders = orders;
            Output = output;
        }

        public IReadOnlyDictionary<string, double> Orders { get; }

        public double Output { get; }
    }
}
