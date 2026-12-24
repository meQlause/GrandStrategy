using System;
using GS.Core;

namespace GS.Actors
{
    public sealed class Government : Forkable
    {
        private readonly CapitalRules _rules;
        private double _rateScale = 1.0;
        private double _capBonus;

        public Government(CapitalRules rules, Leader leader)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
            Leader = leader;
            Capital = _rules.Initial;
            Ledger.Record(CapitalReasons.Opening, Capital);
        }

        public double Capital { get; private set; }

        public Leader Leader { get; private set; }

        public double MaxCap => _rules.Cap + _capBonus;

        public double CapitalFill => MaxCap > 0.0 ? Math.Min(1.0, Capital / MaxCap) : 0.0;

        public PolicyDesk Queue { get; private set; } = new PolicyDesk();

        public CapitalLedger Ledger { get; private set; } = new CapitalLedger();

        public void SetBureaucracy(double rateScale, double capBonus)
        {
            _rateScale = rateScale;
            _capBonus = capBonus;
            double before = Capital;
            Capital = Math.Min(MaxCap, Capital);
            Ledger.Record(CapitalReasons.Clipped, Capital - before);
        }

        public void Accrue(double stability, double upkeep = 0.0)
        {
            double income = _rules.Accrual(stability) * _rateScale;
            double paid = Math.Min(income, upkeep);
            double before = Capital;
            Capital = Math.Min(MaxCap, Capital + income - paid);
            Ledger.Record(CapitalReasons.Accrual, income);
            Ledger.Record(CapitalReasons.Upkeep, -paid);
            Ledger.Record(CapitalReasons.Clipped, Capital - before - (income - paid));
        }

        public void Grant(double amount, string reason = CapitalReasons.Refund)
        {
            double before = Capital;
            Capital = Math.Min(MaxCap, Capital + amount);
            double gained = Capital - before;
            Ledger.Record(reason, gained);
        }

        public bool TrySpend(Candidate chosen)
        {
            Candidate checkedChoice = chosen ?? throw new ArgumentNullException(nameof(chosen));
            return TrySpend(checkedChoice.Cost, CapitalReasons.ForKind(checkedChoice.Label.Kind));
        }

        public bool TrySpend(double cost, string reason = CapitalReasons.Other)
        {
            bool isAffordable = cost <= Capital;
            Capital -= isAffordable ? cost : 0.0;
            Ledger.Record(reason, isAffordable ? -cost : 0.0);
            return isAffordable;
        }

        public void Replace(Leader next)
        {
            Leader = next;
        }

        protected override void Rewire(ForkMap map)
        {
            ForkMap forks = map ?? throw new ArgumentNullException(nameof(map));
            Queue = forks.Fork(Queue);
            Ledger = forks.Fork(Ledger);
        }
    }
}
