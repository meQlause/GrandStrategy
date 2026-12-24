using System.Collections.Generic;
using GS.Core;

namespace GS.Trade
{
    internal static class SupplyResponse
    {
        public static void Apply(MarketContext context, Participant who, Country country)
        {
            if (who.Orders.Count == 0)
            {
                return;
            }

            ReserveRules reserve = context.Rules.Reserve;
            foreach (KeyValuePair<string, string> item in context.Rules.Response.Recipes)
            {
                double demand = context.Demand.Monthly(who, item.Key);
                double shipped = context.Books[who.CountryId].ShippedOf(item.Key) / reserve.Fill;
                double target = context.Target(who, item.Key, demand) + shipped;
                double factor = context.Rules.Response.Factor(target, who.Ledger.Get(item.Key));
                country.Modifiers.Put(new Modifier(TradeKeys.ResponseSource, item.Value, factor, 0.0));
            }
        }
    }
}
