using System;
using GS.Core;

namespace GS.Actors
{
    public sealed class Government
    {
        private readonly CapitalRules _rules;
        private double _rateScale = 1.0;
        private double _capBonus;

        public Government(CapitalRules rules, Leader leader)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            Leader = leader;
            Capital = _rules.Initial;
        }

        public double Capital { get; private set; }

        public Leader Leader { get; private set; }

        public double MaxCap => _rules.Cap + _capBonus;

        public double CapitalFill => MaxCap > 0.0 ? Math.Min(1.0, Capital / MaxCap) : 0.0;

        public PolicyDesk Queue { get; } = new PolicyDesk();

        public void SetBureaucracy(double rateScale, double capBonus)
        {
            _rateScale = rateScale;
            _capBonus = capBonus;
            Capital = Math.Min(MaxCap, Capital);
        }

        public void Accrue(double stability, double upkeep = 0.0)
        {
            double gain = Math.Max(0.0, (_rules.Accrual(stability) * _rateScale) - upkeep);
            Grant(gain);
        }

        public void Grant(double amount)
        {
            Capital = Math.Min(MaxCap, Capital + amount);
        }

        public bool TrySpend(double cost)
        {
            bool isAffordable = cost <= Capital;
            Capital -= isAffordable ? cost : 0.0;
            return isAffordable;
        }

        public void Replace(Leader next)
        {
            Leader = next;
        }
    }
}
