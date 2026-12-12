using GS.Core;

namespace GS.Sim
{
    internal static class MigrationSettle
    {
        public static void Move(MigrationRoute route, PopulationRules population, MigrationStocks stocks)
        {
            string people = population.PopulationStockId;
            StockLedger source = route.Origin.Ledger;
            StockLedger target = route.Target.Ledger;
            double home = source.Get(people) + route.Accepted;
            double perHead = home > 0.0 ? source.Get(stocks.EducationId) / home : 0.0;
            double carried = route.Accepted * perHead * (1.0 + route.Target.Policy.Selectivity);
            double moved = source.Remove(stocks.EducationId, carried);
            target.Add(stocks.EducationId, moved);
            target.Add(people, route.Accepted);
            target.Add(stocks.PoolId, route.Accepted);
        }
    }
}
