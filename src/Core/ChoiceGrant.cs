using System;
using System.Collections.Generic;

namespace GS.Core
{
    public sealed class ChoiceGrant
    {
        public ChoiceGrant(IReadOnlyDictionary<string, double> stocks, IReadOnlyList<Modifier> modifiers)
        {
            Stocks = stocks;
            Modifiers = modifiers;
        }

        public IReadOnlyDictionary<string, double> Stocks { get; }

        public IReadOnlyDictionary<string, double> StockRatios { get; private set; } = new Dictionary<string, double>();

        public IReadOnlyList<Modifier> Modifiers { get; }

        public ChoiceGrant WithStockRatios(IReadOnlyDictionary<string, double> ratios)
        {
            return new ChoiceGrant(Stocks, Modifiers)
            {
                StockRatios = ratios ?? throw new ArgumentNullException(nameof(ratios)),
            };
        }

        public void ApplyTo(Country country)
        {
            Country target = country ?? throw new ArgumentNullException(nameof(country));
            ApplyMap(target.Ledger, Stocks, false);
            ApplyMap(target.Ledger, StockRatios, true);
            foreach (Modifier modifier in Modifiers)
            {
                target.Modifiers.Put(modifier);
            }
        }

        private static void ApplyMap(StockLedger ledger, IReadOnlyDictionary<string, double> changes, bool isRatio)
        {
            foreach (KeyValuePair<string, double> change in changes)
            {
                double amount = isRatio ? ledger.Get(change.Key) * Math.Max(-1.0, change.Value) : change.Value;
                if (amount >= 0.0)
                {
                    ledger.Add(change.Key, amount);
                }
                else
                {
                    ledger.Remove(change.Key, -amount);
                }
            }
        }
    }
}
