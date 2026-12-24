using System;
using GS.Core;

namespace GS.Economy
{
    internal static class PriceSupportStep
    {
        public static void Settle(Country country, FinanceState state, FinanceRules rules, HouseholdBill bill)
        {
            if (!rules.Programs.IsActive)
            {
                return;
            }

            PriceSupport support = state.Prices.Support;
            double paid = 0.0;
            double usual = 0.0;
            state.PriceLoss = 0.0;
            for (int index = 0; index < bill.Needs.Count; index++)
            {
                Need need = bill.Needs[index];
                double price = state.Prices.Consumer.PriceOf(need.StockId);
                double full = need.PerCapita * state.Population * price;
                double bought = (full * bill.Coverage[need.StockId]) + bill.Extra(need.StockId);
                state.Month.PriceSupport += bought * support.StateShare(need.StockId);
                state.PriceLoss += bought * support.SellerShare(need.StockId);
                paid += need.IsPrimary ? full : 0.0;
                usual += need.IsPrimary ? full / support.Factor(need.StockId) : 0.0;
            }

            state.LastSupport = state.Month.PriceSupport;
            double relief = support.IsNeutral || usual <= 0.0 ? 0.0 : 1.0 - (paid / usual);
            Accustom(country, state, rules.Programs.Habit, relief);
        }

        private static void Accustom(Country country, FinanceState state, HabitRules habit, double relief)
        {
            state.Habit = habit.Next(state.Habit, relief);
            double lost = Math.Max(0.0, state.Habit - relief);
            double mood = lost > 1e-6 ? Math.Max(0.0, 1.0 - (habit.Weight * lost)) : 1.0;
            if (mood < 1.0 || country.Modifiers.Holds(ProgramKeys.HabitSource, SocietyKeys.LivingStandard))
            {
                country.Modifiers.Put(ProgramKeys.HabitSource, SocietyKeys.LivingStandard, mood, 0.0);
            }
        }
    }
}
