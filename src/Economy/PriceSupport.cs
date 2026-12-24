using System;
using System.Collections.Generic;
using GS.Core;

namespace GS.Economy
{
    internal sealed class PriceSupport
    {
        private const double Tiny = 1e-12;

        private readonly Dictionary<string, (double Subsidy, double Cap)> _parts;

        private PriceSupport(Dictionary<string, (double Subsidy, double Cap)> parts)
        {
            _parts = parts;
        }

        public static PriceSupport None { get; } = new PriceSupport(new Dictionary<string, (double, double)>());

        public bool IsNeutral => _parts.Count == 0;

        public double Factor(string stockId)
        {
            (double subsidy, double cap) = PartOf(stockId);
            return subsidy * cap;
        }

        public double StateShare(string stockId)
        {
            (double subsidy, double cap) = PartOf(stockId);
            return (1.0 - subsidy) / (subsidy * cap);
        }

        public double SellerShare(string stockId)
        {
            (_, double cap) = PartOf(stockId);
            return (1.0 - cap) / cap;
        }

        public PriceSupport Next(IReadOnlyList<PricedStock> stocks, ModifierSet modifiers)
        {
            Dictionary<string, (double, double)>? parts = null;
            bool isSame = true;
            int active = 0;
            for (int index = 0; index < stocks.Count; index++)
            {
                PricedStock stock = stocks[index];
                double subsidy = modifiers.Resolve(stock.SubsidyKey, 1.0);
                double cap = modifiers.Resolve(stock.CapKey, 1.0);
                isSame &= Gap(PartOf(stock.StockId), subsidy, cap) <= Tiny;
                if (Gap((1.0, 1.0), subsidy, cap) > Tiny)
                {
                    active++;
                    parts ??= new Dictionary<string, (double, double)>();
                    parts[stock.StockId] = (subsidy, cap);
                }
            }

            if (isSame && active == _parts.Count)
            {
                return this;
            }

            return parts == null ? None : new PriceSupport(parts);
        }

        private static double Gap((double Subsidy, double Cap) part, double subsidy, double cap) =>
            Math.Abs(part.Subsidy - subsidy) + Math.Abs(part.Cap - cap);

        private (double Subsidy, double Cap) PartOf(string stockId) =>
            _parts.TryGetValue(stockId, out (double Subsidy, double Cap) part) ? part : (1.0, 1.0);
    }
}
