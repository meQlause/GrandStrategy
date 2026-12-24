using System;
using System.Collections.Generic;
using GS.Core;

namespace GS.Economy
{
    internal sealed class PriceState
    {
        private readonly MoneyBook _origin;

        public PriceState(MoneyBook origin)
        {
            _origin = origin;
            Producer = origin;
            Consumer = origin;
        }

        public double Level { get; private set; } = 1.0;

        public double Index { get; private set; } = 1.0;

        public double PrevYearLevel { get; private set; } = 1.0;

        public double Inflation { get; private set; }

        public double LastShock { get; private set; }

        public double TrustWeight => _origin.Inflation.TrustWeight;

        public MoneyBook Producer { get; private set; }

        public MoneyBook Consumer { get; private set; }

        public PriceSupport Support { get; set; } = PriceSupport.None;

        public PriceState Clone()
        {
            return (PriceState)MemberwiseClone();
        }

        public void Inflate(double share)
        {
            InflationRules rules = _origin.Inflation;
            double next = Level * (1.0 + (rules.PassThrough * share));
            Level = rules.IsDynamic ? Math.Clamp(next, rules.MinLevel, rules.MaxLevel) : next;
            Inflation = PrevYearLevel > 0.0 ? (Level / PrevYearLevel) - 1.0 : 0.0;
        }

        public void Step(double deficitRatio, double demandPressure, double heat = 0.0, double hold = 0.0)
        {
            InflationRules rules = _origin.Inflation;
            if (!rules.IsDynamic)
            {
                return;
            }

            double pressure =
                (rules.DeficitWeight * deficitRatio)
                + (rules.DemandWeight * demandPressure)
                + LastShock
                + heat;
            pressure = (pressure * (1.0 - Math.Clamp(hold, 0.0, 1.0))) - (rules.Anchoring * (Level - 1.0));
            Level = Math.Clamp(Level * (1.0 + pressure), rules.MinLevel, rules.MaxLevel);
            Inflation = PrevYearLevel > 0.0 ? (Level / PrevYearLevel) - 1.0 : 0.0;
        }

        public void CloseYear()
        {
            PrevYearLevel = Level;
        }

        public void Apply(MarketQuote quote)
        {
            InflationRules rules = _origin.Inflation;
            Index += rules.CatchUp * (Level - Index);
            double food = Spike(quote, FinanceKeys.FoodStock) * rules.FoodWeight;
            double energy = Spike(quote, FinanceKeys.EnergyStock) * rules.EnergyWeight;
            LastShock = food + energy;
            int count = _origin.Prices.Count;
            var producer = new Dictionary<string, double>(count);
            var consumer = new Dictionary<string, double>(count);
            foreach (KeyValuePair<string, double> item in _origin.Prices)
            {
                double price = quote.World.TryGetValue(item.Key, out double current) ? current : item.Value;
                double extra = quote.Premium.TryGetValue(item.Key, out double factor) ? factor : 1.0;
                producer[item.Key] = price * Index;
                consumer[item.Key] = price * Level * extra * Support.Factor(item.Key);
            }

            Producer = _origin.Repriced(producer);
            Consumer = _origin.Repriced(consumer);
        }

        private double Spike(MarketQuote quote, string stockId)
        {
            if (!_origin.Prices.TryGetValue(stockId, out double basePrice) || basePrice <= 0.0)
            {
                return 0.0;
            }

            double world = quote.World.TryGetValue(stockId, out double current) ? current : basePrice;
            return Math.Max(0.0, (world / basePrice) - 2.6);
        }
    }
}
