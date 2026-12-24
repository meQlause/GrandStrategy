using System;
using System.Linq;

namespace GS.Economy
{
    public sealed partial class FinanceModel
    {
        public PayStress Stress(string countryId)
        {
            FinanceState state = _states[countryId];
            if (!state.IsInCrisis)
            {
                return PayStress.None;
            }

            FlowBooks month = state.Month;
            double promised = Math.Max(0.0, month.Output) * PromisedShare(state);
            return new PayStress(promised, month.Spending.Values.Sum() + state.Reserve, month.Unpaid, month.Revenue);
        }

        private double PromisedShare(FinanceState state) =>
            _rules.Spending.Categories.Sum(item =>
                state.Policy.Budget.TryGetValue(item.CategoryId, out double share) ? share : 0.0
            );
    }
}
