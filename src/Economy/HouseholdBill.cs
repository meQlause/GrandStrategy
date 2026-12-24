using System.Collections.Generic;
using GS.Core;
using Amounts = System.Collections.Generic.IReadOnlyDictionary<string, double>;

namespace GS.Economy
{
    internal readonly struct HouseholdBill
    {
        public HouseholdBill(IReadOnlyList<Need> needs, Amounts coverage, Amounts mix, double goods)
        {
            Needs = needs;
            Coverage = coverage;
            Mix = mix;
            Goods = goods;
        }

        public IReadOnlyList<Need> Needs { get; }

        public Amounts Coverage { get; }

        public Amounts Mix { get; }

        public double Goods { get; }

        public double Extra(string stockId) => Mix.TryGetValue(stockId, out double share) ? share * Goods : 0.0;
    }
}
