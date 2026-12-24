using System;
using System.Linq;
using GS.Core;
using GS.Economy;

namespace GS.Sim
{
    internal static class PostwarStep
    {
        public static void Monthly(WarField field)
        {
            foreach (PostwarOccupation item in field.Book.Postwar.All.ToList())
            {
                if (IsOver(field, item))
                {
                    End(field, item);
                }
                else if (field.Countries.ContainsKey(item.OccupierId) && field.Countries.ContainsKey(item.OccupiedId))
                {
                    Hold(field, item);
                }
            }
        }

        public static void End(WarField field, PostwarOccupation item)
        {
            field.Book.Postwar.Close(item);
            field.Events.Add(WarEvent.Freed(field.Year, item));
        }

        public static double Tribute(WarField field, PostwarOccupation item) =>
            Reading(field, item.OccupiedId) is FinanceReading finance
                ? Math.Max(0.0, finance.Revenue) * field.Rules.Settlement.Occupation.IncomeShare
                : 0.0;

        public static double Cost(WarField field, PostwarOccupation item) =>
            Reading(field, item.OccupiedId) is FinanceReading finance
                ? finance.Output * field.Rules.Settlement.Occupation.Garrison.CostShare * (1.0 + item.Resistance)
                : 0.0;

        private static void Hold(WarField field, PostwarOccupation item)
        {
            Pay(field, item);
            item.Resistance += Unrest(field, item) / TickScheduler.MonthsPerYear;
            if (item.Resistance >= 1.0)
            {
                field.Book.EndInfluence(item.OccupierId, item.OccupiedId);
                End(field, item);
            }
        }

        private static bool IsOver(WarField field, PostwarOccupation item)
        {
            return field.Year >= item.EndYear
                || !field.Map.Holds(item.OccupierId)
                || !field.Map.Holds(item.OccupiedId)
                || field.Book.Postwar.IsOccupied(item.OccupierId);
        }

        private static void Pay(WarField field, PostwarOccupation item)
        {
            if (!field.Finance.Knows(item.OccupierId) || !field.Finance.Knows(item.OccupiedId))
            {
                return;
            }

            double tribute = Tribute(field, item) / TickScheduler.MonthsPerYear;
            field.Finance.Credit(item.OccupiedId, -tribute);
            field.Finance.Credit(item.OccupierId, tribute - (Cost(field, item) / TickScheduler.MonthsPerYear));
        }

        private static double Unrest(WarField field, PostwarOccupation item)
        {
            PostwarRules rules = field.Rules.Settlement.Occupation;
            Country occupier = field.Countries[item.OccupierId];
            Country occupied = field.Countries[item.OccupiedId];
            double needed = occupied.Ledger.Get(field.PopulationId) * rules.Garrison.TroopsPerPerson;
            double troops = occupier.Ledger.Get(field.Rules.Stocks.TroopsId);
            double cover = needed > 0.0 ? Math.Min(1.0, troops / needed) : 1.0;
            double anger = 1.0 + occupied.Identity.Mismatch(occupier.Identity);
            return rules.ResistancePerYear * anger * (1.0 - (cover * rules.Garrison.Hold));
        }

        private static FinanceReading? Reading(WarField field, string countryId)
        {
            FinanceModel source = field.Finance.Knows(countryId) ? field.Finance : field.Fallback;
            return source.Knows(countryId) ? source.ReadNow(countryId) : null;
        }
    }
}
