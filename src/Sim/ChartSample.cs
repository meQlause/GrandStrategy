using System.Collections.Generic;

namespace GS.Sim
{
    internal static class ChartSample
    {
        public static IEnumerable<(string Metric, double Value)> Values(CountrySnapshot snap)
        {
            yield return (ChartKeys.Stability, snap.Society.Stability);
            yield return (ChartKeys.Corruption, snap.Society.Corruption);
            yield return (ChartKeys.Unemployment, snap.Society.Unemployment);
            yield return (ChartKeys.Direction, snap.Society.Direction);
            yield return (ChartKeys.Elderly, snap.ElderlyShare);
            yield return (ChartKeys.Capital, snap.Actors.Capital);
            yield return (ChartKeys.Trust, snap.Finance.Trust);
            yield return (ChartKeys.Rank, snap.Ranking.Rank);
            yield return (ChartKeys.AiLevel, snap.AiState.AiLevel);
            yield return (ChartKeys.Automation, snap.AiState.AutomationLevel);
            foreach (KeyValuePair<string, double> item in snap.Society.Satisfaction)
            {
                yield return (ChartKeys.Satisfaction(item.Key), item.Value);
            }

            foreach (KeyValuePair<string, double> item in snap.Ranking.Categories)
            {
                yield return (ChartKeys.Category(item.Key), item.Value);
            }

            foreach (KeyValuePair<string, double> item in snap.Stocks)
            {
                yield return (ChartKeys.Stock(item.Key), item.Value);
            }

            foreach (KeyValuePair<string, int> item in snap.TechTiers)
            {
                yield return (ChartKeys.Branch(item.Key), item.Value);
            }
        }

        public static IEnumerable<(string Metric, double Value)> Flows(CountrySnapshot snap, DollarDesk dollars)
        {
            double money = dollars.Year(snap, 1.0);
            yield return (ChartKeys.Living, snap.Finance.LivingStandard);
            yield return (ChartKeys.Output, money * snap.Finance.Output);
            yield return (ChartKeys.Revenue, money * snap.Finance.Revenue);
            yield return (ChartKeys.Spending, money * (snap.Finance.Revenue + snap.Finance.Deficit));
            yield return (ChartKeys.Deficit, money * snap.Finance.Deficit);
            yield return (ChartKeys.DebtRatio, snap.Finance.DebtToOutput);
            yield return (ChartKeys.Exports, money * snap.Trade.Exports);
            yield return (ChartKeys.Imports, money * snap.Trade.Imports);
            foreach (KeyValuePair<string, double> item in snap.Finance.Spending)
            {
                yield return (ChartKeys.Spend(item.Key), money * item.Value);
            }

            foreach (var item in snap.Trade.Stocks)
            {
                yield return (ChartKeys.Net(item.Key), money * (item.Value.Exports - item.Value.Imports));
                yield return (ChartKeys.Price(item.Key), item.Value.Parts.World);
            }
        }
    }
}
